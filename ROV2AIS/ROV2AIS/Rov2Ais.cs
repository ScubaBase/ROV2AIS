using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.IO.Ports;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

//[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]

namespace ROV2AIS
{
    public partial class Rov2Ais : Form
    {
        private readonly AisUpdRelayService ars = new();
        private readonly SonarViewRelayService sonarViewRelay = new();
        private bool _sonarViewRelayActive = false;
        private readonly RelaySettings _relaySettings = new();
        private TopsideGpsListener _gpsListener;
        public static About? aboutFormInstance;
        public static AisWarning? acceptFormInstance;
        string ceruleanInterface = string.Empty;
        string activeDelayMode = String.Empty;
        bool showTooltips = true;
        int delayAIS = 1;
        int delayGPS = 0;
        int delayMultiplierAIS = 1;
        int delayMultiplierGPS = 1;
        //int numOfLines;
        public uint rovMmsi = 990000001;
        public string IpAddressIn;
        public int portAddressIn;
        public string IpAddressOut;
        public int portAddressAisOut;
        public int portAddressGpsOut;
        private TopsideGps _TopsideGps;
        private string _GpsComPort = "COM4"; // Default port
        private int _GpsBaudRate = 19200; // Default baud rate
        private bool _isGpsConnected;
        private bool blnAisRunning, blnGpsRunning;
        private double? _currentLatitude;
        private double? _currentLongitude;
        private bool _hasValidFix;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        //public string CurrentCoordinateFormat { get; set; } = "DD";
        public CoordinateFormat CurrentCoordinateFormat { get; set; } = CoordinateFormat.Dd;
        private MessageMonitorForm? _messageMonitor;

        private bool IsSonarViewSelected => string.Equals(cbxCeruleanInterface.SelectedItem?.ToString(),
            "SonarView",
            StringComparison.OrdinalIgnoreCase);

        public Rov2Ais()
        {
            InitializeComponent();
            AppState.IsLoading = true;

            ars.MessageSent += Ars_MessageSent;
            sonarViewRelay.MessageSent += Ars_MessageSent;
            _gpsListener = new TopsideGpsListener(ars);

            _gpsListener.TelemetryUpdated += GpsListener_TelemetryUpdated;
            _gpsListener.ConnectionStatusChanged += status =>
            {
                if (IsHandleCreated)
                {
                    BeginInvoke(() =>
                    {
                        lblGpsStatus.Text = status;
                    });
                }
            };

            _gpsListener.ForwardGpsToOpenCpn = chkSendGpsToCpn.Checked;

            chkSendGpsToCpn.CheckedChanged += (s, e) => { _gpsListener.ForwardGpsToOpenCpn = chkSendGpsToCpn.Checked; };

            if (acceptFormInstance == null || acceptFormInstance.IsDisposed)
            {
                //acceptFormInstance = new AisWarning();
                //acceptFormInstance.Show();
            }

        }

        private void GpsListener_TelemetryUpdated(GpsTelemetry data)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            if (data == null) return;

            BeginInvoke(new Action(() =>
            {
                if (gpsSignalMeter == null)
                {
                    MessageBox.Show("gpsSignalMeter is NULL");
                }
                else
                {
                    gpsSignalMeter.UpdateSignal(data.HasValidFix, data.SatellitesInUse, data.Hdop);
                }

                _currentLatitude = data.Latitude;
                _currentLongitude = data.Longitude;
                _hasValidFix = data.HasValidFix;

                lblSats.Text = $"Sats: {data.SatellitesInUse} (HDOP: {data.Hdop:F1})";
                lblHeading.Text = $"{data.CurrentHeadingTrue:F1}° [{data.HeadingSource}]";

                RefreshCoordinateDisplay();
            }));
        }

