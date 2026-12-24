namespace ROV2AIS
{
    partial class About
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(About));
            pictureBox1 = new PictureBox();
            btnCloseAbout = new Button();
            txtAboutWarning = new TextBox();
            label1 = new Label();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.ScubaBaseLogo_01;
            pictureBox1.Location = new Point(56, 31);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(675, 234);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnCloseAbout
            // 
            btnCloseAbout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCloseAbout.Location = new Point(314, 301);
            btnCloseAbout.Name = "btnCloseAbout";
            btnCloseAbout.Size = new Size(135, 46);
            btnCloseAbout.TabIndex = 1;
            btnCloseAbout.Text = "Close";
            btnCloseAbout.UseVisualStyleBackColor = true;
            btnCloseAbout.Click += btnCloseAbout_Click;
            // 
            // txtAboutWarning
            // 
            txtAboutWarning.Font = new Font("Segoe UI", 10F);
            txtAboutWarning.Location = new Point(12, 414);
            txtAboutWarning.Multiline = true;
            txtAboutWarning.Name = "txtAboutWarning";
            txtAboutWarning.ScrollBars = ScrollBars.Vertical;
            txtAboutWarning.Size = new Size(765, 605);
            txtAboutWarning.TabIndex = 2;
            txtAboutWarning.Text = resources.GetString("txtAboutWarning.Text");
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(18, 371);
            label1.Name = "label1";
            label1.Size = new Size(222, 32);
            label1.TabIndex = 3;
            label1.Text = "!! W A R N I N G !!";
            // 
            // About
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(789, 1046);
            Controls.Add(label1);
            Controls.Add(txtAboutWarning);
            Controls.Add(btnCloseAbout);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "About";
            Text = "About";
            Load += About_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnCloseAbout;
        private TextBox txtAboutWarning;
        private Label label1;
        private ToolTip toolTip1;
    }
}