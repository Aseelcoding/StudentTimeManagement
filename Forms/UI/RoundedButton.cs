using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace StudentTimeManagement.Forms.UI
{
    public class RoundedButton : Button
    {
        private static readonly Color DisabledTextColor = Color.FromArgb(156, 163, 175);

        private int _cornerRadius = 8;
        private Color _hoverBackColor = Color.FromArgb(29, 78, 216);
        private Color _pressedBackColor = Color.FromArgb(30, 64, 175);
        private Color _disabledBackColor = Color.FromArgb(55, 65, 81);

        private bool _isHovered;
        private bool _isPressed;

        public RoundedButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;

            BackColor = Color.FromArgb(37, 99, 235);
            ForeColor = Color.FromArgb(249, 250, 251);
        }

        /// <summary>Gets or sets the radius used for the rounded corners.</summary>
        public int CornerRadius
        {
            get { return _cornerRadius; }
            set
            {
                if (_cornerRadius != value)
                {
                    _cornerRadius = value;
                    Invalidate();
                }
            }
        }

        /// <summary>Gets or sets the surface colour used while the mouse is over the button.</summary>
        public Color HoverBackColor
        {
            get { return _hoverBackColor; }
            set { _hoverBackColor = value; Invalidate(); }
        }

        /// <summary>Gets or sets the surface colour used while the button is pressed.</summary>
        public Color PressedBackColor
        {
            get { return _pressedBackColor; }
            set { _pressedBackColor = value; Invalidate(); }
        }

        /// <summary>Gets or sets the surface colour used while the button is disabled.</summary>
        public Color DisabledBackColor
        {
            get { return _disabledBackColor; }
            set { _disabledBackColor = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics graphics = pevent.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // The corners outside the rounded path are filled with the parent surface colour so
            // that they blend into the card the button sits on.
            Color backdrop = (Parent != null) ? Parent.BackColor : BackColor;
            graphics.Clear(backdrop);

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, _cornerRadius))
            using (SolidBrush brush = new SolidBrush(ResolveBackColor()))
            {
                graphics.FillPath(brush, path);
            }

            Color textColor = Enabled ? ForeColor : DisabledTextColor;
            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                ClientRectangle,
                textColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        private Color ResolveBackColor()
        {
            if (!Enabled)
            {
                return _disabledBackColor;
            }

            if (_isPressed)
            {
                return _pressedBackColor;
            }

            if (_isHovered)
            {
                return _hoverBackColor;
            }

            return BackColor;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            _isPressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            if (mevent.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }

            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _isPressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }
    }
}
