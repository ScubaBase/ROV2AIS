using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace ROV2AIS
{
    public partial class TopsideGps : Form
    {
        private AisUpdRelayService _relayService;
        public event EventHandler GpsSettingsChanged;
        public event EventHandler CoordinateFormatChanged;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string GpsComPort
        {
            get => cbxComPort.Text.Trim();
            set => cbxComPort.Text = value;
        }
        public void SetTooltipsEnabled(bool enabled)
        {
            toolTip1.Active = enabled;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int GpsBaudRate
        {
            get => int.TryParse(cbxBaudRate.Text, out int baud) ? baud : 9600;
            set => cbxBaudRate.Text = value.ToString();
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public CoordinateFormat SelectedCoordinateFormat { get; set; }
        string baudRateList = string.Empty;

        public TopsideGps()
        {
            InitializeComponent();
            InitializeBaudRateComboBox();
            // Remove Anchored
            //chkAnchored.CheckedChanged += (s, e) => AnchoredChanged?.Invoke(this, EventArgs.Empty);
            cbxComPort.TextChanged += (s, e) => GpsSettingsChanged?.Invoke(this, EventArgs.Empty);
            cbxBaudRate.TextChanged += (s, e) => GpsSettingsChanged?.Invoke(this, EventArgs.Empty);
            rbnNMEA.CheckedChanged += rbnCoordinateFormat_CheckedChanged;
            rbnDD.CheckedChanged += rbnCoordinateFormat_CheckedChanged;
            rbnDDM.CheckedChanged += rbnCoordinateFormat_CheckedChanged;
            rbnDMS.CheckedChanged += rbnCoordinateFormat_CheckedChanged;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            MessageLogger.Log("SYSTEM", "GPS", "-", "Topside GPS settings closed");
            this.Close();
        }

        private void SetComPortValues()
        {
            bool blnAutoDetection = false;

            cbxComPort.Text = Rov2Ais.ReadAppSetting("ComPort");
            cbxBaudRate.Text = Rov2Ais.ReadAppSetting("BaudRate");
            cbxDataBits.Text = Rov2Ais.ReadAppSetting("DataBits");
            cbxStopBits.Text = Rov2Ais.ReadAppSetting("StopBits");
            cbxParityBits.Text = Rov2Ais.ReadAppSetting("ParityBits");
            if (Boolean.TryParse(Rov2Ais.ReadAppSetting("autodetection"), out blnAutoDetection))
            {
                chkAutoDetection.Checked = blnAutoDetection;
            }
        }

        private async void TopsideGps_Load(object sender, EventArgs e)
        {
            MessageLogger.Log("SYSTEM", "GPS", "-", "Topside GPS settings opened");

            string[] ports = TopsideGpsListener.GetAvailablePorts();
            cbxComPort.Items.AddRange(ports);
            SetComPortValues();
            InitCoordinateFormat();
            GetToolTips();
            AlignStartStopBtn();
            if (chkAutoDetection.Checked)
            {
                await RefreshAndDetectComPortsAsync();
            }
        }

        private void InitCoordinateFormat()
        {
            switch (SelectedCoordinateFormat)
            {
                case CoordinateFormat.Dd:
                    rbnDD.Checked = true;
                    break;

                case CoordinateFormat.Ddm:
                    rbnDDM.Checked = true;
                    break;

                case CoordinateFormat.Dms:
                    rbnDMS.Checked = true;
                    break;

                case CoordinateFormat.Nmea:
                    rbnNMEA.Checked = true;
                    break;

                default:
                    rbnDD.Checked = true;
                    break;
            }
        }

        private void btnSaveConfiguration_Click(object sender, EventArgs e)
        {
            Rov2Ais.AddUpdateAppSetting("comport", cbxComPort.Text);
            Rov2Ais.AddUpdateAppSetting("baudrate", cbxBaudRate.Text);
            Rov2Ais.AddUpdateAppSetting("databits", cbxDataBits.Text);
            Rov2Ais.AddUpdateAppSetting("stopbits", cbxStopBits.Text);
            Rov2Ais.AddUpdateAppSetting("paritybits", cbxParityBits.Text);
            Rov2Ais.AddUpdateAppSetting("autodetection", (chkAutoDetection.Checked) ? "true" : "false");

            string value = CurrentCoordinateFormat switch
            {
                CoordinateFormat.Dd => "dd",
                CoordinateFormat.Ddm => "ddm",
                CoordinateFormat.Dms => "dms",
                CoordinateFormat.Nmea => "nmea",
                _ => "dd"
            };
            Rov2Ais.AddUpdateAppSetting("initConvertCoordinates", value);
            MessageLogger.Log("SYSTEM", "GPS", "-", $"GPS configuration saved.");
        }

        private async Task RefreshAndDetectComPortsAsync()
        {
            MessageLogger.Log("SYSTEM", "GPS", "-", "Scanning COM ports for GPS receiver");

            btnScanGps.Enabled = false;
            lblGpsStatus.Text = "Scanning COM ports for GPS...";

            try
            {
                string[] ports = TopsideGpsListener.GetAvailablePorts();
                cbxComPort.Items.Clear();
                cbxComPort.Items.AddRange(ports);

                if (ports.Length == 0)
                {
                    lblGpsStatus.Text = "No COM ports found";
                    return;
                }

                var progress = new Progress<int>(baud => lblGpsStatus.Text = $"Scanning COM ports at {baud} baud...");

                // Probe ports across common GPS baud rates
                var result = await TopsideGpsListener.AutoDetectGpsPortAndBaudAsync(timeoutMsPerBaud: 1300, baudProgress: progress);

                if (result is { } detected)
                {
                    MessageLogger.Log("SYSTEM", "GPS", "-", $"GPS detected on {detected.PortName} @ {detected.BaudRate} baud");
                    cbxComPort.SelectedItem = detected.PortName;
                    cbxBaudRate.SelectedItem = detected.BaudRate;
                    lblGpsStatus.Text = $"GPS detected on {detected.PortName} ({detected.BaudRate} baud)";
                }
                else
                {
                    MessageLogger.Log("SYSTEM", "GPS", "-", "No active NMEA stream detected");
                    // Fallback to the first available port if dongle isn't streaming yet
                    cbxComPort.SelectedIndex = 0;
                    lblGpsStatus.Text = "No active NMEA stream detected; select port manually";
                }
            }
            finally
            {
                btnScanGps.Enabled = true;
            }
        }

        private async void btnScanGps_Click(object sender, EventArgs e)
        {
            await RefreshAndDetectComPortsAsync();
        }

        private void InitializeBaudRateComboBox()
        {
            //cbxBaudRate.DropDownStyle = ComboBoxStyle.DropDownList; // Prevents invalid manual typing
            //cbxBaudRate.Items.Clear();
            //cbxBaudRate.Items.AddRange(new object[] { 4800, 9600, 19200, 38400, 57600, 115200 });
            //cbxBaudRate.SelectedItem = 9600; // Default selection



            cbxBaudRate.DropDownStyle = ComboBoxStyle.DropDownList; // Prevents invalid manual typing
            cbxBaudRate.Items.Clear();

            baudRateList = Rov2Ais.ReadAppSetting("baudratelist");

            foreach (string rate in baudRateList.Split(','))
            {
                if (int.TryParse(rate.Trim(), out int baudRate))
                {
                    cbxBaudRate.Items.Add(baudRate);
                }
            }

            int defaultBaudRate = 9600;
            int.TryParse(Rov2Ais.ReadAppSetting("defaultbaudrate"), out defaultBaudRate);

            if (cbxBaudRate.Items.Contains(defaultBaudRate))
                cbxBaudRate.SelectedItem = defaultBaudRate;
            else if (cbxBaudRate.Items.Count > 0)
                cbxBaudRate.SelectedIndex = 0;
        }

        private void btnConnectGPS_Click(object sender, EventArgs e)
        {
            if (cbxComPort.SelectedItem is not string portName)
            {
                lblGpsStatus.Text = "Please select a COM port.";
                return;
            }

            int baudRate = cbxBaudRate.SelectedItem is int baud ? baud : 9600;

            if (Owner is Rov2Ais frm)
            {
                MessageLogger.Log("SYSTEM", "GPS", "-", $"Connecting to GPS on {cbxComPort.Text} @ {cbxBaudRate.Text} baud");
                frm.StartGps();
            }

            btnConnectGPS.Visible = false;
            btnDisconnectGPS.Visible = true;
        }

        private void AlignStartStopBtn()
        {
            btnConnectGPS.Visible = true;
            btnDisconnectGPS.Visible = false;
            btnDisconnectGPS.Location = btnConnectGPS.Location;
        }

        private async void btnDisconnectGPS_Click_1(object sender, EventArgs e)
        {
            if (Owner is Rov2Ais frm)
            {
                MessageLogger.Log("SYSTEM", "GPS", "-", "Disconnecting GPS");
                await frm.StopGpsAsync();
            }

            btnConnectGPS.Visible = true;
            btnDisconnectGPS.Visible = false;
            System.Media.SystemSounds.Exclamation.Play();
        }

        public void SetGpsRunning(bool connected)
        {
            btnConnectGPS.Visible = !connected;
            btnDisconnectGPS.Visible = connected;

            cbxComPort.Enabled = !connected;
            cbxBaudRate.Enabled = !connected;
            cbxDataBits.Enabled = !connected;
            cbxStopBits.Enabled = !connected;
            cbxParityBits.Enabled = !connected;

            chkAutoDetection.Enabled = !connected;
            btnScanGps.Enabled = !connected;
        }

        private void GetToolTips()
        {
            StringBuilder sb = new StringBuilder();

            // Tooltip settings
            toolTip1.AutoPopDelay = 120000; // Tooltip stays visible (msec)
            toolTip1.InitialDelay = 200;    // Delay before showing tooltip (msec)
            toolTip1.ReshowDelay = 100;     // Delay before re-showing tooltip (msec)
            toolTip1.ShowAlways = true;

            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("cbxComPort1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("cbxComPort2"));
            toolTip1.SetToolTip(cbxComPort, sb.ToString());
            //sb.Clear();
            //sb.AppendLine(Rov2Ais.ReadAppSetting("cbxBaudRate1"));;
            //toolTip1.SetToolTip(cbxBaudRate, sb.ToString());
            toolTip1.SetToolTip(cbxBaudRate, baudRateList);
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("cbxDataBits1"));
            toolTip1.SetToolTip(cbxDataBits, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("cbxStopBits1"));
            toolTip1.SetToolTip(cbxStopBits, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("cbxParityBits1"));
            toolTip1.SetToolTip(cbxParityBits, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAutoDetection1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAutoDetection2"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAutoDetection3"));
            toolTip1.SetToolTip(chkAutoDetection, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnSaveConfiguration1"));
            toolTip1.SetToolTip(btnSaveConfiguration, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnScanGps1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnScanGps2"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnScanGps3"));
            toolTip1.SetToolTip(btnScanGps, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnConnectGPS1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnConnectGPS2"));
            toolTip1.SetToolTip(btnConnectGPS, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnDisconnectGPS1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnDisconnectGPS2"));
            toolTip1.SetToolTip(btnDisconnectGPS, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClose1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClose2"));
            toolTip1.SetToolTip(btnClose, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("ddformat1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("ddformat2"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("ddformat3"));
            toolTip1.SetToolTip(rbnDD, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("nmeaformat1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("nmeaformat2"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("nmeaformat3"));
            toolTip1.SetToolTip(rbnNMEA, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("dmsformat1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("dmsformat2"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("dmsformat3"));
            toolTip1.SetToolTip(rbnDMS, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("ddmformat1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("ddmformat2"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("ddmformat3"));
            toolTip1.SetToolTip(rbnDDM, sb.ToString());
        }

        private void rbnCoordinateFormat_CheckedChanged(object sender, EventArgs e)
        {
            if (((System.Windows.Forms.RadioButton)sender).Checked) {
                MessageLogger.Log("SYSTEM", "GPS", "-", $"Coordinate format changed to {CurrentCoordinateFormat}");
                CoordinateFormatChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public CoordinateFormat CurrentCoordinateFormat
        {
            get
            {
                if (rbnNMEA.Checked)
                    return CoordinateFormat.Nmea;

                if (rbnDD.Checked)
                    return CoordinateFormat.Dd;

                if (rbnDDM.Checked)
                    return CoordinateFormat.Ddm;

                if (rbnDMS.Checked)
                    return CoordinateFormat.Dms;

                return CoordinateFormat.Dd;
            }
        }
    }
}
