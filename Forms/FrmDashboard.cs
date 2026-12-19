using StudentTimeManagement.Forms.UI;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using TaskStatus = StudentTimeManagement.Domain.Enums.TaskStatus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Dashboard screen of the Student Time Management System.
    /// Presentation only: it renders mock data and keeps the layout responsive.
    /// No authentication, navigation, storage or business logic lives here.
    /// </summary>
    public partial class FrmDashboard : Form
    {
        private const int CardCornerRadius = 10;
        private const int SectionCornerRadius = 12;

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);

        private bool _isLayingOutLists;
        private Label _emptyUpcomingLabel;
        private Label _emptyScheduleLabel;

        public FrmDashboard()
        {
            InitializeComponent();
        }

        public void LoadTasks(IList<TaskItem> tasks)
        {
            IList<TaskItem> studentTasks = tasks ?? new List<TaskItem>();
            DateTime now = DateTime.Now;

            int completed = studentTasks.Count(task => task.Status == TaskStatus.Completed);
            int overdue = studentTasks.Count(task => task.IsOverdue(now));
            int pending = studentTasks.Count - completed;

            lblTotalTasksValue.Text = studentTasks.Count.ToString();
            lblCompletedTasksValue.Text = completed.ToString();
            lblPendingTasksValue.Text = pending.ToString();
            lblOverdueTasksValue.Text = overdue.ToString();

            IList<TaskItem> upcoming = studentTasks
                .Where(task => task.Status != TaskStatus.Completed)
                .OrderBy(task => task.Deadline.HasValue ? task.Deadline.Value : DateTime.MaxValue)
                .Take(3)
                .ToList();

            Panel[] taskPanels = { pnlTask1, pnlTask2, pnlTask3 };
            Label[] titles = { lblTask1Title, lblTask2Title, lblTask3Title };
            Label[] priorities = { lblTask1Priority, lblTask2Priority, lblTask3Priority };
            Label[] metadata = { lblTask1Meta, lblTask2Meta, lblTask3Meta };

            for (int i = 0; i < taskPanels.Length; i++)
            {
                bool hasTask = i < upcoming.Count;
                taskPanels[i].Visible = hasTask;
                if (!hasTask)
                    continue;

                TaskItem task = upcoming[i];
                titles[i].Text = task.Title;
                priorities[i].Text = task.EffectivePriority.ToString();
                string due = task.Deadline.HasValue
                    ? task.Deadline.Value.ToString("MMM d, yyyy h:mm tt")
                    : "No deadline";
                if (task.IsOverdue(now))
                    due = "Overdue • " + due;

                metadata[i].Text = task.Category + " • " + due;
            }

            lblUpcomingTasksTitle.Text = "Upcoming Tasks (" + upcoming.Count + ")";
            SetEmptyState(flpUpcomingTasks, ref _emptyUpcomingLabel,
                upcoming.Count == 0 ? "No tasks yet. Add a task to get started." : null);

            // The current domain model has no separate daily timetable. Do not
            // display fabricated schedule entries from the Designer.
            pnlSchedule1.Visible = false;
            pnlSchedule2.Visible = false;
            pnlSchedule3.Visible = false;
            SetEmptyState(flpTodaySchedule, ref _emptyScheduleLabel,
                "No scheduled activities available.");
        }

        private static void SetEmptyState(FlowLayoutPanel panel, ref Label emptyLabel, string message)
        {
            if (emptyLabel != null)
            {
                panel.Controls.Remove(emptyLabel);
                emptyLabel.Dispose();
                emptyLabel = null;
            }

            if (message == null)
                return;

            emptyLabel = new Label
            {
                AutoSize = false,
                Width = Math.Max(160, panel.ClientSize.Width - panel.Padding.Horizontal - 8),
                Height = 54,
                Margin = new Padding(4, 8, 4, 4),
                ForeColor = Color.FromArgb(156, 163, 175),
                BackColor = Color.FromArgb(31, 41, 55),
                Font = new Font("Segoe UI", 9F),
                Text = message,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(emptyLabel);
        }

        // ---------------------------------------------------------------------
        //  Lifecycle
        // ---------------------------------------------------------------------

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            ApplyAllRegions();
            LayoutLists();
        }

        private void FrmDashboard_Resize(object sender, EventArgs e)
        {
            LayoutLists();
        }

        // ---------------------------------------------------------------------
        //  Rounded corners
        // ---------------------------------------------------------------------

        private void ApplyAllRegions()
        {
            Panel[] cards = new Panel[]
            {
                pnlTotalTasks,
                pnlCompletedTasks,
                pnlPendingTasks,
                pnlOverdueTasks,
                pnlTask1,
                pnlTask2,
                pnlTask3,
                pnlSchedule1,
                pnlSchedule2,
                pnlSchedule3
            };

            for (int i = 0; i < cards.Length; i++)
            {
                ApplyRoundedRegion(cards[i], CardCornerRadius);
            }

            ApplyRoundedRegion(pnlUpcomingTasks, SectionCornerRadius);
            ApplyRoundedRegion(pnlTodaySchedule, SectionCornerRadius);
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
        //  Painting (subtle #374151 borders around the rounded surfaces)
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

        // ---------------------------------------------------------------------
        //  Responsive list layout
        // ---------------------------------------------------------------------

        private void ListPanel_Resize(object sender, EventArgs e)
        {
            if (_isLayingOutLists)
            {
                return;
            }

            _isLayingOutLists = true;

            try
            {
                LayoutList(sender as FlowLayoutPanel);
            }
            finally
            {
                _isLayingOutLists = false;
            }
        }

        private void LayoutLists()
        {
            if (_isLayingOutLists)
            {
                return;
            }

            _isLayingOutLists = true;

            try
            {
                LayoutList(flpUpcomingTasks);
                LayoutList(flpTodaySchedule);
            }
            finally
            {
                _isLayingOutLists = false;
            }
        }

        /// <summary>
        /// Stretches every entry of a vertical <see cref="FlowLayoutPanel"/> to the available width,
        /// reserving room for a vertical scrollbar when the entries do not fit.
        /// </summary>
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

            if (available < 160)
            {
                available = 160;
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
