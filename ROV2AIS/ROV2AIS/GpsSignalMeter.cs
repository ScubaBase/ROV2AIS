using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ROV2AIS
{
    public class GpsSignalMeter : Control // : IDisposable
    {
        private int _signalBars = 0; // 0 to 3
        private bool _hasFix = false;
        private readonly ToolTip _toolTip;
        private string _lastTooltipText = string.Empty;

        [Category("GPS Signal")]
        [Description("Number of active signal bars (0 to 3).")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SignalBars
        {
            get => _signalBars;
            set
            {
                int clamped = Math.Max(0, Math.Min(3, value));
                if (_signalBars != clamped)
                {
                    _signalBars = clamped;
                    Invalidate();
                }
            }
        }

        [Category("GPS Signal")]
        [Description("Indicates whether the GPS has a valid satellite fix.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HasFix
        {
            get => _hasFix;
            set
            {
                if (_hasFix != value)
                {
                    _hasFix = value;
                    Invalidate();
                }
            }
        }

        public GpsSignalMeter()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            Size = new Size(34, 24);

            _toolTip = new ToolTip
            {
                InitialDelay = 200,
                ReshowDelay = 100,
                AutoPopDelay = 5000,
                ShowAlways = true
            };

            SetTooltipText("GPS: Disconnected / No Fix");
        }

        /// <summary>
        /// Updates the signal bars and refreshes the hover tooltip with live satellite metrics.
        /// </summary>
        public void UpdateSignal(bool hasFix, int satellitesInUse, double hdop = 99.9)
        {
            HasFix = hasFix;

            string qualityLabel;
            if (!hasFix || satellitesInUse < 4)
            {
                SignalBars = 0;
                qualityLabel = "No Fix";
            }
            else if (satellitesInUse >= 9 && hdop <= 1.5)
            {
                SignalBars = 3;
                qualityLabel = "Strong";
            }
            else if (satellitesInUse >= 6 && hdop <= 2.5)
            {
                SignalBars = 2;
                qualityLabel = "Good";
            }
            else
            {
                SignalBars = 1;
                qualityLabel = "Weak";
            }

            string tip = hasFix
                ? $"GPS Signal: {qualityLabel} ({SignalBars}/3)\nSatellites: {satellitesInUse}\nHDOP: {hdop:F1}"
                : $"GPS Signal: No Fix\nSatellites visible: {satellitesInUse}";

            SetTooltipText(tip);
        }

        private void SetTooltipText(string text)
        {
            if (_lastTooltipText != text)
            {
                _lastTooltipText = text;
                _toolTip.SetToolTip(this, text);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int barCount = 3;
            int spacing = 3;
            int padding = 2;

            int availableWidth = Width - (padding * 2) - (spacing * (barCount - 1));
            int barWidth = Math.Max(3, availableWidth / barCount);
            int maxHeight = Height - (padding * 2);

            Color activeColor = _signalBars == 1
                ? Color.FromArgb(245, 158, 11)  // Amber/Orange for weak 1-bar fix
                : Color.FromArgb(34, 197, 94);  // Crisp Green for 2-3 bars

            Color inactiveColor = Color.FromArgb(203, 213, 225); // Light slate grey

            for (int i = 0; i < barCount; i++)
            {
                float heightRatio = (i + 1) / (float)barCount;
                int barHeight = Math.Max(4, (int)(maxHeight * heightRatio));

                int x = padding + i * (barWidth + spacing);
                int y = Height - padding - barHeight;

                bool isBarLit = _hasFix && (i < _signalBars);
                using var brush = new SolidBrush(isBarLit ? activeColor : inactiveColor);

                g.FillRectangle(brush, x, y, barWidth, barHeight);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _toolTip.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

