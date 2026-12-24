using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ROV2AIS
{
    public partial class About : Form
    {
        public void SetTooltipsEnabled(bool enabled)
        {
            toolTip1.Active = enabled;
        }
        public About()
        {
            InitializeComponent();
        }

        private void btnCloseAbout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GetToolTips()
        {
            StringBuilder sb = new StringBuilder();
            sb.Clear();
            sb.AppendLine(Rov2Ais.ReadAppSetting("btnCloseAbout1"));
            toolTip1.SetToolTip(btnCloseAbout, sb.ToString());

        }

        private void About_Load(object sender, EventArgs e)
        {
            GetToolTips();
        }
    }
}
