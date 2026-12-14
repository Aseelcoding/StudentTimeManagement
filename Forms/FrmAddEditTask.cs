using StudentTimeManagement.Forms.UI;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Add / Edit Task form.
    /// Presentation only: it renders the layout and keeps the sections responsive.
    /// No validation, persistence, category toggling, priority calculation, or navigation
    /// lives here - those belong to the application layer.
    /// </summary>
    public partial class FrmAddEditTask : Form
    {
        private const int SectionCornerRadius = 10;
        private const int InputCornerRadius = 6;
        private const int SubCardCornerRadius = 8;

        private const int EmSetCueBanner = 0x1501;

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color SubCardBorderColor = Color.FromArgb(55, 65, 81);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private bool _isLayingOut;

        public FrmAddEditTask()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------------------
        //  Lifecycle (overrides only - no business event subscriptions)
        // ---------------------------------------------------------------------

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ApplyAllRegions();
            ApplyPlaceholders();
            LayoutSections();
            LayoutSubtasks();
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
                LayoutSubtasks();
            }
            finally
            {
                _isLayingOut = false;
            }
        }

        // ---------------------------------------------------------------------
        //  Placeholders
        // ---------------------------------------------------------------------

        private void ApplyPlaceholders()
        {
            SetCueBanner(txtTaskTitle, "Enter task title...");
            SetCueBanner(txtDescription, "Enter task description or instructions...");
            SetCueBanner(txtSubtaskTitle, "Enter subtask title...");
        }

        private static void SetCueBanner(TextBox textBox, string placeholder)
        {
            if (textBox == null || !textBox.IsHandleCreated)
            {
                return;
            }

            SendMessage(textBox.Handle, EmSetCueBanner, new IntPtr(1), placeholder);
        }

        // ---------------------------------------------------------------------
        //  Rounded corners
        // ---------------------------------------------------------------------

        private void ApplyAllRegions()
        {
            Panel[] sections = new Panel[]
            {
                pnlBasicInformation,
                pnlDeadline,
                pnlPriority,
                pnlSubtasks
            };

            for (int i = 0; i < sections.Length; i++)
            {
                ApplyRoundedRegion(sections[i], SectionCornerRadius);
            }

            Panel[] subCards = new Panel[]
            {
                pnlSubtask1,
                pnlSubtask2,
                pnlSubtask3
            };

            for (int i = 0; i < subCards.Length; i++)
            {
                ApplyRoundedRegion(subCards[i], SubCardCornerRadius);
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
            ApplyRoundedRegion(sender as Control, SubCardCornerRadius);
        }

        // ---------------------------------------------------------------------
        //  Painting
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

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, SubCardCornerRadius - 1))
            using (Pen pen = new Pen(SubCardBorderColor))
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

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, InputCornerRadius))
            using (Pen pen = new Pen(BorderColor))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        // ---------------------------------------------------------------------
        //  Responsive layout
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

        /// <summary>
        /// Stretches each mock subtask entry to the width of the subtask list.
        /// </summary>
        private void LayoutSubtasks()
        {
            if (flpSubtasks == null || flpSubtasks.IsDisposed)
            {
                return;
            }

            int available = flpSubtasks.ClientSize.Width - flpSubtasks.Padding.Horizontal;

            int contentHeight = flpSubtasks.Padding.Vertical;

            for (int i = 0; i < flpSubtasks.Controls.Count; i++)
            {
                Control child = flpSubtasks.Controls[i];
                contentHeight += child.Height + child.Margin.Vertical;
            }

            if (contentHeight > flpSubtasks.ClientSize.Height)
            {
                available -= SystemInformation.VerticalScrollBarWidth;
            }

            available -= 1;

            if (available < 240)
            {
                available = 240;
            }

            for (int i = 0; i < flpSubtasks.Controls.Count; i++)
            {
                Control child = flpSubtasks.Controls[i];

                if (child.Width != available)
                {
                    child.Width = available;
                }
            }
        }
    }
}