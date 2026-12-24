using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace ROV2AIS
{
    public partial class MessageMonitorForm : Form
    {
        private readonly int MaxEntries = int.TryParse(Rov2Ais.ReadAppSetting("MaxEntries"), out int maxEntries) ? maxEntries : 5000;

        private readonly int NotifyEvery = int.TryParse(Rov2Ais.ReadAppSetting("NotifyEvery"), out int notifyEvery) ? notifyEvery : 1000;

        private int _messageCount = 0;
        private readonly List<LogEntry> _entries = new();
        private bool _paused;
        private volatile bool _isClosing;
        private readonly object _entriesLock = new();
        public void SetTooltipsEnabled(bool enabled)
        {
            toolTip1.Active = enabled;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string OpenComPort { get; set; } = "COM3";
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int OpenComBaud { get; set; } = 9600;

        public MessageMonitorForm()
        {
            InitializeComponent();
            typeof(System.Windows.Forms.ListView).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.SetProperty,
                null,
                lvMessages,
                new object[] { true });

            chkGPS.Checked = true;
            chkAIS.Checked = true;
            chkROVL.Checked = true;
            chkSYSTEM.Checked = true;
            chkAutoScroll.Checked = true;

            btnApplyFilter.Click += btnApplyFilter_Click;
            btnClearFilter.Click += btnClearFilter_Click;
            btnPause.Click += btnPause_Click;
            btnClearLog.Click += btnClearLog_Click;
            btnSaveLog.Click += btnSaveLog_Click;

            MessageLogger.MessageLogged += MessageLogger_MessageLogged;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            MessageLogger.MessageLogged -= MessageLogger_MessageLogged;
            base.OnFormClosed(e);
        }

        private void ApplyFilter()
        {
            if (_isClosing || IsDisposed || Disposing)
                return;

            List<LogEntry> snapshot;

            lock (_entriesLock)
            {
                snapshot = _entries.ToList();
            }

            lvMessages.BeginUpdate();

            try
            {
                lvMessages.Items.Clear();

                foreach (var entry in snapshot)
                {
                    if (!PassesFilter(entry))
                        continue;

                    ListViewItem item = new(entry.Timestamp.ToString("HH:mm:ss"));

                    item.SubItems.Add(entry.Direction);
                    item.SubItems.Add(entry.Source);
                    item.SubItems.Add(entry.Endpoint);
                    // In # characters
                    //item.SubItems.Add(entry.Message.Length.ToString());
                    // In # bytes
                    item.SubItems.Add(Encoding.ASCII.GetByteCount(entry.Message).ToString());
                    item.SubItems.Add(entry.Message);

                    lvMessages.Items.Add(item);
                }
            }
            finally
            {
                lvMessages.EndUpdate();
            }
        }

        private bool PassesFilter(LogEntry entry)
        {
            if (!chkRX.Checked && entry.Direction == "RX")
                return false;
            if (!chkTX.Checked && entry.Direction == "TX")
                return false;
            if (!chkGPS.Checked && entry.Source == "GPS")
                return false;
            if (!chkAIS.Checked && entry.Source == "AIS")
                return false;
            if (!chkROVL.Checked && entry.Source == "ROVL")
                return false;
            if (!chkSYSTEM.Checked && entry.Source == "SYSTEM")
                return false;

            string filter = txtFilter.Text.Trim();

            if (string.IsNullOrWhiteSpace(filter))
                return true;

            string[] patterns = filter.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);

            return patterns.Any(p => entry.Message.Contains(p.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private void btnApplyFilter_Click(object? sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void btnClearFilter_Click(object? sender, EventArgs e)
        {
            txtFilter.Clear();
            ApplyFilter();
        }

        private void btnPause_Click(object? sender, EventArgs e)
        {
            _paused = !_paused;

            btnPause.Text = _paused ? "Resume" : "Pause";
        }

        private void btnClearLog_Click(object? sender, EventArgs e)
        {
            _entries.Clear();

            lvMessages.BeginUpdate();

            try
            {
                lvMessages.Items.Clear();
            }
            finally
            {
                lvMessages.EndUpdate();
            }
        }

        private void btnSaveLog_Click(object? sender, EventArgs e)
        {
            SaveFileDialog dlg = new();

            dlg.Filter = "Text Files (*.txt)|*.txt";

            if (dlg.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            using StreamWriter sw = new(dlg.FileName);

            foreach (var entry in _entries)
            {
                sw.WriteLine($"{entry.Timestamp:HH:mm:ss}\t" + $"{entry.Direction}\t" + $"{entry.Source}\t" + $"{entry.Message}");
            }
        }

        private void MessageMonitorForm_Resize(object sender, EventArgs e)
        {
            colMessage.Width = lvMessages.ClientSize.Width - colTime.Width - colDirection.Width - colSource.Width - colEndpoint.Width - colLength.Width - 5;
        }

        private void AddEntry(LogEntry entry)
        {
            //int messageLength = string.IsNullOrEmpty(entry.Message) ? 0 : entry.Message.Length;

            if (_isClosing)
                return;

            if (entry.Source != "MONITOR")
            {
                _messageCount++;
                CheckBufferStatus();
            }

            int messageLength =
                string.IsNullOrEmpty(entry.Message)
                    ? 0
                    : entry.Message.Length;

            lock (_entriesLock)
            {
                _entries.Add(entry);
            }

            if (!PassesFilter(entry))
                return;

            ListViewItem item =
            new(entry.Timestamp.ToString("HH:mm:ss"));

            item.SubItems.Add(entry.Direction);
            item.SubItems.Add(entry.Source);
            item.SubItems.Add(entry.Endpoint);
            item.SubItems.Add(messageLength.ToString());
            item.SubItems.Add(entry.Message);

            lvMessages.Items.Add(item);

            if (chkAutoScroll.Checked &&
            lvMessages.Items.Count > 0)
            {
                lvMessages.EnsureVisible(
                lvMessages.Items.Count - 1);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _isClosing = true;

            MessageLogger.MessageLogged -= MessageLogger_MessageLogged;

            base.OnFormClosing(e);
        }

        private void MessageLogger_MessageLogged(LogEntry entry)
        {
            if (_paused || _isClosing)
                return;

            try
            {
                if (IsDisposed || Disposing || !IsHandleCreated)
                    return;

                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() =>
                    {
                        if (_isClosing || IsDisposed || Disposing || !IsHandleCreated)
                            return;

                        AddEntry(entry);
                    }));
                }
                else
                {
                    AddEntry(entry);
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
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
            sb.AppendLine(Rov2Ais.ReadAppSetting("txtFilter1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("txtFilter2"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("txtFilter3"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("txtFilter4"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("txtFilter5"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("txtFilter6"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("txtFilter7"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("txtFilter8"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("txtFilter9"));
            toolTip1.SetToolTip(txtFilter, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkRX1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkRX2"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkRX3"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkRX4"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkRX5"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkRX6"));
            toolTip1.SetToolTip(chkRX, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkTX1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkTX2"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkTX3"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkTX4"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkTX5"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkTX6"));
            toolTip1.SetToolTip(chkTX, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAutoScroll1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAutoScroll2"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAutoScroll3"));
            toolTip1.SetToolTip(chkAutoScroll, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkSYSTEM1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkSYSTEM2"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkSYSTEM3"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkSYSTEM4"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkSYSTEM5"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkSYSTEM6"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkSYSTEM7"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkSYSTEM8"));
            toolTip1.SetToolTip(chkSYSTEM, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkROVL1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkROVL2"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkROVL3"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkROVL4"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkROVL5"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkROVL6"));
            toolTip1.SetToolTip(chkROVL, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAIS1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAIS2"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkAIS3"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkAIS4"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAIS5"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkAIS6"));
            toolTip1.SetToolTip(chkAIS, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkGPS1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkGPS2"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkGPS3"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkGPS4"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkGPS5"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("chkGPS6"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkGPS7"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("chkGPS8"));
            toolTip1.SetToolTip(chkGPS, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnUncheckAll1"));
            toolTip1.SetToolTip(btnUncheckAll, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnApplyFilter1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnApplyFilter2"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnApplyFilter3"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("btnApplyFilter4"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("btnApplyFilter5"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnApplyFilter6"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnApplyFilter7"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnApplyFilter8"));
            toolTip1.SetToolTip(btnApplyFilter, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClearFilter1"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClearFilter2"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClearFilter3"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClearFilter4"));
            toolTip1.SetToolTip(btnClearFilter, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnPause1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnPause2"));
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnPause3"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnPause4"));
            toolTip1.SetToolTip(btnPause, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClearLog1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClearLog2"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClearLog3"));
            //sb.AppendLine();
            toolTip1.SetToolTip(btnClearLog, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnSaveLog1"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnSaveLog2"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("btnSaveLog3"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("btnSaveLog4"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("btnSaveLog5"));
            sb.AppendLine("\t• " + Rov2Ais.ReadAppSetting("btnSaveLog6"));
            //sb.AppendLine();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnSaveLog7"));
            toolTip1.SetToolTip(btnSaveLog, sb.ToString());
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnClose1"));
            toolTip1.SetToolTip(btnClose, sb.ToString());
        }

        private void MessageMonitorForm_Load(object sender, EventArgs e)
        {
            GetToolTips();
        }

        private void btnUncheckAll_Click(object sender, EventArgs e)
        {
            chkGPS.Checked = false;
            chkAIS.Checked = false;
            chkROVL.Checked = false;
            chkSYSTEM.Checked = false;
            chkRX.Checked = false;
            chkTX.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClearMessages_Click(object sender, EventArgs e)
        {
            lvMessages.Items.Clear();
            lvMessages.Refresh();
        }

        public static string CreateEndpoint(string source, string portName = "", int baudRate = 0, string ip = "", int port = 0)
        {
            return source switch
            {
                "GPS" when !string.IsNullOrWhiteSpace(portName)
                    => $"{portName} @ {baudRate}",

                _ when !string.IsNullOrWhiteSpace(ip)
                    => $"{ip}:{port}",

                _ => "-"
            };
        }

        private void CheckBufferStatus()
        {
            if (_messageCount > 0 && _messageCount % NotifyEvery == 0)
            {
                AddMonitorMessage($"Message Monitor contains {_messageCount} entries.");
            }

            if (_messageCount >= MaxEntries)
            {
                AddMonitorMessage($"Message Monitor contains {_messageCount} entries.");

                _entries.Clear();
                lvMessages.Items.Clear();

                _messageCount = 0;
            }
        }

        private void AddMonitorMessage(string message)
        {
            LogEntry entry = new LogEntry
            {
                Timestamp = DateTime.Now,
                Direction = "SYSTEM",
                Source = "MONITOR",
                Endpoint = "-",
                Message = message
            };

            _entries.Add(entry);

            ListViewItem item = new(entry.Timestamp.ToString("HH:mm:ss"));
            item.SubItems.Add(entry.Direction);
            item.SubItems.Add(entry.Source);
            item.SubItems.Add(entry.Endpoint);
            item.SubItems.Add(entry.Message.Length.ToString());
            item.SubItems.Add(entry.Message);

            lvMessages.Items.Add(item);
        }


    }


}