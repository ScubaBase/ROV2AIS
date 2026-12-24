using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ROV2AIS
{
    public partial class AisWarning : Form
    {
        public AisWarning()
        {
            InitializeComponent();
            //_ = this.TopMost;
            btnAccept.Select();
        }

        private void btnNotAgree_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        //private btnAccept_Click(object sender, EventArgs e)
        //{
        //    Form3.Closing;
        //}
    }
}