        private void TopsideGps_CoordinateFormatChanged(object? sender, EventArgs e)
        {
            if (_TopsideGps != null)
            {
                CurrentCoordinateFormat = _TopsideGps.CurrentCoordinateFormat;
            }

            RefreshCoordinateDisplay();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            AppState.IsLoading = false;  // UI is ready
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (aboutFormInstance == null || aboutFormInstance.IsDisposed)
            {
                aboutFormInstance = new About();
                aboutFormInstance.SetTooltipsEnabled(chkShowTooltips.Checked);
                aboutFormInstance.Show();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ValidateIPAddress(string ipAddress)
        {
            if (IPAddress.TryParse(ipAddress, out _))
            {
                return; // Valid IP, do nothing
            }

            DialogResult result = MessageBox.Show(
                "The IP address format is invalid.\n\n" +
                "Expected format: ###.###.###.### (numbers 0–255)\n" +
                "Example: 192.168.1.1\n\n" +
                "Click Retry to fix it, or Cancel to continue anyway.",
                "ScubaBase ROV2AIS",
                MessageBoxButtons.RetryCancel,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Retry)
            {
                txt_IPAddressIn.Focus();
                txt_IPAddressIn.SelectAll(); // highlights text for easy retyping
            }
            // If Cancel ("Continue"), do nothing and allow moving on 
        }

        public static string ReadAppSetting(string key)
        {
            string value = ConfigurationManager.AppSettings[key];
            string strMessage = string.Empty;

            if (string.IsNullOrEmpty(value))
            {
                strMessage = $"AppSetting '{key}' in config file not found or empty. Add/fill-in the missing/empty key-value pair and save the settings.\n\n";
                strMessage += "If this doesn't help then look for the missing/empty key-value pair at:\n";
                strMessage += ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath;
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return string.Empty;
            }

            return value;
        }

        public static void AddUpdateAppSetting(string key, string value)
        {
            try
            {
                var configFile = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                var settings = configFile.AppSettings.Settings;
                if (settings[key] == null)
                {
                    settings.Add(key, value);
                }
                else
                {
                    settings[key].Value = value;
                }
                configFile.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection(configFile.AppSettings.SectionInformation.Name);
            }
            catch (ConfigurationErrorsException)
            {
                Console.WriteLine("Error writing app setting " + key + " / " + value);
            }
        }

        private void GetIpSettings()
        {
            string strMessage = string.Empty;

            txt_IPAddressIn.Text = ReadAppSetting("inip");
            txt_PortAddressIn.Text = ReadAppSetting("inport");
            txt_IPAddressOut.Text = ReadAppSetting("outip");
            txt_PortAddressAISOut.Text = ReadAppSetting("outportais");
            txt_PortAddressGPSOut.Text = ReadAppSetting("outportgps");

            if (!Check_IpAddress(txt_IPAddressIn.Text))
            {
                strMessage = "ERROR: invalid format for IP address '" + txt_IPAddressIn.Text + "' -> 255.255.255.255\n\n";
                strMessage += "Enter correct IP address and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_IPAddressIn.Text = string.Empty;
                txt_IPAddressIn.Focus();
                return;
            }
            if (!Check_PortNumber(txt_PortAddressIn.Text))
            {
                strMessage = "ERROR: invalid format for port number '" + txt_PortAddressIn.Text + "' -> max 65535\n\n";
                strMessage += "Enter correct port number and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_PortAddressIn.Text = string.Empty;
                txt_PortAddressIn.Focus();
                return;
            }
            if (!Check_IpAddress(txt_IPAddressOut.Text))
            {
                strMessage = "ERROR: invalid format for IP address '" + txt_IPAddressOut.Text + "' -> 255.255.255.255\n\n";
                strMessage += "Enter correct IP address and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_IPAddressOut.Text = string.Empty;
                txt_IPAddressOut.Focus();
                return;
            }
            if (!Check_PortNumber(txt_PortAddressAISOut.Text))
            {
                strMessage = "ERROR: invalid format for port number '" + txt_PortAddressAISOut.Text + "' -> max 65535\n\n";
                strMessage += "Enter correct port number and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_PortAddressAISOut.Text = string.Empty;
                txt_PortAddressAISOut.Focus();
                return;
            }

            if (!Check_PortNumber(txt_PortAddressGPSOut.Text))
            {
                strMessage = "ERROR: invalid format for port number '" + txt_PortAddressGPSOut.Text + "' -> max 65535\n\n";
                strMessage += "Enter correct port number and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_PortAddressGPSOut.Text = string.Empty;
                txt_PortAddressGPSOut.Focus();
                return;
            }

            if (txt_IPAddressIn.Text != string.Empty)
            {
                IpAddressIn = (txt_IPAddressIn.Text.Trim());
            }
            if (txt_PortAddressIn.Text != string.Empty)
            {
                portAddressIn = Convert.ToInt32(txt_PortAddressIn.Text);
            }
            if (txt_PortAddressAISOut.Text != string.Empty)
            {
                portAddressAisOut = Convert.ToInt32(txt_PortAddressAISOut.Text.Trim());
            }
            if (txt_PortAddressGPSOut.Text != string.Empty)
            {
                portAddressGpsOut = Convert.ToInt32(txt_PortAddressGPSOut.Text);
            }
        }

        private void GetMMSIData()
        {
            txtMMSINumber.Text = ReadAppSetting("mmsinumber");
            if (!Check_MMSI(txtMMSINumber.Text))
            {
                string strMessage = "ERROR: invalid format for MMSI number '" + txtMMSINumber.Text + "'.\n";
                strMessage += "Preferred range for synthetic AIS targets is 990000000..999999999.\n\n";
                strMessage += "Enter correct MMSI number and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMMSINumber.Text = string.Empty;
                rovMmsi = 0;
                txtMMSINumber.Focus();
                return;
            }
            rovMmsi = Convert.ToUInt32(txtMMSINumber.Text);

        }

        private void GetCeruleanInterface()
        {
            cbxCeruleanInterface.Text = ReadAppSetting("ceruleaninterface");
            cbxCeruleanInterface.Items.Clear();
            cbxCeruleanInterface.Items.Add(ReadAppSetting("ceruleaninterface1"));
            cbxCeruleanInterface.Items.Add(ReadAppSetting("ceruleaninterface2"));

            cbxCeruleanInterface.Text = ReadAppSetting("ceruleaninterface");
            cbxCeruleanInterface.SelectedItem = ceruleanInterface;
            ceruleanInterface = cbxCeruleanInterface.Text;
        }

        private void cbxCeruleanInterface_SelectedIndexChanged(object sender, EventArgs e)
        {
            ceruleanInterface = (string)cbxCeruleanInterface.SelectedItem;
        }

        private void SaveAppSettings()
        {
            string strMessage = string.Empty;

            if (!Check_IpAddress(txt_IPAddressIn.Text))
            {
                strMessage = "ERROR: invalid format for IP address '" + txt_IPAddressIn.Text + "' -> 255.255.255.255\n";
                strMessage += "Fix and try saving again.\n\n";
                strMessage += "Aborting 'Save Settings' operation.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_IPAddressIn.Focus();
                return;
            }
            if (!Check_PortNumber(txt_PortAddressIn.Text))
            {
                strMessage = "ERROR: invalid format for port number '" + txt_PortAddressIn.Text + "' -> max 65535\n";
                strMessage += "Fix and try saving again.\n\n";
                strMessage += "Aborting 'Save Settings' operation.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_PortAddressIn.Focus();
                return;
            }
            if (!Check_IpAddress(txt_IPAddressOut.Text))
            {
                strMessage = "ERROR: invalid format for IP address '" + txt_IPAddressOut.Text + "' -> 255.255.255.255\n";
                strMessage += "Fix and try saving again.\n\n";
                strMessage += "Aborting 'Save Settings' operation.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_IPAddressOut.Focus();
                return;
            }
            if (!Check_PortNumber(txt_PortAddressAISOut.Text))
            {
                strMessage = "ERROR: invalid format for port number '" + txt_PortAddressAISOut.Text + "' -> max 65535\n";
                strMessage += "Fix and try saving again.\n\n";
                strMessage += "Aborting 'Save Settings' operation.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_PortAddressAISOut.Focus();
                return;
            }

            if (!Check_MMSI(txtMMSINumber.Text))
            {
                strMessage = "ERROR: invalid format for MMSI number '" + txtMMSINumber.Text + "'.\n";
                strMessage += "Preferred range for synthetic AIS targets is 990000000..999999999.\n";
                strMessage += "Check for leading or tailing spaces.\n\n";
                strMessage += "Aborting 'Save Settings' operation";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMMSINumber.Focus();
                return;
            }
            AddUpdateAppSetting("inip", txt_IPAddressIn.Text);
            AddUpdateAppSetting("inport", txt_PortAddressIn.Text);
            AddUpdateAppSetting("outip", txt_IPAddressOut.Text);
            AddUpdateAppSetting("outportais", txt_PortAddressAISOut.Text);
            AddUpdateAppSetting("outportgps", txt_PortAddressGPSOut.Text);
            AddUpdateAppSetting("mmsinumber", txtMMSINumber.Text);
            AddUpdateAppSetting("ceruleaninterface", (string)cbxCeruleanInterface.SelectedItem);
            AddUpdateAppSetting("sendgpstocpn", (chkSendGpsToCpn.Checked) ? "true" : "false");
            AddUpdateAppSetting("aissliderdelayunits", (rbnSeconds.Checked) ? "sec" : "min");
            AddUpdateAppSetting("showtooltips", (chkShowTooltips.Checked) ? "sec" : "min");

            MessageLogger.Log("SYSTEM", "APP", "-", $"UDP communication settings saved.");
            MessageBox.Show("UDP Communication settings successfully saved.", "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool Check_IpAddress(string dottedQuad)
        {
            if ((dottedQuad == string.Empty) || (!IPAddress.TryParse(dottedQuad, out _)))
            {
                MessageBox.Show(
                    "Invalid input for IP address '" + dottedQuad + "'.",
                    "ScubaBase ROV2AIS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool Check_PortNumber(string portNumber)
        {
            if ((portNumber == string.Empty) || (!UInt16.TryParse(portNumber, out ushort port) || port == 0))
            {
                MessageBox.Show(
                    "Invalid input for port number '" + portNumber + "'.",
                    "ScubaBase ROV2AIS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            return true;
        }


        private bool Check_MMSI(string mmsi)
        {
            if (!Regex.IsMatch(mmsi, @"^\d{9}$"))
            {
                MessageBox.Show(
                    "An MMSI number must consist of exactly 9 digits!",
                    "ScubaBase ROV2AIS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtMMSINumber.Focus();
                rovMmsi = 0;
                return false;
            }
            rovMmsi = Convert.ToUInt32(mmsi);
            return true;
        }

        private void chkTooltip_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = chkShowTooltips.Checked;

            toolTip1.Active = enabled;

            if (_TopsideGps != null && !_TopsideGps.IsDisposed)
            {
                _TopsideGps.SetTooltipsEnabled(enabled);
            }
            if (_messageMonitor != null && !_messageMonitor.IsDisposed)
            {
                _messageMonitor.SetTooltipsEnabled(enabled);
            }
            if (aboutFormInstance != null && !aboutFormInstance.IsDisposed)
            {
                aboutFormInstance.SetTooltipsEnabled(chkShowTooltips.Checked);
            }

        }

        private void SetDelayParametersAIS(string locDelayUnits, string locMaxDelay, string locDefaultDelay, string locDelayMultiplier, int locTickFreq, string locActiveDelayMode)
        {
            lblDelayUnitsAIS.Text = locDelayUnits;
            trackBar1.Maximum = Convert.ToInt32(ReadAppSetting(locMaxDelay));
            trackBar1.Minimum = 0;
            trackBar1.Value = Convert.ToInt32(ReadAppSetting(locDefaultDelay));
            if ((AppState.IsLoading) && (trackBar1.Value == 0)) { trackBar1.Value = 1; }
            trackBar1.TickFrequency = locTickFreq;
            delayMultiplierAIS = Convert.ToInt32(ReadAppSetting(locDelayMultiplier));
            delayAIS = trackBar1.Value * delayMultiplierAIS;
            _relaySettings.TransmissionDelaySeconds = delayAIS;
            lblSpeedThresholdAIS.Text = trackBar1.Value.ToString();
            activeDelayMode = locActiveDelayMode;
            lblTrackBarAisMin.Text = trackBar1.Minimum.ToString();
            lblTrackBarAisMax.Text = trackBar1.Maximum.ToString();
            lblStatusDot.ForeColor = (delayAIS != 0) ? Color.LimeGreen : Color.Gray;
            lblSpeedThresholdAIS.ForeColor = (trackBar1.Value == 0) ? Color.Red : Color.Black;
            lblSpeedThresholdAIS.Font = (trackBar1.Value == 0) ? new Font(lblSpeedThresholdAIS.Font, FontStyle.Bold) : new Font(lblSpeedThresholdAIS.Font, FontStyle.Regular);
        }

        private void rbnSeconds_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnSeconds.Checked)
                SetDelayParametersAIS("Delay AIS (sec)", "maxdelayaissec", "defaultdelayaissec", "delaymultiplieraissec", 5, "seconds");
        }

        private void rbnMinutes_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnMinutes.Checked)
                SetDelayParametersAIS("Delay AIS (min)", "maxdelayaismin", "defaultdelayaismin", "delaymultiplieraismin", 5, "minutes");
        }

        private void SetDelayParametersGPS(string locMaxDelay, string locDefaultDelay, string locDelayMultiplier, int locTickFreq)
        {
            trackBar2.Maximum = Convert.ToInt32(ReadAppSetting(locMaxDelay));
            trackBar2.Minimum = 1;
            trackBar2.Value = Convert.ToInt32(ReadAppSetting(locDefaultDelay));
            trackBar2.TickFrequency = locTickFreq;
            delayMultiplierGPS = Convert.ToInt32(ReadAppSetting(locDelayMultiplier));
            delayGPS = trackBar2.Value * delayMultiplierGPS;
            _gpsListener.GpsForwardIntervalMsec = trackBar2.Value * 1000;
            lblSpeedThresholdGPS.Text = trackBar2.Value.ToString();
            lblTrackBarGpsMin.Text = trackBar2.Minimum.ToString();
            lblTrackBarGpsMax.Text = trackBar2.Maximum.ToString();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            delayAIS = trackBar1.Value;

            lblSpeedThresholdAIS.Text = delayAIS.ToString();

            int effectiveDelay = delayAIS * delayMultiplierAIS;
            _relaySettings.TransmissionDelaySeconds = effectiveDelay;

            lblStatusDot.ForeColor = (effectiveDelay != 0) ? Color.LimeGreen : Color.Gray;
            lblSpeedThresholdAIS.ForeColor = (trackBar1.Value == 0) ? Color.Red : Color.Black;
            lblSpeedThresholdAIS.Font = (trackBar1.Value == 0) ? new Font(lblSpeedThresholdAIS.Font, FontStyle.Bold) : new Font(lblSpeedThresholdAIS.Font, FontStyle.Regular);
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            lblSpeedThresholdGPS.Text = trackBar2.Value.ToString();

            _gpsListener.GpsForwardIntervalMsec =
                trackBar2.Value * 1000;
        }

        private void GetToolTips()
        {
            StringBuilder sb = new StringBuilder();

            // Tooltip settings
            toolTip1.AutoPopDelay = 120000; // Tooltip stays visible (msec)
            toolTip1.InitialDelay = 200;    // Delay before showing tooltip (msec)
            toolTip1.ReshowDelay = 100;     // Delay before re-showing tooltip (msec)
            toolTip1.ShowAlways = true;

            toolTip2.AutoPopDelay = 120000;
            toolTip2.InitialDelay = 200;
            toolTip2.ReshowDelay = 100;
            toolTip2.ShowAlways = true;

            // Enable/disable tooltips
            if (Boolean.TryParse(ReadAppSetting("showtooltips"), out showTooltips))
            {
                chkShowTooltips.Checked = showTooltips;
            }
            toolTip1.Active = showTooltips;

            sb.Clear();
            sb.AppendLine(ReadAppSetting("txtIncomingIP1"));
            sb.AppendLine(ReadAppSetting("txtIncomingIP2"));
            toolTip1.SetToolTip(txt_IPAddressIn, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("txtIncomingPort1"));
            sb.AppendLine(ReadAppSetting("txtIncomingPort2"));
            toolTip1.SetToolTip(txt_PortAddressIn, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("txtOutgoingIP1"));
            sb.AppendLine(ReadAppSetting("txtOutgoingIP2"));
            toolTip1.SetToolTip(txt_IPAddressOut, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("txtOutgoingAisPort1"));
            toolTip1.SetToolTip(txt_PortAddressAISOut, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("txtOutgoingGpsPort1"));
            toolTip1.SetToolTip(txt_PortAddressGPSOut, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("cbxCeruleanInterface1"));
            sb.AppendLine(ReadAppSetting("cbxCeruleanInterface2"));
            sb.AppendLine(ReadAppSetting("cbxCeruleanInterface3"));
            sb.AppendLine(ReadAppSetting("cbxCeruleanInterface4"));
            toolTip1.SetToolTip(cbxCeruleanInterface, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("txtMMSINumber1"));
            sb.AppendLine(ReadAppSetting("txtMMSINumber2"));
            sb.AppendLine(ReadAppSetting("txtMMSINumber3"));
            sb.AppendLine(ReadAppSetting("txtMMSINumber4"));
            toolTip1.SetToolTip(txtMMSINumber, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("trackBar11"));
            sb.AppendLine(ReadAppSetting("trackBar12"));
            sb.AppendLine(ReadAppSetting("trackBar13"));
            toolTip1.SetToolTip(trackBar1, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("lblStatusDot1"));
            toolTip1.SetToolTip(lblStatusDot, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("trackBar21"));
            sb.AppendLine(ReadAppSetting("trackBar22"));
            sb.AppendLine(ReadAppSetting("trackBar23"));
            toolTip1.SetToolTip(trackBar2, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("rbnSeconds1"));
            toolTip1.SetToolTip(rbnSeconds, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("rbnMinutes1"));
            toolTip1.SetToolTip(rbnMinutes, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("btnStartSending1"));
            toolTip1.SetToolTip(btnStartSending, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("btnStopSending1"));
            toolTip1.SetToolTip(btnStopSending, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("btnStartGPS1"));
            sb.AppendLine(ReadAppSetting("btnStartGPS2"));
            sb.AppendLine(ReadAppSetting("btnStartGPS3"));
            toolTip1.SetToolTip(btnStartGPS, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("btnStopGPS1"));
            sb.AppendLine(ReadAppSetting("btnStopGPS2"));
            toolTip1.SetToolTip(btnStopGPS, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("lblSpeedThresholdAIS1"));
            toolTip1.SetToolTip(lblSpeedThresholdAIS, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("lblSpeedThresholdGPS1"));
            toolTip1.SetToolTip(lblSpeedThresholdGPS, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("lblMessagesSent1"));
            toolTip1.SetToolTip(lblMessagesSent, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("chkSendGpsToCpn1"));
            sb.AppendLine(ReadAppSetting("chkSendGpsToCpn2"));
            sb.AppendLine(ReadAppSetting("chkSendGpsToCpn3"));
            toolTip1.SetToolTip(chkSendGpsToCpn, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("scrollingSponsorLabel1"));
            sb.AppendLine(ReadAppSetting("scrollingSponsorLabel2"));
            toolTip1.SetToolTip(scrollingTextLabel, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("lblLat1"));
            sb.AppendLine(ReadAppSetting("lblLat2"));
            sb.AppendLine("\t• " + ReadAppSetting("lblLat3"));
            sb.AppendLine("\t• " + ReadAppSetting("lblLat4"));
            sb.AppendLine("\t• " + ReadAppSetting("lblLat5"));
            sb.AppendLine("\t• " + ReadAppSetting("lblLat6"));
            sb.AppendLine(ReadAppSetting("lblLat7"));
            toolTip1.SetToolTip(lblLat, sb.ToString());
            sb.Clear();
            sb.AppendLine(ReadAppSetting("lblLon1"));
            sb.AppendLine(ReadAppSetting("lblLon2"));
            sb.AppendLine("\t• " + ReadAppSetting("lblLon3"));
            sb.AppendLine("\t• " + ReadAppSetting("lblLon4"));
            sb.AppendLine("\t• " + ReadAppSetting("lblLon5"));
            sb.AppendLine("\t• " + ReadAppSetting("lblLon6"));
            sb.AppendLine(ReadAppSetting("lblLon7"));
            toolTip1.SetToolTip(lblLon, sb.ToString());
            sb.Clear();
            toolTip1.SetToolTip(btnClose, ReadAppSetting("btnClose"));
            toolTip1.SetToolTip(btnSaveSettings, ReadAppSetting("btnSaveSettings"));
            sb.Clear();
            sb.AppendLine(ReadAppSetting("chkshowtooltips1"));
            toolTip2.SetToolTip(chkShowTooltips, sb.ToString());
        }

        private void AlignStartStopBtn()
        {
            btnStopSending.Visible = false;
            btnStopSending.Location = btnStartSending.Location;
            btnStopGPS.Visible = false;
            btnStopGPS.Location = btnStartGPS.Location;
        }

        private void btnStartSending_Click(object sender, EventArgs e)
        {
            // PVG
            //if (delayAIS != 0)
            //{
            //    btnStopSending.Visible = true;
            //    btnStartSending.Visible = false;
            //    blnAisRunning = true;
            //    SetFieldsInactiveAIS();
            //    ars.Start(portAddressIn, txt_IPAddressOut.Text, portAddressAisOut, rovMmsi, _relaySettings);

            //    MessageLogger.Log("SYSTEM", "APP", "-", $"AIS relay started: UDP {portAddressIn} -> {txt_IPAddressOut.Text}:{portAddressAisOut}");
            //}

            if (delayAIS == 0)
                return;

            if (blnAisRunning)
                return;

            bool useSonarView = IsSonarViewSelected;

            try
            {
                if (useSonarView)
                {
                    sonarViewRelay.Start(IpAddressIn, portAddressIn, IpAddressOut, portAddressAisOut, rovMmsi, _relaySettings);
                }
                else
                {
                    ars.Start(portAddressIn, IpAddressOut, portAddressAisOut, rovMmsi, _relaySettings);
                }

                _sonarViewRelayActive = useSonarView;

                btnStopSending.Visible = true;
                btnStartSending.Visible = false;

                blnAisRunning = true;
                SetFieldsInactiveAIS();

                MessageLogger.Log(
                    "SYSTEM",
                    "APP",
                    "-",
                    $"AIS relay started ({(useSonarView ? "SonarView" : "CeruleanTracker")}): " +
                    $"UDP {portAddressIn} -> {IpAddressOut}:{portAddressAisOut}");
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                MessageLogger.Log(
                    "SYSTEM",
                    "APP",
                    "-",
                    $"AIS relay failed to bind: {ex.SocketErrorCode} - {ex.Message}");

                MessageBox.Show(
                    $"Cannot start the UDP listener on port {portAddressIn}.\n\n" +
                    $"Socket error: {ex.SocketErrorCode}\n\n" +
                    ex.Message,
                    "ScubaBase ROV2AIS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }


        }

        private async void btnStopSending_Click(object sender, EventArgs e)
        {
            // PVG (+ async)
            //btnStopSending.Visible = false;
            //btnStartSending.Visible = true;
            //blnAisRunning = false;
            //SetFieldsActiveAIS();
            //_ = ars.StopAsync();

            //MessageLogger.Log("SYSTEM", "APP", "-", "AIS relay stopped");

            btnStopSending.Enabled = false;

            try
            {
                if (_sonarViewRelayActive)
                {
                    await sonarViewRelay.StopAsync();
                }
                else
                {
                    await ars.StopAsync();
                }

                blnAisRunning = false;

                btnStopSending.Visible = false;
                btnStartSending.Visible = true;

                SetFieldsActiveAIS();

                MessageLogger.Log(
                    "SYSTEM",
                    "APP",
                    "-",
                    "AIS relay stopped");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error stopping AIS relay:\n\n{ex.Message}",
                    "ScubaBase ROV2AIS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnStopSending.Enabled = true;
            }

        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            SaveAppSettings();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void GPSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Only create a new instance if it isn't already open
            if (_TopsideGps == null || _TopsideGps.IsDisposed)
            {
                _TopsideGps = new TopsideGps();

                _TopsideGps.Owner = this;
                _TopsideGps.SelectedCoordinateFormat = CurrentCoordinateFormat;

                _TopsideGps.Show(this);

                // Sync initial state when opening
                _TopsideGps.GpsComPort = _GpsComPort;
                _TopsideGps.GpsBaudRate = _GpsBaudRate;

                // Sync tooltip state
                _TopsideGps.SetTooltipsEnabled(chkShowTooltips.Checked);

                // Sync GPS connection state
                _TopsideGps.SetGpsRunning(_isGpsConnected);

                // Listen for changes made inside TopsideGps
                _TopsideGps.GpsSettingsChanged += (s, args) =>
                {
                    _GpsComPort = _TopsideGps.GpsComPort;
                    _GpsBaudRate = _TopsideGps.GpsBaudRate;
                };

                _TopsideGps.CoordinateFormatChanged += TopsideGps_CoordinateFormatChanged;
            }
            else
            {
                _TopsideGps.BringToFront();
            }
        }

        private void Rov2Ais_Load(object sender, EventArgs e)
        {
            var cmsCoordinates = new ContextMenuStrip();

            MessageLogger.Log("SYSTEM", "APP", "-", $"ROV2AIS started - Version {Application.ProductVersion}");

            GetIpSettings();
            GetCeruleanInterface();
            GetAppConfigMisc();
            GetSavedComPort();
            MessageLogger.Log("SYSTEM", "APP", "-", $"Configuration loaded. AIS Input={txt_IPAddressIn.Text}:{portAddressIn}, AIS Output={IpAddressOut}:{portAddressAisOut}");
            GetToolTips();
            AlignStartStopBtn();
            SetDelayParametersGPS("maxdelaygpssec", "defaultdelaygpssec", "delaymultipliergpssec", 1);
            lblStatusDot.Font = new Font("Segoe UI", 30F, FontStyle.Bold);

            cmsCoordinates.Items.Add("Copy Latitude", null, CopyLatitude_Click);
            cmsCoordinates.Items.Add("Copy Longitude", null, CopyLongitude_Click);
            cmsCoordinates.Items.Add("Copy Position", null, CopyPosition_Click);
            lblLat.ContextMenuStrip = cmsCoordinates;
            lblLon.ContextMenuStrip = cmsCoordinates;

            btnStartSending.Select();
            btnStartSending.Focus();

            MessageLogger.Log("SYSTEM", "APP", "-", $"ROV2AIS started - Version {Application.ProductVersion}");
        }

        public void btnStartGPS_Click(object sender, EventArgs e)
        {
            StartGps();
        }

        public void StartGps()
        {
            string[] availablePorts = SerialPort.GetPortNames();
            string strMessage = string.Empty;

            if (_TopsideGps != null && !_TopsideGps.IsDisposed)
            {
                _GpsComPort = _TopsideGps.GpsComPort;
                _GpsBaudRate = _TopsideGps.GpsBaudRate;
            }

            if (!availablePorts.Contains(_GpsComPort, StringComparer.OrdinalIgnoreCase))
            {
                strMessage = $"Configured port {_GpsComPort} is not available.\n";
                strMessage += $"Available ports: {string.Join(", ", availablePorts)}\n";
                strMessage += $"Check GPS receiver/dongle.\n\n";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            // GPS forwarding settings
            _gpsListener.OpenCpnIp = IpAddressOut.Trim();
            _gpsListener.OpenCpnPort = portAddressGpsOut;

            btnStopGPS.Visible = true;
            btnStartGPS.Visible = false;
            txt_PortAddressGPSOut.Enabled = false;
            SetFieldsInactiveGPS();

            blnGpsRunning = true;

            _gpsListener.Start(_GpsComPort, _GpsBaudRate);

            MessageLogger.Log("SYSTEM", "APP", "-", $"GPS listener started on {_GpsComPort} @ {_GpsBaudRate} baud");

            _isGpsConnected = true;

            if (_TopsideGps != null && !_TopsideGps.IsDisposed)
            {
                _TopsideGps.SetGpsRunning(true);
            }
        }

        private void btnStopGPS_Click(object sender, EventArgs e)
        {
            StopGpsAsync();
            MessageLogger.Log("SYSTEM", "APP", "-", "GPS listener stopped");
        }

        public async Task StopGpsAsync()
        {
            await _gpsListener.StopAsync();

            btnStopGPS.Visible = false;
            btnStartGPS.Visible = true;
            txt_PortAddressGPSOut.Enabled = true;
            SetFieldsActiveGPS();

            blnGpsRunning = false;

            _isGpsConnected = false;

            if (_TopsideGps != null && !_TopsideGps.IsDisposed)
            {
                _TopsideGps.SetGpsRunning(false);
            }

            gpsSignalMeter.UpdateSignal(false, 0, 99.9);

            lblGpsStatus.Text = "Disconnected";
            lblSats.Text = "Sats: 0";
            lblHeading.Text = "---";
            lblLat.Text = "---";
            lblLon.Text = "---";
        }

        private void Ars_MessageSent(long count)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
                return;

            BeginInvoke(() =>
            {
                lblMessagesSent.Text = count.ToString();
            });
        }

        private void SetFieldsActiveAIS() // btnStopSending pressed
        {
            // AIS only
            txt_IPAddressIn.Enabled = true;
            txt_PortAddressIn.Enabled = true;
            cbxCeruleanInterface.Enabled = true;
            txtMMSINumber.Enabled = true;
            // AIS + GPS
            txt_IPAddressOut.Enabled = (!blnGpsRunning) ? true : false;
            txt_PortAddressAISOut.Enabled = true;
        }

        private void SetFieldsInactiveAIS() // btnStartSending pressed
        {
            txt_IPAddressIn.Enabled = false;
            txt_PortAddressIn.Enabled = false;
            cbxCeruleanInterface.Enabled = false;
            txt_IPAddressOut.Enabled = false;
            txt_PortAddressAISOut.Enabled = false;
            txtMMSINumber.Enabled = false;
        }

        private void SetFieldsActiveGPS() // btnStopGPS pressed - Enabled => true
        {
            // GPS only
            txt_PortAddressGPSOut.Enabled = true;
            txt_IPAddressOut.Enabled = !blnAisRunning;
        }

        private void SetFieldsInactiveGPS() // btnStartGPS pressed - Enabled => false
        {
            txt_IPAddressOut.Enabled = !(blnAisRunning || chkSendGpsToCpn.Checked);
            txt_PortAddressGPSOut.Enabled = !chkSendGpsToCpn.Checked;
        }

        private void GetAppConfigMisc()
        {
            string strAisSliderDelayUnits = string.Empty, strMessage;
            bool blnSendGpsToCpn = false;

            txtMMSINumber.Text = ReadAppSetting("mmsinumber");
            if (!Check_MMSI(txtMMSINumber.Text))
            {
                strMessage = "ERROR: invalid format for MMSI number '" + txtMMSINumber.Text + "'.\n";
                strMessage += "Preferred range for synthetic AIS targets is 990000000..999999999.\n";
                strMessage += "Check for leading or tailing spaces.\n\n";
                strMessage += "Enter correct MMSI number and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMMSINumber.Text = string.Empty;
                rovMmsi = 0;
                //txtMMSINumber.Focus();
                //return;
            }
            rovMmsi = Convert.ToUInt32(txtMMSINumber.Text);

            //cbxCeruleanInterface.Text = ReadAppSetting("ceruleaninterface");
            cbxCeruleanInterface.Items.Clear();
            cbxCeruleanInterface.Items.Add(ReadAppSetting("ceruleaninterface1"));
            cbxCeruleanInterface.Items.Add(ReadAppSetting("ceruleaninterface2"));

            cbxCeruleanInterface.Text = ReadAppSetting("ceruleaninterface");
            cbxCeruleanInterface.SelectedItem = ceruleanInterface;
            ceruleanInterface = cbxCeruleanInterface.Text;

            strAisSliderDelayUnits = ReadAppSetting("aissliderdelayunits");
            if ((new[] { "sec", "min" }).Contains(strAisSliderDelayUnits))
            {
                switch (strAisSliderDelayUnits)
                {
                    case "sec":
                        rbnSeconds.Checked = true;
                        break;
                    case "min":
                        rbnMinutes.Checked = true;
                        break;
                    default:
                        rbnSeconds.Checked = true;
                        break;
                }
            }
            else
            {
                strMessage = "ERROR: invalid time unit for AIS slider: '" + strAisSliderDelayUnits + "'.\n";
                strMessage += "Allowed units: 'sec' or 'min'.\n\n";
                strMessage += "Set to default value 'sec'.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                rbnSeconds.Checked = true;
            }
            if (Boolean.TryParse(Rov2Ais.ReadAppSetting("sendgpstocpn"), out blnSendGpsToCpn))
            {
                chkSendGpsToCpn.Checked = blnSendGpsToCpn;
            }

            CurrentCoordinateFormat = ParseCoordinateFormat(ReadAppSetting("initConvertCoordinates"));
        }

        private void RefreshCoordinateDisplay()
        {
            if (!_hasValidFix ||
                !_currentLatitude.HasValue ||
                !_currentLongitude.HasValue)
            {
                lblLat.Text = "---";
                lblLon.Text = "---";
                return;
            }
            lblLat.Text = CoordinateFormatter.FormatLatitude(_currentLatitude.Value, CurrentCoordinateFormat);
            lblLon.Text = CoordinateFormatter.FormatLongitude(_currentLongitude.Value, CurrentCoordinateFormat);
        }

        private static CoordinateFormat ParseCoordinateFormat(string value)
        {
            switch (value?.Trim().ToLowerInvariant())
            {
                case "dd":
                    return CoordinateFormat.Dd;

                case "ddm":
                    return CoordinateFormat.Ddm;

                case "dms":
                    return CoordinateFormat.Dms;

                case "nmea":
                    return CoordinateFormat.Nmea;

                default:
                    return CoordinateFormat.Dd;
            }
        }

        private void CopyLatitude_Click(object sender, EventArgs e)
        {
            if (!_currentLatitude.HasValue)
                return;
            Clipboard.SetText(lblLat.Text);
        }

        private void CopyLongitude_Click(object sender, EventArgs e)
        {
            if (!_currentLongitude.HasValue)
                return;
            Clipboard.SetText(lblLon.Text);
        }

        private void CopyPosition_Click(object sender, EventArgs e)
        {
            if (!_currentLatitude.HasValue || !_currentLongitude.HasValue)
                return;
            Clipboard.SetText($"{lblLat.Text}, {lblLon.Text}");
        }

        private void messageMonitorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_messageMonitor == null || _messageMonitor.IsDisposed)
            {
                _messageMonitor = new MessageMonitorForm();
                _messageMonitor.SetTooltipsEnabled(chkShowTooltips.Checked);
            }

            _messageMonitor.Show();
            _messageMonitor.BringToFront();
        }

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                ars.MessageSent -= Ars_MessageSent;
                sonarViewRelay.MessageSent -= Ars_MessageSent;

                if (_gpsListener != null)
                {
                    await _gpsListener.StopAsync();
                }

                if (ars != null)
                {
                    await ars.StopAsync();
                    await sonarViewRelay.StopAsync();
                }

                if (_messageMonitor != null && !_messageMonitor.IsDisposed)
                {
                    _messageMonitor.Close();
                }
            }
            catch
            {
                // Ignore shutdown exceptions
            }

            base.OnFormClosing(e);
        }

        private void GetSavedComPort()
        {
            _GpsComPort = ReadAppSetting("ComPort");
            _GpsBaudRate = int.TryParse(ReadAppSetting("BaudRate"), out int baud) ? baud : 9600;
        }

        private void chkSendGpsToCpn_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSendGpsToCpn.Checked && blnGpsRunning)
            {
                SetFieldsInactiveGPS();
            }
            else
            {
                SetFieldsActiveGPS();
            }
        }

        private void txt_PortAddressIn_TextChanged(object sender, EventArgs e)
        {
            string strMessage = string.Empty;

            if (!Check_PortNumber(txt_PortAddressIn.Text))
            {
                strMessage = "ERROR: invalid format for port number '" + txt_PortAddressIn.Text + "' -> max 65535\n\n";
                strMessage += "Enter correct port number and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_PortAddressIn.Text = string.Empty;
                txt_PortAddressIn.Focus();
                return;
            }
            portAddressIn = Convert.ToInt32(txt_PortAddressIn.Text);
        }

        private void txt_IPAddressIn_TextChanged(object sender, EventArgs e)
        {
            string strMessage = string.Empty;

            if (!Check_IpAddress(txt_IPAddressIn.Text))
            {
                strMessage = "ERROR: invalid format for IP address '" + txt_IPAddressIn.Text + "' -> 255.255.255.255\n\n";
                strMessage += "Enter correct IP address and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_IPAddressIn.Text = string.Empty;
                txt_IPAddressIn.Focus();
                return;
            }
            IpAddressIn = (txt_IPAddressIn.Text.Trim());
        }

        private void txt_IPAddressOut_TextChanged(object sender, EventArgs e)
        {
            string strMessage = string.Empty;

            if ((txt_IPAddressOut.Text != string.Empty) && (!Check_IpAddress(txt_IPAddressOut.Text)))
            {
                strMessage = "ERROR: invalid format for IP address '" + txt_IPAddressOut.Text + "' -> 255.255.255.255\n\n";
                strMessage += "Enter correct IP address and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_IPAddressOut.Text = string.Empty;
                txt_IPAddressOut.Focus();
                return;
            }
            IpAddressOut = (txt_IPAddressOut.Text.Trim());
        }

        private void txt_PortAddressAISOut_TextChanged(object sender, EventArgs e)
        {
            string strMessage = string.Empty;

            if (!Check_PortNumber(txt_PortAddressAISOut.Text))
            {
                strMessage = "ERROR: invalid format for port number '" + txt_PortAddressAISOut.Text + "' -> max 65535\n\n";
                strMessage += "Enter correct port number and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_PortAddressAISOut.Text = string.Empty;
                txt_PortAddressAISOut.Focus();
                return;
            }
            portAddressAisOut = Convert.ToInt32(txt_PortAddressAISOut.Text.Trim());
        }

        private void txt_PortAddressGPSOut_TextChanged(object sender, EventArgs e)
        {
            string strMessage = string.Empty;

            if (!Check_PortNumber(txt_PortAddressGPSOut.Text))
            {
                strMessage = "ERROR: invalid format for port number '" + txt_PortAddressGPSOut.Text + "' -> max 65535\n\n";
                strMessage += "Enter correct port number and save settings.";
                MessageBox.Show(strMessage, "ScubaBase ROV2AIS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_PortAddressGPSOut.Text = string.Empty;
                txt_PortAddressGPSOut.Focus();
                return;
            }
            portAddressGpsOut = Convert.ToInt32(txt_PortAddressGPSOut.Text);
        }
    }
}

