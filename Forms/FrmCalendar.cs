using StudentTimeManagement.Forms.UI;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Calendar screen of the Student Time Management System.
    /// Presentation only: renders the December 2026 mock grid and keeps the layout responsive.
    /// No business logic, no data loading, no navigation, no event wiring for buttons.
    /// </summary>
    public partial class FrmCalendar : Form
    {
        private const int CardCornerRadius = 10;
        private const int SubCardCornerRadius = 8;

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color SelectedBorderColor = Color.FromArgb(37, 99, 235);

        private bool _isLayingOut;

        public FrmCalendar()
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
            LayoutSelectedTasks();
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
                LayoutSelectedTasks();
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
            ApplyRoundedRegion(pnlCalendar, CardCornerRadius);
            ApplyRoundedRegion(pnlSelectedDate, CardCornerRadius);
            ApplyRoundedRegion(pnlTaskItem1, SubCardCornerRadius);
            ApplyRoundedRegion(pnlTaskItem2, SubCardCornerRadius);
            ApplyRoundedRegion(pnlSummaryTasks, SubCardCornerRadius);
            ApplyRoundedRegion(pnlSummaryCompleted, SubCardCornerRadius);
            ApplyRoundedRegion(pnlSummaryUpcoming, SubCardCornerRadius);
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

        private void SubCardPanel_SizeChanged(object sender, EventArgs e)
        {
            ApplyRoundedRegion(sender as Control, SubCardCornerRadius);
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

        private void SubCardPanel_Paint(object sender, PaintEventArgs e)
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

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, SubCardCornerRadius - 1))
            using (Pen pen = new Pen(BorderColor))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void CellPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null)
            {
                return;
            }

            bool isSelected = (panel == pnlCell15);

            Color borderColor = isSelected ? SelectedBorderColor : BorderColor;
            int borderWidth = isSelected ? 2 : 1;

            int half = borderWidth / 2;

            using (Pen pen = new Pen(borderColor, borderWidth))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    half,
                    half,
                    panel.Width - borderWidth,
                    panel.Height - borderWidth);
            }
        }

        // ---------------------------------------------------------------------
        //  Responsive list layout
        // ---------------------------------------------------------------------

        private void SelectedTasks_Resize(object sender, EventArgs e)
        {
            if (_isLayingOut)
            {
                return;
            }

            _isLayingOut = true;

            try
            {
                LayoutSelectedTasks();
            }
            finally
            {
                _isLayingOut = false;
            }
        }

        private void LayoutSelectedTasks()
        {
            if (flpSelectedDateTasks == null || flpSelectedDateTasks.IsDisposed)
            {
                return;
            }

            int available = flpSelectedDateTasks.ClientSize.Width - flpSelectedDateTasks.Padding.Horizontal;

            int contentHeight = flpSelectedDateTasks.Padding.Vertical;

            for (int i = 0; i < flpSelectedDateTasks.Controls.Count; i++)
            {
                Control child = flpSelectedDateTasks.Controls[i];
                contentHeight += child.Height + child.Margin.Vertical;
            }

            if (contentHeight > flpSelectedDateTasks.ClientSize.Height)
            {
                available -= SystemInformation.VerticalScrollBarWidth;
            }

            available -= 1;

            if (available < 180)
            {
                available = 180;
            }

            for (int i = 0; i < flpSelectedDateTasks.Controls.Count; i++)
            {
                Control child = flpSelectedDateTasks.Controls[i];

                if (child.Width != available)
                {
                    child.Width = available;
                }
            }
        }
    }
}