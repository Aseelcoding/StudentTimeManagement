using StudentTimeManagement.Forms.UI;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Settings screen of the Student Time Management System.
    /// Presentation only: renders the mock preference cards and keeps the layout responsive.
    /// No persistence, no JSON, no event wiring, no theme switching, no business logic.
    /// </summary>
    public partial class FrmSettings : Form
    {
        private const int CardCornerRadius = 10;

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);

        private bool _isLayingOut;

        public FrmSettings()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------------------
        //  Lifecycle
        // ---------------------------------------------------------------------

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ApplyAllRegions();
            LayoutSections();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (_isLayingOut)
            {
                return;
            }

            _isLayingOut = true;

            try
            {
                ApplyAllRegions();
                LayoutSections();
            }
            finally
            {
                _isLayingOut = false;
            }
        }

        // ---------------------------------------------------------------------
        //  Rounded corners
        // ---------------------------------------------------------------------

        private void ApplyAllRegions()
        {
            ApplyRoundedRegion(pnlGeneralPreferences, CardCornerRadius);
            ApplyRoundedRegion(pnlNotificationPreferences, CardCornerRadius);
            ApplyRoundedRegion(pnlTaskPreferences, CardCornerRadius);
            ApplyRoundedRegion(pnlDataStorage, CardCornerRadius);
            ApplyRoundedRegion(pnlAbout, CardCornerRadius);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            Rectangle bounds = new Rectangle(0, 0, control.Width, control.Height);

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, radius))
            {
                Region previous = control.Region;
                control.Region = new Region(path);

                if (previous != null)
                {
                    previous.Dispose();
                }
            }
        }

        private void CardPanel_SizeChanged(object sender, EventArgs e)
        {
            ApplyRoundedRegion(sender as Control, CardCornerRadius);
        }

        // ---------------------------------------------------------------------
        //  Painting
        // ---------------------------------------------------------------------

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(1, 1, panel.Width - 3, panel.Height - 3);

            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, CardCornerRadius - 1))
            using (Pen pen = new Pen(BorderColor))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        // ---------------------------------------------------------------------
        //  Responsive list layout
        // ---------------------------------------------------------------------

        /// <summary>
        /// Stretches every section to the width of the scrollable area, reserving room for
        /// the vertical scrollbar when the sections do not fit.
        /// </summary>
        private void LayoutSections()
        {
            if (flpSections == null || flpSections.IsDisposed)
            {
                return;
            }

            int available = flpSections.ClientSize.Width - flpSections.Padding.Horizontal;

            int contentHeight = flpSections.Padding.Vertical;

            for (int i = 0; i < flpSections.Controls.Count; i++)
            {
                Control child = flpSections.Controls[i];
                contentHeight += child.Height + child.Margin.Vertical;
            }

            if (contentHeight > flpSections.ClientSize.Height)
            {
                available -= SystemInformation.VerticalScrollBarWidth;
            }

            available -= 1;

            if (available < 320)
            {
                available = 320;
            }

            for (int i = 0; i < flpSections.Controls.Count; i++)
            {
                Control child = flpSections.Controls[i];

                if (child.Width != available)
                {
                    child.Width = available;
                }
            }
        }
    }
}