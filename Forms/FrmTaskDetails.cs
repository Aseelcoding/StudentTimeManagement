using StudentTimeManagement.Forms.UI;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>Displays the selected task and exposes edit/delete actions.</summary>
    public partial class FrmTaskDetails : Form
    {
        private const int SectionCornerRadius = 10;
        private const int CardCornerRadius = 8;

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);

        private bool _isLayingOut;
        private readonly StudentTaskService _taskService;
        private readonly TaskItem _task;

        public event EventHandler EditRequested;
        public event EventHandler TaskDeleted;

        public FrmTaskDetails() : this(null, null)
        {
        }

        public FrmTaskDetails(StudentTaskService taskService, TaskItem task)
        {
            _taskService = taskService;
            _task = task;
            InitializeComponent();
            btnEditTask.Click += delegate { EditRequested?.Invoke(this, EventArgs.Empty); };
            btnEditTaskFooter.Click += delegate { EditRequested?.Invoke(this, EventArgs.Empty); };
            btnDeleteTask.Click += delegate { DeleteTask(); };
            if (_task != null)
                LoadTask(_task);
        }

        private void DeleteTask()
        {
            if (_task == null || _taskService == null)
                return;

            DialogResult answer = MessageBox.Show(this,
                "Delete \"" + _task.Title + "\"? This action cannot be undone.",
                "Delete Task", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
                return;

            if (_taskService.Delete(_task.TaskId))
                TaskDeleted?.Invoke(this, EventArgs.Empty);
            else
                MessageBox.Show(this, "The task could not be found.", "Delete Task",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void LoadTask(TaskItem task)
        {
            lblPageTitle.Text = "Task Details";
            lblPageSubtitle.Text = "Review the selected task.";
            lblTaskTitle.Text = task.Title;
            lblCategory.Text = task.Category.ToString();
            lblTaskStatus.Text = task.Status == TaskStatus.InProgress ? "In Progress" : task.Status.ToString();
            lblTaskPriority.Text = task.ManualPriority.ToString();
            lblDeadline.Text = task.Deadline.HasValue ? task.Deadline.Value.ToString("MMM d, yyyy") : "No deadline";
            lblDeadlineTime.Text = task.Deadline.HasValue ? task.Deadline.Value.ToString("h:mm tt") : string.Empty;
            lblSchedulingDeadline.Text = task.Deadline.HasValue ? task.Deadline.Value.ToString("f") : "No deadline";
            lblSchedulingDeadlineTime.Text = task.Deadline.HasValue ? task.Deadline.Value.ToString("h:mm tt") : string.Empty;
            lblTaskDescription.Text = string.IsNullOrWhiteSpace(task.Description) ? "No description provided." : task.Description;
            lblCreatedDate.Text = "Created: " + task.CreatedAt.ToString("MMM d, yyyy h:mm tt");
            lblLastUpdated.Text = task.GetDetails();

            int progress = (int)Math.Round(task.CalculateProgress());
            prgTaskProgress.Value = Math.Max(prgTaskProgress.Minimum, Math.Min(prgTaskProgress.Maximum, progress));
            lblProgressText.Text = progress + "%";

            Label[] subtaskLabels = { lblSubtask1, lblSubtask2, lblSubtask3 };
            Label[] subtaskChecks = { lblSubtaskCheck1, lblSubtaskCheck2, lblSubtaskCheck3 };
            Panel[] subtaskCards = { pnlSubtask1, pnlSubtask2, pnlSubtask3 };
            for (int i = 0; i < subtaskCards.Length; i++)
            {
                bool visible = i < task.Subtasks.Count;
                subtaskCards[i].Visible = visible;
                if (visible)
                {
                    subtaskLabels[i].Text = task.Subtasks[i].Title;
                    subtaskChecks[i].Text = task.Subtasks[i].IsCompleted ? "✓" : "○";
                }
            }
            lblSubtasksSubtitle.Text = task.Subtasks.Count + " subtasks";

            Label[] reminderLabels = { lblReminder1, lblReminder2 };
            Label[] reminderStatuses = { lblReminderStatus1, lblReminderStatus2 };
            Panel[] reminderCards = { pnlReminder1, pnlReminder2 };
            for (int i = 0; i < reminderCards.Length; i++)
            {
                bool visible = i < task.Reminders.Count;
                reminderCards[i].Visible = visible;
                if (visible)
                {
                    reminderLabels[i].Text = task.Reminders[i].GetMessage(task.Title)
                        + " — " + task.Reminders[i].ReminderTime.ToString("g");
                    reminderStatuses[i].Text = task.Reminders[i].IsTriggered ? "Triggered" : "Scheduled";
                }
            }
            lblRemindersTitle.Text = "Reminders (" + task.Reminders.Count + ")";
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