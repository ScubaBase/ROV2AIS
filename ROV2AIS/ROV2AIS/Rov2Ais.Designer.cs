namespace ROV2AIS
{
    partial class Rov2Ais
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Rov2Ais));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            GpsToolStripMenuItem = new ToolStripMenuItem();
            messageMonitorToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            textBox1 = new TextBox();
            groupBox1 = new GroupBox();
            chkShowTooltips = new CheckBox();
            groupBox3 = new GroupBox();
            label19 = new Label();
            chkSendGpsToCpn = new CheckBox();
            label18 = new Label();
            lblDelayUnitsGPS = new Label();
            lblTrackBarGpsMax = new Label();
            lblTrackBarAisMax = new Label();
            lblTrackBarGpsMin = new Label();
            lblSpeedThresholdGPS = new Label();
            trackBar2 = new TrackBar();
            txt_PortAddressGPSOut = new TextBox();
            label17 = new Label();
            lblStatusDot = new Label();
            lblTrackBarAisMin = new Label();
            lblSpeedThresholdAIS = new Label();
            lblDelayUnitsAIS = new Label();
            label10 = new Label();
            label9 = new Label();
            trackBar1 = new TrackBar();
            rbnMinutes = new RadioButton();
            rbnSeconds = new RadioButton();
            lblMessagesSent = new Label();
            label8 = new Label();
            label7 = new Label();
            txtMMSINumber = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txt_PortAddressAISOut = new TextBox();
            txt_IPAddressOut = new TextBox();
            groupBox2 = new GroupBox();
            cbxCeruleanInterface = new ComboBox();
            label6 = new Label();
            txt_PortAddressIn = new TextBox();
            label3 = new Label();
            txt_IPAddressIn = new TextBox();
            label2 = new Label();
            label1 = new Label();
            toolTip1 = new ToolTip(components);
            toolTip2 = new ToolTip(components);
            label11 = new Label();
            scrollingTextLabel = new ScrollingTextLabel();
            btnSaveSettings = new Button();
            btnStartSending = new Button();
            btnClose = new Button();
            btnStopSending = new Button();
            lblGpsStatus = new Label();
            gpsSignalMeter = new GpsSignalMeter();
            btnStartGPS = new Button();
            lblSats = new Label();
            lblHeading = new Label();
            lblLat = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            copyLatitudeToolStripMenuItem = new ToolStripMenuItem();
            copyLongitudeToolStripMenuItem = new ToolStripMenuItem();
            copyPositionToolStripMenuItem = new ToolStripMenuItem();
            lblLon = new Label();
            btnStopGPS = new Button();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            groupBox2.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, GpsToolStripMenuItem, messageMonitorToolStripMenuItem, aboutToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1008, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(54, 29);
            fileToolStripMenuItem.Text = "&File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(141, 34);
            exitToolStripMenuItem.Text = "&Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // GpsToolStripMenuItem
            // 
            GpsToolStripMenuItem.Name = "GpsToolStripMenuItem";
            GpsToolStripMenuItem.Size = new Size(126, 29);
            GpsToolStripMenuItem.Text = "Topside GPS";
            GpsToolStripMenuItem.Click += GPSToolStripMenuItem_Click;
            // 
            // messageMonitorToolStripMenuItem
            // 
            messageMonitorToolStripMenuItem.Name = "messageMonitorToolStripMenuItem";
            messageMonitorToolStripMenuItem.Size = new Size(167, 29);
            messageMonitorToolStripMenuItem.Text = "Message Monitor";
            messageMonitorToolStripMenuItem.Click += messageMonitorToolStripMenuItem_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(78, 29);
            aboutToolStripMenuItem.Text = "&About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Red;
            textBox1.Cursor = Cursors.No;
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(20, 48);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(970, 215);
            textBox1.TabIndex = 1;
            textBox1.TabStop = false;
            textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkShowTooltips);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Font = new Font("Segoe UI", 9F);
            groupBox1.Location = new Point(20, 429);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(970, 598);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "UDP Communication Settings";
            // 
            // chkShowTooltips
            // 
            chkShowTooltips.AutoSize = true;
            chkShowTooltips.Location = new Point(788, 30);
            chkShowTooltips.Name = "chkShowTooltips";
            chkShowTooltips.RightToLeft = RightToLeft.Yes;
            chkShowTooltips.Size = new Size(149, 29);
            chkShowTooltips.TabIndex = 2;
            chkShowTooltips.Text = "Show Tooltips";
            chkShowTooltips.UseVisualStyleBackColor = true;
            chkShowTooltips.CheckedChanged += chkTooltip_CheckedChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label19);
            groupBox3.Controls.Add(chkSendGpsToCpn);
            groupBox3.Controls.Add(label18);
            groupBox3.Controls.Add(lblDelayUnitsGPS);
            groupBox3.Controls.Add(lblTrackBarGpsMax);
            groupBox3.Controls.Add(lblTrackBarAisMax);
            groupBox3.Controls.Add(lblTrackBarGpsMin);
            groupBox3.Controls.Add(lblSpeedThresholdGPS);
            groupBox3.Controls.Add(trackBar2);
            groupBox3.Controls.Add(txt_PortAddressGPSOut);
            groupBox3.Controls.Add(label17);
            groupBox3.Controls.Add(lblStatusDot);
            groupBox3.Controls.Add(lblTrackBarAisMin);
            groupBox3.Controls.Add(lblSpeedThresholdAIS);
            groupBox3.Controls.Add(lblDelayUnitsAIS);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(trackBar1);
            groupBox3.Controls.Add(rbnMinutes);
            groupBox3.Controls.Add(rbnSeconds);
            groupBox3.Controls.Add(lblMessagesSent);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(txtMMSINumber);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(txt_PortAddressAISOut);
            groupBox3.Controls.Add(txt_IPAddressOut);
            groupBox3.Location = new Point(30, 216);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(906, 359);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Outgoing (to OpneCPN)";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.Black;
            label19.ForeColor = Color.White;
            label19.Location = new Point(329, 308);
            label19.Name = "label19";
            label19.Size = new Size(44, 25);
            label19.TabIndex = 30;
            label19.Text = "GPS";
            // 
            // chkSendGpsToCpn
            // 
            chkSendGpsToCpn.AutoSize = true;
            chkSendGpsToCpn.Checked = true;
            chkSendGpsToCpn.CheckState = CheckState.Checked;
            chkSendGpsToCpn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkSendGpsToCpn.Location = new Point(676, 295);
            chkSendGpsToCpn.Name = "chkSendGpsToCpn";
            chkSendGpsToCpn.Size = new Size(183, 29);
            chkSendGpsToCpn.TabIndex = 25;
            chkSendGpsToCpn.Text = "Send GPS to CPN";
            chkSendGpsToCpn.UseVisualStyleBackColor = true;
            chkSendGpsToCpn.CheckedChanged += chkSendGpsToCpn_CheckedChanged;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.Black;
            label18.ForeColor = Color.White;
            label18.Location = new Point(329, 244);
            label18.Name = "label18";
            label18.Size = new Size(39, 25);
            label18.TabIndex = 29;
            label18.Text = "AIS";
            // 
            // lblDelayUnitsGPS
            // 
            lblDelayUnitsGPS.AutoSize = true;
            lblDelayUnitsGPS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDelayUnitsGPS.Location = new Point(277, 139);
            lblDelayUnitsGPS.Name = "lblDelayUnitsGPS";
            lblDelayUnitsGPS.Size = new Size(145, 25);
            lblDelayUnitsGPS.TabIndex = 28;
            lblDelayUnitsGPS.Text = "Delay GPS (sec)";
            // 
            // lblTrackBarGpsMax
            // 
            lblTrackBarGpsMax.AutoSize = true;
            lblTrackBarGpsMax.BackColor = Color.Black;
            lblTrackBarGpsMax.Font = new Font("Segoe UI", 7F);
            lblTrackBarGpsMax.ForeColor = Color.White;
            lblTrackBarGpsMax.Location = new Point(573, 310);
            lblTrackBarGpsMax.Name = "lblTrackBarGpsMax";
            lblTrackBarGpsMax.Size = new Size(25, 19);
            lblTrackBarGpsMax.TabIndex = 27;
            lblTrackBarGpsMax.Text = "10";
            // 
            // lblTrackBarAisMax
            // 
            lblTrackBarAisMax.AutoSize = true;
            lblTrackBarAisMax.BackColor = Color.Black;
            lblTrackBarAisMax.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTrackBarAisMax.ForeColor = Color.White;
            lblTrackBarAisMax.Location = new Point(572, 248);
            lblTrackBarAisMax.Name = "lblTrackBarAisMax";
            lblTrackBarAisMax.Size = new Size(25, 19);
            lblTrackBarAisMax.TabIndex = 26;
            lblTrackBarAisMax.Text = "60";
            // 
            // lblTrackBarGpsMin
            // 
            lblTrackBarGpsMin.AutoSize = true;
            lblTrackBarGpsMin.BackColor = Color.Black;
            lblTrackBarGpsMin.Font = new Font("Segoe UI", 7F);
            lblTrackBarGpsMin.ForeColor = Color.White;
            lblTrackBarGpsMin.Location = new Point(106, 309);
            lblTrackBarGpsMin.Name = "lblTrackBarGpsMin";
            lblTrackBarGpsMin.Size = new Size(17, 19);
            lblTrackBarGpsMin.TabIndex = 25;
            lblTrackBarGpsMin.Text = "1";
            // 
            // lblSpeedThresholdGPS
            // 
            lblSpeedThresholdGPS.AutoSize = true;
            lblSpeedThresholdGPS.Location = new Point(428, 139);
            lblSpeedThresholdGPS.Name = "lblSpeedThresholdGPS";
            lblSpeedThresholdGPS.Size = new Size(22, 25);
            lblSpeedThresholdGPS.TabIndex = 24;
            lblSpeedThresholdGPS.Text = "0";
            // 
            // trackBar2
            // 
            trackBar2.BackColor = Color.Black;
            trackBar2.Location = new Point(94, 271);
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(510, 69);
            trackBar2.TabIndex = 23;
            trackBar2.Scroll += trackBar2_Scroll;
            // 
            // txt_PortAddressGPSOut
            // 
            txt_PortAddressGPSOut.Location = new Point(706, 86);
            txt_PortAddressGPSOut.Name = "txt_PortAddressGPSOut";
            txt_PortAddressGPSOut.Size = new Size(150, 31);
            txt_PortAddressGPSOut.TabIndex = 22;
            txt_PortAddressGPSOut.TextChanged += txt_PortAddressGPSOut_TextChanged;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label17.Location = new Point(570, 89);
            label17.Name = "label17";
            label17.Size = new Size(87, 25);
            label17.TabIndex = 21;
            label17.Text = "Port GPS";
            // 
            // lblStatusDot
            // 
            lblStatusDot.AutoSize = true;
            lblStatusDot.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatusDot.Location = new Point(17, 194);
            lblStatusDot.Name = "lblStatusDot";
            lblStatusDot.Size = new Size(71, 81);
            lblStatusDot.TabIndex = 20;
            lblStatusDot.Text = "●";
            // 
            // lblTrackBarAisMin
            // 
            lblTrackBarAisMin.AutoSize = true;
            lblTrackBarAisMin.BackColor = Color.Black;
            lblTrackBarAisMin.Font = new Font("Segoe UI", 7F);
            lblTrackBarAisMin.ForeColor = Color.White;
            lblTrackBarAisMin.Location = new Point(105, 244);
            lblTrackBarAisMin.Name = "lblTrackBarAisMin";
            lblTrackBarAisMin.Size = new Size(17, 19);
            lblTrackBarAisMin.TabIndex = 18;
            lblTrackBarAisMin.Text = "1";
            // 
            // lblSpeedThresholdAIS
            // 
            lblSpeedThresholdAIS.AutoSize = true;
            lblSpeedThresholdAIS.Font = new Font("Segoe UI", 9F);
            lblSpeedThresholdAIS.Location = new Point(194, 139);
            lblSpeedThresholdAIS.Name = "lblSpeedThresholdAIS";
            lblSpeedThresholdAIS.Size = new Size(22, 25);
            lblSpeedThresholdAIS.TabIndex = 17;
            lblSpeedThresholdAIS.Text = "3";
            // 
            // lblDelayUnitsAIS
            // 
            lblDelayUnitsAIS.AutoSize = true;
            lblDelayUnitsAIS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDelayUnitsAIS.Location = new Point(35, 139);
            lblDelayUnitsAIS.Name = "lblDelayUnitsAIS";
            lblDelayUnitsAIS.Size = new Size(140, 25);
            lblDelayUnitsAIS.TabIndex = 16;
            lblDelayUnitsAIS.Text = "Delay AIS (sec)";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 7F);
            label10.Location = new Point(92, 182);
            label10.Name = "label10";
            label10.Size = new Size(34, 19);
            label10.TabIndex = 15;
            label10.Text = "Fast";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 7F);
            label9.Location = new Point(570, 182);
            label9.Name = "label9";
            label9.Size = new Size(37, 19);
            label9.TabIndex = 14;
            label9.Text = "Slow";
            // 
            // trackBar1
            // 
            trackBar1.BackColor = Color.Black;
            trackBar1.Location = new Point(94, 202);
            trackBar1.Minimum = 1;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(510, 69);
            trackBar1.TabIndex = 13;
            trackBar1.Value = 1;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // rbnMinutes
            // 
            rbnMinutes.AutoSize = true;
            rbnMinutes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rbnMinutes.Location = new Point(676, 243);
            rbnMinutes.Name = "rbnMinutes";
            rbnMinutes.Size = new Size(214, 29);
            rbnMinutes.TabIndex = 12;
            rbnMinutes.Text = "Delay AIS in Minutes";
            rbnMinutes.UseVisualStyleBackColor = true;
            rbnMinutes.CheckedChanged += rbnMinutes_CheckedChanged;
            // 
            // rbnSeconds
            // 
            rbnSeconds.AutoSize = true;
            rbnSeconds.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rbnSeconds.Location = new Point(675, 208);
            rbnSeconds.Name = "rbnSeconds";
            rbnSeconds.Size = new Size(215, 29);
            rbnSeconds.TabIndex = 11;
            rbnSeconds.Text = "Delay AIS in Seconds";
            rbnSeconds.UseVisualStyleBackColor = true;
            rbnSeconds.CheckedChanged += rbnSeconds_CheckedChanged;
            // 
            // lblMessagesSent
            // 
            lblMessagesSent.Location = new Point(724, 139);
            lblMessagesSent.Name = "lblMessagesSent";
            lblMessagesSent.Size = new Size(132, 28);
            lblMessagesSent.TabIndex = 10;
            lblMessagesSent.Text = "0";
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(570, 139);
            label8.Name = "label8";
            label8.Size = new Size(146, 28);
            label8.TabIndex = 9;
            label8.Text = "Messages Sent";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(35, 89);
            label7.Name = "label7";
            label7.Size = new Size(62, 25);
            label7.TabIndex = 8;
            label7.Text = "MMSI";
            // 
            // txtMMSINumber
            // 
            txtMMSINumber.Location = new Point(159, 86);
            txtMMSINumber.Name = "txtMMSINumber";
            txtMMSINumber.Size = new Size(150, 31);
            txtMMSINumber.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(570, 43);
            label4.Name = "label4";
            label4.Size = new Size(82, 25);
            label4.TabIndex = 6;
            label4.Text = "Port AIS";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(35, 43);
            label5.Name = "label5";
            label5.Size = new Size(102, 25);
            label5.TabIndex = 5;
            label5.Text = "IP Address";
            // 
            // txt_PortAddressAISOut
            // 
            txt_PortAddressAISOut.Location = new Point(706, 40);
            txt_PortAddressAISOut.Name = "txt_PortAddressAISOut";
            txt_PortAddressAISOut.Size = new Size(150, 31);
            txt_PortAddressAISOut.TabIndex = 1;
            txt_PortAddressAISOut.TextChanged += txt_PortAddressAISOut_TextChanged;
            // 
            // txt_IPAddressOut
            // 
            txt_IPAddressOut.Location = new Point(159, 40);
            txt_IPAddressOut.Name = "txt_IPAddressOut";
            txt_IPAddressOut.Size = new Size(150, 31);
            txt_IPAddressOut.TabIndex = 0;
            txt_IPAddressOut.TextChanged += txt_IPAddressOut_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cbxCeruleanInterface);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txt_PortAddressIn);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txt_IPAddressIn);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(30, 65);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(906, 127);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Incoming (from Cerulean Interface - Output)";
            // 
            // cbxCeruleanInterface
            // 
            cbxCeruleanInterface.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxCeruleanInterface.FormattingEnabled = true;
            cbxCeruleanInterface.Location = new Point(688, 79);
            cbxCeruleanInterface.Name = "cbxCeruleanInterface";
            cbxCeruleanInterface.Size = new Size(168, 33);
            cbxCeruleanInterface.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(488, 82);
            label6.Name = "label6";
            label6.Size = new Size(169, 25);
            label6.TabIndex = 6;
            label6.Text = "Cerulean Interface";
            // 
            // txt_PortAddressIn
            // 
            txt_PortAddressIn.Location = new Point(706, 35);
            txt_PortAddressIn.Name = "txt_PortAddressIn";
            txt_PortAddressIn.Size = new Size(150, 31);
            txt_PortAddressIn.TabIndex = 5;
            txt_PortAddressIn.TextChanged += txt_PortAddressIn_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(488, 38);
            label3.Name = "label3";
            label3.Size = new Size(48, 25);
            label3.TabIndex = 4;
            label3.Text = "Port";
            // 
            // txt_IPAddressIn
            // 
            txt_IPAddressIn.Location = new Point(159, 36);
            txt_IPAddressIn.Name = "txt_IPAddressIn";
            txt_IPAddressIn.Size = new Size(150, 31);
            txt_IPAddressIn.TabIndex = 3;
            txt_IPAddressIn.TextChanged += txt_IPAddressIn_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(35, 38);
            label2.Name = "label2";
            label2.Size = new Size(102, 25);
            label2.TabIndex = 0;
            label2.Text = "IP Address";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(239, 367);
            label1.Name = "label1";
            label1.Size = new Size(490, 38);
            label1.TabIndex = 3;
            label1.Text = " Send AIS tracking info to OpenCPN";
            // 
            // label11
            // 
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label11.Location = new Point(49, 1115);
            label11.Name = "label11";
            label11.Size = new Size(907, 54);
            label11.TabIndex = 4;
            label11.Text = "A special thank you to the main sponsors, whose generous support made this project possible and helped turn an idea into reality.";
            // 
            // scrollingTextLabel
            // 
            scrollingTextLabel.AutoEllipsis = true;
            scrollingTextLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            scrollingTextLabel.ForeColor = Color.Blue;
            scrollingTextLabel.Location = new Point(0, 1169);
            scrollingTextLabel.Name = "scrollingTextLabel";
            scrollingTextLabel.Set_Speed = 5;
            scrollingTextLabel.Size = new Size(1008, 35);
            scrollingTextLabel.TabIndex = 5;
            scrollingTextLabel.Text = "Abyssal Vector Robotics";
            scrollingTextLabel.TextAlign = ContentAlignment.MiddleLeft;
            scrollingTextLabel.UseCompatibleTextRendering = true;
            // 
            // btnSaveSettings
            // 
            btnSaveSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveSettings.Location = new Point(790, 1046);
            btnSaveSettings.Name = "btnSaveSettings";
            btnSaveSettings.Size = new Size(165, 49);
            btnSaveSettings.TabIndex = 6;
            btnSaveSettings.Text = "Save Settings";
            btnSaveSettings.UseVisualStyleBackColor = true;
            btnSaveSettings.Click += btnSaveSettings_Click;
            // 
            // btnStartSending
            // 
            btnStartSending.BackColor = Color.Lime;
            btnStartSending.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStartSending.Location = new Point(50, 1046);
            btnStartSending.Name = "btnStartSending";
            btnStartSending.Size = new Size(196, 49);
            btnStartSending.TabIndex = 7;
            btnStartSending.Text = "Start Sending AIS";
            btnStartSending.UseVisualStyleBackColor = false;
            btnStartSending.Click += btnStartSending_Click;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.Location = new Point(564, 1046);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(165, 49);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnStopSending
            // 
            btnStopSending.BackColor = Color.Red;
            btnStopSending.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStopSending.ForeColor = Color.White;
            btnStopSending.Location = new Point(20, 1073);
            btnStopSending.Name = "btnStopSending";
            btnStopSending.Size = new Size(196, 49);
            btnStopSending.TabIndex = 9;
            btnStopSending.Text = "Stop Sending AIS";
            btnStopSending.UseVisualStyleBackColor = false;
            btnStopSending.Click += btnStopSending_Click;
            // 
            // lblGpsStatus
            // 
            lblGpsStatus.AutoSize = true;
            lblGpsStatus.Location = new Point(340, 320);
            lblGpsStatus.Name = "lblGpsStatus";
            lblGpsStatus.Size = new Size(119, 25);
            lblGpsStatus.TabIndex = 10;
            lblGpsStatus.Text = "Disconnected";
            // 
            // gpsSignalMeter
            // 
            gpsSignalMeter.Location = new Point(885, 320);
            gpsSignalMeter.Name = "gpsSignalMeter";
            gpsSignalMeter.Size = new Size(51, 36);
            gpsSignalMeter.TabIndex = 13;
            gpsSignalMeter.Text = "gpsSignalMeter";
            // 
            // btnStartGPS
            // 
            btnStartGPS.BackColor = Color.Lime;
            btnStartGPS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStartGPS.Location = new Point(307, 1046);
            btnStartGPS.Name = "btnStartGPS";
            btnStartGPS.Size = new Size(196, 49);
            btnStartGPS.TabIndex = 14;
            btnStartGPS.Text = "Connect GPS";
            btnStartGPS.UseVisualStyleBackColor = false;
            btnStartGPS.Click += btnStartGPS_Click;
            // 
            // lblSats
            // 
            lblSats.AutoSize = true;
            lblSats.Location = new Point(808, 283);
            lblSats.Name = "lblSats";
            lblSats.Size = new Size(172, 25);
            lblSats.TabIndex = 15;
            lblSats.Text = "Sats: 0 (HDOP: 99.9)";
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(340, 283);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(165, 25);
            lblHeading.TabIndex = 16;
            lblHeading.Text = "0.0° [Disconnected]";
            // 
            // lblLat
            // 
            lblLat.AutoSize = true;
            lblLat.ContextMenuStrip = contextMenuStrip1;
            lblLat.Location = new Point(66, 283);
            lblLat.Name = "lblLat";
            lblLat.Size = new Size(33, 25);
            lblLat.TabIndex = 17;
            lblLat.Text = "---";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { copyLatitudeToolStripMenuItem, copyLongitudeToolStripMenuItem, copyPositionToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(212, 100);
            // 
            // copyLatitudeToolStripMenuItem
            // 
            copyLatitudeToolStripMenuItem.Name = "copyLatitudeToolStripMenuItem";
            copyLatitudeToolStripMenuItem.Size = new Size(211, 32);
            copyLatitudeToolStripMenuItem.Text = "Copy Latitude";
            // 
            // copyLongitudeToolStripMenuItem
            // 
            copyLongitudeToolStripMenuItem.Name = "copyLongitudeToolStripMenuItem";
            copyLongitudeToolStripMenuItem.Size = new Size(211, 32);
            copyLongitudeToolStripMenuItem.Text = "Copy Longitude";
            // 
            // copyPositionToolStripMenuItem
            // 
            copyPositionToolStripMenuItem.Name = "copyPositionToolStripMenuItem";
            copyPositionToolStripMenuItem.Size = new Size(211, 32);
            copyPositionToolStripMenuItem.Text = "Copy Position";
            // 
            // lblLon
            // 
            lblLon.AutoSize = true;
            lblLon.ContextMenuStrip = contextMenuStrip1;
            lblLon.Location = new Point(66, 320);
            lblLon.Name = "lblLon";
            lblLon.Size = new Size(33, 25);
            lblLon.TabIndex = 18;
            lblLon.Text = "---";
            // 
            // btnStopGPS
            // 
            btnStopGPS.BackColor = Color.Red;
            btnStopGPS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStopGPS.ForeColor = Color.White;
            btnStopGPS.Location = new Point(307, 1073);
            btnStopGPS.Name = "btnStopGPS";
            btnStopGPS.Size = new Size(196, 49);
            btnStopGPS.TabIndex = 19;
            btnStopGPS.Text = "Disconnect GPS";
            btnStopGPS.UseVisualStyleBackColor = false;
            btnStopGPS.Click += btnStopGPS_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label12.Location = new Point(220, 320);
            label12.Name = "label12";
            label12.Size = new Size(109, 25);
            label12.TabIndex = 20;
            label12.Text = "GPS Status:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label13.Location = new Point(220, 283);
            label13.Name = "label13";
            label13.Size = new Size(89, 25);
            label13.TabIndex = 21;
            label13.Text = "Heading:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label14.Location = new Point(20, 283);
            label14.Name = "label14";
            label14.Size = new Size(43, 25);
            label14.TabIndex = 22;
            label14.Text = "Lat:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label15.Location = new Point(20, 320);
            label15.Name = "label15";
            label15.Size = new Size(48, 25);
            label15.TabIndex = 23;
            label15.Text = "Lon:";
            // 
            // Rov2Ais
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 1207);
            Controls.Add(label15);
            Controls.Add(btnStopGPS);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(lblLon);
            Controls.Add(lblLat);
            Controls.Add(lblHeading);
            Controls.Add(lblSats);
            Controls.Add(btnStartGPS);
            Controls.Add(gpsSignalMeter);
            Controls.Add(lblGpsStatus);
            Controls.Add(btnStopSending);
            Controls.Add(btnClose);
            Controls.Add(btnStartSending);
            Controls.Add(btnSaveSettings);
            Controls.Add(scrollingTextLabel);
            Controls.Add(label11);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(textBox1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Rov2Ais";
            Text = "ScubaBase - ROV2AIS";
            Load += Rov2Ais_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar2).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private TextBox textBox1;
        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        //private MaskedTextBox mtxt_IPAdress;
        private Label label2;
        private TextBox txt_PortAddressGPSOut;
        private TextBox txt_IPAddressIn;
        private Label label3;
        private TextBox txt_PortAddressAISOut;
        private TextBox txt_IPAddressOut;
        private TextBox txt_PortAddressIn;
        private Label label4;
        private Label label5;
        private ComboBox cbxCeruleanInterface;
        private Label label6;
        private Label label8;
        private Label label7;
        private TextBox txtMMSINumber;
        private Label lblMessagesSent;
        private CheckBox chkShowTooltips;
        private RadioButton rbnMinutes;
        private RadioButton rbnSeconds;
        private Label label10;
        private Label label9;
        private TrackBar trackBar1;
        private Label lblSpeedThresholdAIS;
        private Label lblDelayUnitsAIS;
        private ToolTip toolTip1;
        private Label lblTrackBarMax;
        private Label lblTrackBarAisMin;
        private ToolTip toolTip2;
        private Label label11;
        private ScrollingTextLabel scrollingTextLabel;
        private Button btnSaveSettings;
        private Button btnStartSending;
        private Button btnClose;
        private Button btnStopSending;
        private Label lblStatusDot;
        private ToolStripMenuItem GpsToolStripMenuItem;
        private Label lblGpsStatus;
        private GpsSignalMeter gpsSignalMeter;
        private Button btnStartGPS;
        private Label lblSats;
        private Label lblHeading;
        private Label lblLat;
        private Label lblLon;
        private Button btnStopGPS;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label17;
        public CheckBox chkSendGpsToCpn;
        private TrackBar trackBar2;
        private Label lblSpeedThresholdGPS;
        private Label lblTrackBarGpsMin;
        private Label lblTrackBarAisMax;
        private Label lblTrackBarGpsMax;
        private Label lblDelayUnitsGPS;
        private Label label18;
        private Label label19;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem copyLatitudeToolStripMenuItem;
        private ToolStripMenuItem copyLongitudeToolStripMenuItem;
        private ToolStripMenuItem copyPositionToolStripMenuItem;
        private ToolStripMenuItem messageMonitorToolStripMenuItem;
    }
}
