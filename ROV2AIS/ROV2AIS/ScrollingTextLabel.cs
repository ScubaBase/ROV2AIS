using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ROV2AIS
{
    public partial class ScrollingTextLabel : Label
    {
        private const string primeSponsor = "Abyssal Vector Robotics";
        private const string secundusSponsor = "BlueTrench Subsea Systems";
        private const string tertiusSponsor = "Bathyscope Engineering Group";

        private int seqSponsor = 1;
        public ScrollingTextLabel()
        {
            InitializeComponent();
            UseCompatibleTextRendering = true;
            timer1.Start();
        }

        int position, speed;

        [DefaultValue(0)]
        public int Set_Speed { get { return speed; } set { speed = value;Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.TranslateTransform((float)position, 0);
            base.OnPaint(e);
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            int textWidth = TextRenderer.MeasureText(Text, Font).Width;

            if (position < -textWidth)
            {
                switch (seqSponsor)
                {
                    case 1:
                        Text = primeSponsor;
                        seqSponsor = 2;
                        break;
                    case 2:
                        Text = secundusSponsor;
                        seqSponsor = 3;
                        break;
                    case 3:
                        Text = tertiusSponsor;
                        seqSponsor = 1;
                        break;
                }
                position = Width;
            }
            position -= speed;
            Invalidate();
        }
    }
}
