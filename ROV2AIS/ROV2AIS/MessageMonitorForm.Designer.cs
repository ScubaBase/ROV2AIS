namespace ROV2AIS
{
    partial class MessageMonitorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MessageMonitorForm));
            lvMessages = new ListView();
            colTime = new ColumnHeader();
            colDirection = new ColumnHeader();
            colSource = new ColumnHeader();
            colEndpoint = new ColumnHeader();
            colLength = new ColumnHeader();
            colMessage = new ColumnHeader();
            chkGPS = new CheckBox();
            chkAIS = new CheckBox();
            chkROVL = new CheckBox();
            chkSYSTEM = new CheckBox();
            chkAutoScroll = new CheckBox();
            txtFilter = new TextBox();
            btnClearFilter = new Button();
            btnPause = new Button();
            btnClearLog = new Button();
            btnSaveLog = new Button();
            chkRX = new CheckBox();
            chkTX = new CheckBox();
            btnApplyFilter = new Button();
            toolTip1 = new ToolTip(components);
            btnUncheckAll = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lvMessages
            // 
            lvMessages.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvMessages.Columns.AddRange(new ColumnHeader[] { colTime, colDirection, colSource, colEndpoint, colLength, colMessage });
            lvMessages.FullRowSelect = true;
            lvMessages.GridLines = true;
            lvMessages.Location = new Point(61, 51);
            lvMessages.MultiSelect = false;
            lvMessages.Name = "lvMessages";
            lvMessages.Size = new Size(1456, 500);
            lvMessages.TabIndex = 0;
            lvMessages.UseCompatibleStateImageBehavior = false;
            lvMessages.View = View.Details;
            // 
            // colTime
            // 
            colTime.Text = "Time";
            colTime.Width = 80;
            // 
            // colDirection
            // 
            colDirection.Text = "Direction";
            colDirection.Width = 90;
            // 
            // colSource
            // 
            colSource.Text = "Source";
            colSource.Width = 140;
            // 
            // colEndpoint
            // 
            colEndpoint.Text = "Endpoint";
            colEndpoint.Width = 160;
            // 
            // colLength
            // 
            colLength.Text = "Bytes Message";
            colLength.Width = 140;
            // 
            // colMessage
            // 
            colMessage.Text = "Message";
            colMessage.Width = 700;
            // 
            // chkGPS
            // 
            chkGPS.AutoSize = true;
            chkGPS.Checked = true;
            chkGPS.CheckState = CheckState.Checked;
            chkGPS.Location = new Point(61, 568);
            chkGPS.Name = "chkGPS";
            chkGPS.Size = new Size(70, 29);
            chkGPS.TabIndex = 1;
            chkGPS.Text = "GPS";
            chkGPS.UseVisualStyleBackColor = true;
            // 
            // chkAIS
            // 
            chkAIS.AutoSize = true;
            chkAIS.Checked = true;
            chkAIS.CheckState = CheckState.Checked;
            chkAIS.Location = new Point(210, 568);
            chkAIS.Name = "chkAIS";
            chkAIS.Size = new Size(65, 29);
            chkAIS.TabIndex = 2;
            chkAIS.Text = "AIS";
            chkAIS.UseVisualStyleBackColor = true;
            // 
            // chkROVL
            // 
            chkROVL.AutoSize = true;
            chkROVL.Checked = true;
            chkROVL.CheckState = CheckState.Checked;
            chkROVL.Location = new Point(354, 568);
            chkROVL.Name = "chkROVL";
            chkROVL.Size = new Size(82, 29);
            chkROVL.TabIndex = 3;
            chkROVL.Text = "ROVL";
            chkROVL.UseVisualStyleBackColor = true;
            // 
            // chkSYSTEM
            // 
            chkSYSTEM.AutoSize = true;
            chkSYSTEM.Checked = true;
            chkSYSTEM.CheckState = CheckState.Checked;
            chkSYSTEM.Location = new Point(515, 568);
            chkSYSTEM.Name = "chkSYSTEM";
            chkSYSTEM.Size = new Size(102, 29);
            chkSYSTEM.TabIndex = 4;
            chkSYSTEM.Text = "SYSTEM";
            chkSYSTEM.UseVisualStyleBackColor = true;
            // 
            // chkAutoScroll
            // 
            chkAutoScroll.AutoSize = true;
            chkAutoScroll.Checked = true;
            chkAutoScroll.CheckState = CheckState.Checked;
            chkAutoScroll.Location = new Point(696, 568);
            chkAutoScroll.Name = "chkAutoScroll";
            chkAutoScroll.Size = new Size(125, 29);
            chkAutoScroll.TabIndex = 5;
            chkAutoScroll.Text = "Auto Scroll";
            chkAutoScroll.UseVisualStyleBackColor = true;
            // 
            // txtFilter
            // 
            txtFilter.Location = new Point(456, 629);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(1061, 31);
            txtFilter.TabIndex = 6;
            // 
            // btnClearFilter
            // 
            btnClearFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearFilter.Location = new Point(251, 620);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(165, 49);
            btnClearFilter.TabIndex = 9;
            btnClearFilter.Text = "Clear Filter";
            btnClearFilter.UseVisualStyleBackColor = true;
            // 
            // btnPause
            // 
            btnPause.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPause.Location = new Point(150, 692);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(165, 49);
            btnPause.TabIndex = 10;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            // 
            // btnClearLog
            // 
            btnClearLog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearLog.Location = new Point(510, 692);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(165, 49);
            btnClearLog.TabIndex = 11;
            btnClearLog.Text = "Clear Log";
            btnClearLog.UseVisualStyleBackColor = true;
            // 
            // btnSaveLog
            // 
            btnSaveLog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveLog.Location = new Point(870, 692);
            btnSaveLog.Name = "btnSaveLog";
            btnSaveLog.Size = new Size(165, 49);
            btnSaveLog.TabIndex = 12;
            btnSaveLog.Text = "Save Log";
            btnSaveLog.UseVisualStyleBackColor = true;
            // 
            // chkRX
            // 
            chkRX.AutoSize = true;
            chkRX.Checked = true;
            chkRX.CheckState = CheckState.Checked;
            chkRX.Location = new Point(900, 568);
            chkRX.Name = "chkRX";
            chkRX.Size = new Size(60, 29);
            chkRX.TabIndex = 13;
            chkRX.Text = "RX";
            chkRX.UseVisualStyleBackColor = true;
            // 
            // chkTX
            // 
            chkTX.AutoSize = true;
            chkTX.Checked = true;
            chkTX.CheckState = CheckState.Checked;
            chkTX.Location = new Point(1039, 568);
            chkTX.Name = "chkTX";
            chkTX.Size = new Size(58, 29);
            chkTX.TabIndex = 14;
            chkTX.Text = "TX";
            chkTX.UseVisualStyleBackColor = true;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnApplyFilter.Location = new Point(61, 620);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(165, 49);
            btnApplyFilter.TabIndex = 15;
            btnApplyFilter.Text = "Apply";
            btnApplyFilter.UseVisualStyleBackColor = true;
            // 
            // btnUncheckAll
            // 
            btnUncheckAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUncheckAll.Location = new Point(1230, 557);
            btnUncheckAll.Name = "btnUncheckAll";
            btnUncheckAll.Size = new Size(165, 49);
            btnUncheckAll.TabIndex = 16;
            btnUncheckAll.Text = "Uncheck All";
            btnUncheckAll.UseVisualStyleBackColor = true;
            btnUncheckAll.Click += btnUncheckAll_Click;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.Location = new Point(1230, 692);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(165, 49);
            btnClose.TabIndex = 17;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += button1_Click;
            // 
            // MessageMonitorForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1529, 767);
            Controls.Add(btnClose);
            Controls.Add(btnUncheckAll);
            Controls.Add(btnApplyFilter);
            Controls.Add(chkTX);
            Controls.Add(chkRX);
            Controls.Add(btnSaveLog);
            Controls.Add(btnClearLog);
            Controls.Add(btnPause);
            Controls.Add(btnClearFilter);
            Controls.Add(txtFilter);
            Controls.Add(chkAutoScroll);
            Controls.Add(chkSYSTEM);
            Controls.Add(chkROVL);
            Controls.Add(chkAIS);
            Controls.Add(chkGPS);
            Controls.Add(lvMessages);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "MessageMonitorForm";
            Text = "Message Monitor";
            Load += MessageMonitorForm_Load;
            Resize += MessageMonitorForm_Resize;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lvMessages;
        private CheckBox chkGPS;
        private CheckBox chkAIS;
        private CheckBox chkROVL;
        private CheckBox chkSYSTEM;
        private CheckBox chkAutoScroll;
        private TextBox txtFilter;
        private Button btnApplyFilter;
        private Button btnClearFilter;
        private Button btnPause;
        private Button btnClearLog;
        private Button btnSaveLog;
        private ColumnHeader colTime;
        private ColumnHeader colDirection;
        private ColumnHeader colSource;
        private ColumnHeader colMessage;
        private CheckBox chkRX;
        private CheckBox chkTX;
        private ColumnHeader colLength;
        private ToolTip toolTip1;
        private Button btnUncheckAll;
        private Button btnClose;
        private ColumnHeader colEndpoint;
    }
}