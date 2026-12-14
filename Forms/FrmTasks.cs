using StudentTimeManagement.Forms.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Tasks screen of the Student Time Management System.
    /// Presentation only: it renders mock data and keeps the layout responsive.
    /// No authentication, navigation, filtering, sorting, or task management logic lives here.
    /// </summary>
    public partial class FrmTasks : Form
    {
        private const int CardCornerRadius = 10;
        private const int SectionCornerRadius = 12;

        private const int EmSetCueBanner = 0x1501;
        private const string SearchPlaceholder = "Search by task title...";

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color FocusBorderColor = Color.FromArgb(37, 99, 235);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public FrmTasks()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------------------
        //  Lifecycle
        // ---------------------------------------------------------------------

        private void FrmTasks_Load(object sender, EventArgs e)
        {
            ApplyAllRegions();
            ApplySearchPlaceholder();
            CenterSearchText();
        }

        private void FrmTasks_Resize(object sender, EventArgs e)
        {
            // Nothing to re-layout: all sections are docked/percent based.
            // Kept as a hook so the form can rebuild regions if the design changes.
        }

        /// <summary>
        /// Sets the placeholder of the search box using the Win32 cue banner,
        /// the only supported way on .NET Framework 4.8 (TextBox.PlaceholderText is .NET 6+).
        /// </summary>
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
            Panel[] cards = new Panel[]
            {
                pnlAllTasks,
                pnlPendingTasks,
                pnlInProgressTasks,
                pnlCompletedTasks
            };

            for (int i = 0; i < cards.Length; i++)
            {
                ApplyRoundedRegion(cards[i], CardCornerRadius);
            }

            ApplyRoundedRegion(pnlFilters, SectionCornerRadius);
            ApplyRoundedRegion(pnlTasksList, SectionCornerRadius);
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

        private void SectionPanel_SizeChanged(object sender, EventArgs e)
        {
            ApplyRoundedRegion(sender as Control, SectionCornerRadius);
        }

        // ---------------------------------------------------------------------
        //  Painting (subtle #374151 borders around rounded surfaces)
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
