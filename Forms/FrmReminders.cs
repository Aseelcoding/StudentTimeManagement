using StudentTimeManagement.Forms.UI;

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Reminders screen of the Student Time Management System.
    /// Presentation only: renders the mock reminder table and keeps the layout responsive.
    /// No scheduling logic, no notifications, no navigation, no event wiring for buttons.
    /// Reminder status is kept separate from task status; task priority is never shown here.
    /// </summary>
    public partial class FrmReminders : Form
    {
        private const int CardCornerRadius = 10;

        private const int EmSetCueBanner = 0x1501;
        private const string SearchPlaceholder = "Search reminders...";

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color FocusBorderColor = Color.FromArgb(37, 99, 235);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public FrmReminders()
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
            ApplySearchPlaceholder();
            CenterSearchText();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // The layout is fully docked / percent-based; nothing to re-layout here.
        }

        // ---------------------------------------------------------------------
        //  Search placeholder (Win32 cue banner - TextBox.PlaceholderText is .NET 6+)
        // ---------------------------------------------------------------------

        private void ApplySearchPlaceholder()
        {
            if (txtSearch.IsHandleCreated)
            {
                SendMessage(txtSearch.Handle, EmSetCueBanner, new IntPtr(1), SearchPlaceholder);
            }
        }

        private void CenterSearchText()
        {
            if (txtSearch.Parent == null)
            {
                return;
            }

            int y = (txtSearch.Parent.ClientSize.Height - txtSearch.PreferredHeight) / 2;

            if (y < 0)
            {
                y = 0;
            }

            txtSearch.Location = new Point(txtSearch.Left, y);
        }

        // ---------------------------------------------------------------------
        //  Rounded corners
        // ---------------------------------------------------------------------

        private void ApplyAllRegions()
        {
            ApplyRoundedRegion(pnlTotalRemindersCard, CardCornerRadius);
            ApplyRoundedRegion(pnlActiveRemindersCard, CardCornerRadius);
            ApplyRoundedRegion(pnlUpcomingRemindersCard, CardCornerRadius);
            ApplyRoundedRegion(pnlInactiveRemindersCard, CardCornerRadius);
            ApplyRoundedRegion(pnlFilters, CardCornerRadius);
            ApplyRoundedRegion(pnlRemindersTable, CardCornerRadius);
            ApplyRoundedRegion(pnlReminderInformation, CardCornerRadius);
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

        private void InputPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null)
            {
                return;
            }

            Color borderColor = panel.ContainsFocus ? FocusBorderColor : BorderColor;

            using (Pen pen = new Pen(borderColor))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }
    }
}