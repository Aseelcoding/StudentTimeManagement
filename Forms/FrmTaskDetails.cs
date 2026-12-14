using StudentTimeManagement.Forms.UI;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Task details screen of the Student Time Management System.
    /// Presentation only: it renders mock data and keeps the layout responsive.
    /// No business logic, no navigation, no data loading, no event wiring.
    /// </summary>
    public partial class FrmTaskDetails : Form
    {
        private const int SectionCornerRadius = 10;
        private const int CardCornerRadius = 8;

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);

        private bool _isLayingOut;

        public FrmTaskDetails()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------------------
        //  Lifecycle (overrides only - no business event wiring)
        // ---------------------------------------------------------------------

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ApplyAllRegions();
            LayoutSections();
            LayoutLists();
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
                LayoutSections();
                LayoutLists();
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
            Panel[] sections = new Panel[]
            {
                pnlTaskOverview,
                pnlDescription,
                pnlSubtasks,
                pnlScheduling,
                pnlReminders
            };

            for (int i = 0; i < sections.Length; i++)
            {
                ApplyRoundedRegion(sections[i], SectionCornerRadius);
            }

            Panel[] cards = new Panel[]
            {
                pnlSubtask1,
                pnlSubtask2,
                pnlSubtask3,
                pnlReminder1,
                pnlReminder2
            };

            for (int i = 0; i < cards.Length; i++)
            {
                ApplyRoundedRegion(cards[i], CardCornerRadius);
            }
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

        private void SectionPanel_SizeChanged(object sender, EventArgs e)
        {
            ApplyRoundedRegion(sender as Control, SectionCornerRadius);
        }

        private void CardPanel_SizeChanged(object sender, EventArgs e)
        {
            ApplyRoundedRegion(sender as Control, CardCornerRadius);
        }

        // ---------------------------------------------------------------------
        //  Painting (subtle #374151 borders around rounded surfaces)
        // ---------------------------------------------------------------------

        private void SectionPanel_Paint(object sender, PaintEventArgs e)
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

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, SectionCornerRadius - 1))
            using (Pen pen = new Pen(BorderColor))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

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
        //  Responsive layout
        // ---------------------------------------------------------------------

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

        private void LayoutLists()
        {
            LayoutList(flpSubtasks);
            LayoutList(flpReminders);
        }

        private static void LayoutList(FlowLayoutPanel flp)
        {
            if (flp == null || flp.IsDisposed || flp.Controls.Count == 0)
            {
                return;
            }

            int available = flp.ClientSize.Width - flp.Padding.Horizontal;

            int contentHeight = flp.Padding.Vertical;

            for (int i = 0; i < flp.Controls.Count; i++)
            {
                Control child = flp.Controls[i];
                contentHeight += child.Height + child.Margin.Vertical;
            }

            if (contentHeight > flp.ClientSize.Height)
            {
                available -= SystemInformation.VerticalScrollBarWidth;
            }

            available -= 1;

            if (available < 240)
            {
                available = 240;
            }

            for (int i = 0; i < flp.Controls.Count; i++)
            {
                Control child = flp.Controls[i];

                if (child.Width != available)
                {
                    child.Width = available;
                }
            }
        }
    }
}