namespace ROV2AIS
{
    partial class AisWarning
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AisWarning));
            textBox1 = new TextBox();
            btnAccept = new Button();
            btnNotAgree = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(255, 128, 128);
            textBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            textBox1.Location = new Point(26, 14);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(686, 240);
            textBox1.TabIndex = 0;
            textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // btnAccept
            // 
            btnAccept.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAccept.Location = new Point(115, 290);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(208, 47);
            btnAccept.TabIndex = 1;
            btnAccept.Text = "I Agree to Comply";
            btnAccept.UseVisualStyleBackColor = true;
            btnAccept.Click += btnAccept_Click;
            // 
            // btnNotAgree
            // 
            btnNotAgree.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNotAgree.Location = new Point(390, 289);
            btnNotAgree.Name = "btnNotAgree";
            btnNotAgree.Size = new Size(197, 48);
            btnNotAgree.TabIndex = 2;
            btnNotAgree.Text = "I Do Not Agree";
            btnNotAgree.UseVisualStyleBackColor = true;
            btnNotAgree.Click += btnNotAgree_Click;
            // 
            // AisWarning
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 382);
            Controls.Add(btnNotAgree);
            Controls.Add(btnAccept);
            Controls.Add(textBox1);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AisWarning";
            Text = "IMPORTANT WARNING";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btnAccept;
        private Button btnNotAgree;
    }
}