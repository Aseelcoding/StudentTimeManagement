using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace StudentTimeManagement.Forms.UI
{
    /// <summary>
    /// Minimal owner-drawn progress bar matching the dark theme.
    /// Presents only; it stores a value and paints a rounded track with a proportional fill.
    /// </summary>
    public class RoundedProgressBar : Control
    {
        private int _value;
        private int _maximum = 100;
        private int _cornerRadius = 6;
        private Color _barColor = Color.FromArgb(37, 99, 235);
        private Color _trackColor = Color.FromArgb(55, 65, 81);

        public RoundedProgressBar()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            BackColor = Color.FromArgb(31, 41, 55);
        }

        /// <summary>Gets or sets the current value (clamped to 0..Maximum).</summary>
        public int Value
        {
            get { return _value; }
            set
            {
                int clamped = value;
                if (clamped < 0) clamped = 0;
                if (clamped > _maximum) clamped = _maximum;

                if (_value != clamped)
                {
                    _value = clamped;
                    Invalidate();
                }
            }
        }

        /// <summary>Gets or sets the maximum value. Defaults to 100.</summary>
        public int Maximum
        {
            get { return _maximum; }
            set
            {
                _maximum = (value <= 0) ? 100 : value;
                if (_value > _maximum) _value = _maximum;
                Invalidate();
            }
        }

        /// <summary>Gets or sets the fill colour.</summary>
        public Color BarColor
        {
            get { return _barColor; }
            set { _barColor = value; Invalidate(); }
        }

        /// <summary>Gets or sets the track colour.</summary>
        public Color TrackColor
        {
            get { return _trackColor; }
            set { _trackColor = value; Invalidate(); }
        }

        /// <summary>Gets or sets the corner radius of the track and fill.</summary>
        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color backdrop = (Parent != null) ? Parent.BackColor : BackColor;
            g.Clear(backdrop);

            if (Width <= 1 || Height <= 1)
            {
                return;
            }

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            GraphicsPath trackPath = UiDrawing.RoundedRectangle(bounds, _cornerRadius);

            try
            {
                using (SolidBrush trackBrush = new SolidBrush(_trackColor))
                {
                    g.FillPath(trackBrush, trackPath);
                }

                int fillWidth = (int)Math.Round(bounds.Width * (_value / (double)_maximum));

                if (fillWidth > 0)
                {
                    GraphicsState state = g.Save();

                    try
                    {
                        g.SetClip(trackPath);

                        using (SolidBrush fillBrush = new SolidBrush(_barColor))
                        {
                            g.FillRectangle(fillBrush, bounds.X, bounds.Y, fillWidth, bounds.Height);
                        }
                    }
                    finally
                    {
                        g.Restore(state);
                    }
                }
            }
            finally
            {
                trackPath.Dispose();
            }
        }
    }
}
