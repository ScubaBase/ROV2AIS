namespace ROV2AIS
{
    partial class TopsideGps
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TopsideGps));
            groupBox1 = new GroupBox();
            chkAutoDetection = new CheckBox();
            lblGpsStatus = new Label();
            btnScanGps = new Button();
            btnSaveConfiguration = new Button();
            cbxParityBits = new ComboBox();
            cbxStopBits = new ComboBox();
            cbxDataBits = new ComboBox();
            cbxBaudRate = new ComboBox();
            cbxComPort = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnClose = new Button();
            btnConnectGPS = new Button();
            btnDisconnectGPS = new Button();
            groupBox2 = new GroupBox();
            rbnDD = new RadioButton();
            rbnDDM = new RadioButton();
            rbnDMS = new RadioButton();
            rbnNMEA = new RadioButton();
            toolTip1 = new ToolTip(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkAutoDetection);
            groupBox1.Controls.Add(lblGpsStatus);
            groupBox1.Controls.Add(btnScanGps);
            groupBox1.Controls.Add(btnSaveConfiguration);
            groupBox1.Controls.Add(cbxParityBits);
            groupBox1.Controls.Add(cbxStopBits);
            groupBox1.Controls.Add(cbxDataBits);
            groupBox1.Controls.Add(cbxBaudRate);
            groupBox1.Controls.Add(cbxComPort);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(28, 24);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(469, 529);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "COM Port Settings";
            // 
            // chkAutoDetection
            // 
            chkAutoDetection.AutoSize = true;
            chkAutoDetection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkAutoDetection.Location = new Point(223, 332);
            chkAutoDetection.Name = "chkAutoDetection";
            chkAutoDetection.Size = new Size(207, 29);
            chkAutoDetection.TabIndex = 14;
            chkAutoDetection.Text = "Auto Detection GPS";
            chkAutoDetection.UseVisualStyleBackColor = true;
            // 
            // lblGpsStatus
            // 
            lblGpsStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblGpsStatus.Location = new Point(0, 477);
            lblGpsStatus.Name = "lblGpsStatus";
            lblGpsStatus.Size = new Size(463, 35);
            lblGpsStatus.TabIndex = 13;
            lblGpsStatus.Text = "No active NMEA stream detected; select port manually";
            lblGpsStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnScanGps
            // 
            btnScanGps.BackColor = Color.Lime;
            btnScanGps.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnScanGps.Location = new Point(29, 402);
            btnScanGps.Name = "btnScanGps";
            btnScanGps.Size = new Size(165, 49);
            btnScanGps.TabIndex = 12;
            btnScanGps.Text = "Scan GPS";
            btnScanGps.UseVisualStyleBackColor = false;
            btnScanGps.Click += btnScanGps_Click;
            // 
            // btnSaveConfiguration
            // 
            btnSaveConfiguration.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveConfiguration.Location = new Point(265, 402);
            btnSaveConfiguration.Name = "btnSaveConfiguration";
            btnSaveConfiguration.Size = new Size(165, 49);
            btnSaveConfiguration.TabIndex = 11;
            btnSaveConfiguration.Text = "Save Config";
            btnSaveConfiguration.UseVisualStyleBackColor = true;
            btnSaveConfiguration.Click += btnSaveConfiguration_Click;
            // 
            // cbxParityBits
            // 
            cbxParityBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxParityBits.FormattingEnabled = true;
            cbxParityBits.Items.AddRange(new object[] { "None", "Odd", "Even" });
            cbxParityBits.Location = new Point(223, 275);
            cbxParityBits.Name = "cbxParityBits";
            cbxParityBits.Size = new Size(207, 33);
            cbxParityBits.TabIndex = 10;
            // 
            // cbxStopBits
            // 
            cbxStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxStopBits.FormattingEnabled = true;
            cbxStopBits.Items.AddRange(new object[] { "One", "Two" });
            cbxStopBits.Location = new Point(223, 219);
            cbxStopBits.Name = "cbxStopBits";
            cbxStopBits.Size = new Size(207, 33);
            cbxStopBits.TabIndex = 9;
            // 
            // cbxDataBits
            // 
            cbxDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxDataBits.FormattingEnabled = true;
            cbxDataBits.Items.AddRange(new object[] { "6", "7", "8" });
            cbxDataBits.Location = new Point(223, 163);
            cbxDataBits.Name = "cbxDataBits";
            cbxDataBits.Size = new Size(207, 33);
            cbxDataBits.TabIndex = 8;
            // 
            // cbxBaudRate
            // 
            cbxBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxBaudRate.FormattingEnabled = true;
            cbxBaudRate.Location = new Point(223, 107);
            cbxBaudRate.Name = "cbxBaudRate";
            cbxBaudRate.Size = new Size(207, 33);
            cbxBaudRate.TabIndex = 7;
            // 
            // cbxComPort
            // 
            cbxComPort.DropDownStyle = ComboBoxStyle.DropDownList;
            cbxComPort.FormattingEnabled = true;
            cbxComPort.Location = new Point(223, 51);
            cbxComPort.Name = "cbxComPort";
            cbxComPort.Size = new Size(207, 33);
            cbxComPort.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(29, 278);
            label5.Name = "label5";
            label5.Size = new Size(99, 25);
            label5.TabIndex = 4;
            label5.Text = "Parity Bits";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(29, 222);
            label4.Name = "label4";
            label4.Size = new Size(88, 25);
            label4.TabIndex = 3;
            label4.Text = "Stop Bits";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(29, 166);
            label3.Name = "label3";
            label3.Size = new Size(89, 25);
            label3.TabIndex = 2;
            label3.Text = "Data Bits";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(28, 110);
            label2.Name = "label2";
            label2.Size = new Size(100, 25);
            label2.TabIndex = 1;
            label2.Text = "Baud Rate";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(29, 54);
            label1.Name = "label1";
            label1.Size = new Size(95, 25);
            label1.TabIndex = 0;
            label1.Text = "COM Port";
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.Location = new Point(293, 575);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(165, 49);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnConnectGPS
            // 
            btnConnectGPS.BackColor = Color.Lime;
            btnConnectGPS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConnectGPS.Location = new Point(57, 575);
            btnConnectGPS.Name = "btnConnectGPS";
            btnConnectGPS.Size = new Size(165, 49);
            btnConnectGPS.TabIndex = 2;
            btnConnectGPS.Text = "Connect GPS";
            btnConnectGPS.UseVisualStyleBackColor = false;
            btnConnectGPS.Click += btnConnectGPS_Click;
            // 
            // btnDisconnectGPS
            // 
            btnDisconnectGPS.BackColor = Color.Red;
            btnDisconnectGPS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDisconnectGPS.ForeColor = Color.White;
            btnDisconnectGPS.Location = new Point(28, 539);
            btnDisconnectGPS.Name = "btnDisconnectGPS";
            btnDisconnectGPS.Size = new Size(165, 49);
            btnDisconnectGPS.TabIndex = 3;
            btnDisconnectGPS.Text = "Disconnect GPS";
            btnDisconnectGPS.UseVisualStyleBackColor = false;
            btnDisconnectGPS.Click += btnDisconnectGPS_Click_1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbnDD);
            groupBox2.Controls.Add(rbnDDM);
            groupBox2.Controls.Add(rbnDMS);
            groupBox2.Controls.Add(rbnNMEA);
            groupBox2.Location = new Point(28, 653);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(469, 102);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Latitude/Longitude Format";
            // 
            // rbnDD
            // 
            rbnDD.AutoSize = true;
            rbnDD.Location = new Point(28, 41);
            rbnDD.Name = "rbnDD";
            rbnDD.Size = new Size(63, 29);
            rbnDD.TabIndex = 3;
            rbnDD.TabStop = true;
            rbnDD.Text = "DD";
            rbnDD.UseVisualStyleBackColor = true;
            // 
            // rbnDDM
            // 
            rbnDDM.AutoSize = true;
            rbnDDM.Location = new Point(362, 41);
            rbnDDM.Name = "rbnDDM";
            rbnDDM.Size = new Size(79, 29);
            rbnDDM.TabIndex = 2;
            rbnDDM.TabStop = true;
            rbnDDM.Text = "DDM";
            rbnDDM.UseVisualStyleBackColor = true;
            // 
            // rbnDMS
            // 
            rbnDMS.AutoSize = true;
            rbnDMS.Location = new Point(250, 41);
            rbnDMS.Name = "rbnDMS";
            rbnDMS.Size = new Size(76, 29);
            rbnDMS.TabIndex = 1;
            rbnDMS.TabStop = true;
            rbnDMS.Text = "DMS";
            rbnDMS.UseVisualStyleBackColor = true;
            // 
            // rbnNMEA
            // 
            rbnNMEA.AutoSize = true;
            rbnNMEA.Location = new Point(127, 41);
            rbnNMEA.Name = "rbnNMEA";
            rbnNMEA.Size = new Size(87, 29);
            rbnNMEA.TabIndex = 0;
            rbnNMEA.TabStop = true;
            rbnNMEA.Text = "NMEA";
            rbnNMEA.UseVisualStyleBackColor = true;
            // 
            // TopsideGps
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 794);
            Controls.Add(groupBox2);
            Controls.Add(btnDisconnectGPS);
            Controls.Add(btnConnectGPS);
            Controls.Add(btnClose);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "TopsideGps";
            Text = "Topside GPS";
            Load += TopsideGps_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        //private ComboBox cbxComPort;
        //private ComboBox comboBox4;
        //private ComboBox comboBox3;
        //private ComboBox cbxDataBits;
        //private ComboBox cbxBaudRate;
        private Button btnClose;
        private ComboBox cbxParityBits;
        private ComboBox cbxStopBits;
        private ComboBox cbxDataBits;
        private ComboBox cbxBaudRate;
        private ComboBox cbxComPort;
        private Button btnSaveConfiguration;
        private Button btnScanGps;
        private Label lblGpsStatus;
        private Button btnConnectGPS;
        private CheckBox chkAutoDetection;
        private Button btnDisconnectGPS;
        private GroupBox groupBox2;
        private RadioButton rbnNMEA;
        private RadioButton rbnDD;
        private RadioButton rbnDDM;
        private RadioButton rbnDMS;
        private ToolTip toolTip1;
    }
}