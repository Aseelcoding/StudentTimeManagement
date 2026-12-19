using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using StudentTimeManagement.Forms.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Creates and edits a task through the application service.
    /// </summary>
    public partial class FrmAddEditTask : Form
    {
        private const int SectionCornerRadius = 10;
        private const int SubCardCornerRadius = 8;
        private const int EmSetCueBanner = 0x1501;

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color SubCardBorderColor = Color.FromArgb(55, 65, 81);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly StudentTaskService _taskService;
        private readonly string _ownerId;
        private readonly TaskItem _existingTask;
        private readonly List<Subtask> _subtasks = new List<Subtask>();
        private bool _isLayingOut;
        private bool _isLoading;

        public event EventHandler TaskSaved;

        public FrmAddEditTask() : this(null, null, null)
        {
        }

        public FrmAddEditTask(StudentTaskService taskService, string ownerId, TaskItem task)
        {
            _taskService = taskService;
            _ownerId = ownerId;
            _existingTask = task;

            InitializeComponent();
            WireEvents();
            ConfigureForm();
        }

        private void WireEvents()
        {
            btnSave.Click += delegate { SaveTask(); };
            btnAddSubtask.Click += delegate { AddSubtask(); };
            chkHasDeadline.CheckedChanged += delegate { UpdateDeadlineControls(); };
            rdoManualPriority.CheckedChanged += delegate { cmbPriority.Enabled = rdoManualPriority.Checked; };
            rdoAutomaticPriority.CheckedChanged += delegate { cmbPriority.Enabled = rdoManualPriority.Checked; };

            chkSubtask1.CheckedChanged += delegate { SetSubtaskCompletion(0, chkSubtask1.Checked); };
            chkSubtask2.CheckedChanged += delegate { SetSubtaskCompletion(1, chkSubtask2.Checked); };
            chkSubtask3.CheckedChanged += delegate { SetSubtaskCompletion(2, chkSubtask3.Checked); };

            btnRemoveSubtask1.Click += delegate { RemoveSubtask(0); };
            btnRemoveSubtask2.Click += delegate { RemoveSubtask(1); };
            btnRemoveSubtask3.Click += delegate { RemoveSubtask(2); };
        }

        private void ConfigureForm()
        {
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;

            if (_existingTask == null)
            {
                lblFormTitle.Text = "Add New Task";
                lblFormSubtitle.Text = "Create and organize your task.";
                cmbCategory.SelectedIndex = 0;
                cmbStatus.SelectedItem = "Pending";
                cmbPriority.SelectedItem = "Medium";
                rdoManualPriority.Checked = true;
                chkHasDeadline.Checked = false;
            }
            else
            {
                lblFormTitle.Text = "Edit Task";
                lblFormSubtitle.Text = "Update the task details and save your changes.";
                txtTaskTitle.Text = _existingTask.Title;
                txtDescription.Text = _existingTask.Description;
                cmbCategory.SelectedItem = _existingTask.Category.ToString();
                cmbStatus.SelectedItem = StatusToText(_existingTask.Status);
                cmbPriority.SelectedItem = _existingTask.ManualPriority.ToString();

                chkHasDeadline.Checked = _existingTask.Deadline.HasValue;
                if (_existingTask.Deadline.HasValue)
                {
                    dtpDeadline.Value = _existingTask.Deadline.Value;
                    dtpDeadlineTime.Value = DateTime.Today.Add(_existingTask.Deadline.Value.TimeOfDay);
                }

                WorkTask existingWork = _existingTask as WorkTask;
                if (existingWork != null)
                {
                    dtpStartTime.Value = DateTime.Today.Add(existingWork.ShiftStart);
                    dtpEndTime.Value = DateTime.Today.Add(existingWork.ShiftEnd);
                }

                EventTask existingEvent = _existingTask as EventTask;
                if (existingEvent != null)
                {
                    dtpDeadline.Value = existingEvent.StartTime;
                    dtpStartTime.Value = DateTime.Today.Add(existingEvent.StartTime.TimeOfDay);
                    dtpEndTime.Value = DateTime.Today.Add(existingEvent.EndTime.TimeOfDay);
                }

                _subtasks.AddRange(_existingTask.Subtasks);
            }

            LoadSubtasks();
            UpdateDeadlineControls();
            ApplyPriorityMode();
        }

        private static string StatusToText(TaskStatus status)
        {
            return status == TaskStatus.InProgress ? "In Progress" : status.ToString();
        }

        private void ApplyPriorityMode()
        {
            if (_existingTask != null)
            {
                rdoAutomaticPriority.Checked = _existingTask.IsPriorityAutomatic;
                rdoManualPriority.Checked = !_existingTask.IsPriorityAutomatic;
            }
            else if (!rdoManualPriority.Checked && !rdoAutomaticPriority.Checked)
                rdoManualPriority.Checked = true;

            cmbPriority.Enabled = rdoManualPriority.Checked;
        }

        private void UpdateDeadlineControls()
        {
            bool enabled = chkHasDeadline.Checked;
            dtpDeadline.Enabled = enabled;
            dtpDeadlineTime.Enabled = enabled;
        }

        private void AddSubtask()
        {
            string title = (txtSubtaskTitle.Text ?? string.Empty).Trim();
            if (title.Length == 0)
            {
                MessageBox.Show(this, "Enter a subtask title first.", "Subtask",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSubtaskTitle.Focus();
                return;
            }

            if (_subtasks.Count >= 3)
            {
                MessageBox.Show(this, "The current form supports up to three subtasks.",
                    "Subtask limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _subtasks.Add(new Subtask(title));
            txtSubtaskTitle.Clear();
            LoadSubtasks();
        }

        private void RemoveSubtask(int index)
        {
            if (index < 0 || index >= _subtasks.Count)
                return;

            _subtasks.RemoveAt(index);
            LoadSubtasks();
        }

        private void SetSubtaskCompletion(int index, bool completed)
        {
            if (_isLoading || index < 0 || index >= _subtasks.Count)
                return;

            if (completed)
                _subtasks[index].MarkDone();
            else
                _subtasks[index].MarkNotDone();
        }

        private void LoadSubtasks()
        {
            _isLoading = true;
            try
            {
                CheckBox[] checks = { chkSubtask1, chkSubtask2, chkSubtask3 };
                Label[] labels = { lblSubtask1, lblSubtask2, lblSubtask3 };
                Panel[] cards = { pnlSubtask1, pnlSubtask2, pnlSubtask3 };

                for (int i = 0; i < cards.Length; i++)
                {
                    bool visible = i < _subtasks.Count;
                    cards[i].Visible = visible;
                    if (!visible)
                        continue;

                    labels[i].Text = _subtasks[i].Title;
                    checks[i].Checked = _subtasks[i].IsCompleted;
                }

                LayoutSubtasks();
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void SaveTask()
        {
            if (_taskService == null || string.IsNullOrWhiteSpace(_ownerId))
            {
                MessageBox.Show(this, "Task services are not available. Please reopen the application.",
                    "Unable to save", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string title = (txtTaskTitle.Text ?? string.Empty).Trim();
            if (title.Length == 0)
            {
                MessageBox.Show(this, "Task title is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTaskTitle.Focus();
                return;
            }

            if (cmbCategory.SelectedIndex <= 0)
            {
                MessageBox.Show(this, "Select a task category.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return;
            }

            try
            {
                TaskItem task = BuildTask(title);
                task.SetPriorityMode(rdoAutomaticPriority.Checked);
                if (_existingTask != null)
                    task.PreserveCreationTimestamp(_existingTask.CreatedAt);
                string statusText = Convert.ToString(cmbStatus.SelectedItem);
                TaskStatus status = statusText == "In Progress"
                    ? TaskStatus.InProgress
                    : (TaskStatus)Enum.Parse(typeof(TaskStatus), statusText);
                task.ChangeStatus(status);

                foreach (Subtask subtask in _subtasks)
                    task.AddSubtask(subtask);

                if (_existingTask != null)
                {
                    foreach (Reminder reminder in _existingTask.Reminders)
                        task.AddReminder(reminder);

                    if (!_taskService.Update(task, DateTime.Now))
                        throw new InvalidOperationException("The task no longer exists or cannot be updated.");
                }
                else
                {
                    _taskService.Add(task, DateTime.Now);
                }

                TaskSaved?.Invoke(this, EventArgs.Empty);
            }
            catch (OperationCanceledException)
            {
                // The user cancelled a category-specific detail prompt.
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Unable to save task",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private TaskItem BuildTask(string title)
        {
            DateTime? deadline = chkHasDeadline.Checked
                ? (DateTime?)dtpDeadline.Value.Date.Add(dtpDeadlineTime.Value.TimeOfDay)
                : null;

            Priority priority = rdoAutomaticPriority.Checked
                ? Priority.Medium
                : (Priority)Enum.Parse(typeof(Priority), Convert.ToString(cmbPriority.SelectedItem));

            string description = txtDescription.Text ?? string.Empty;
            string taskId = _existingTask == null
                ? Guid.NewGuid().ToString("N")
                : _existingTask.TaskId;

            string category = Convert.ToString(cmbCategory.SelectedItem);

            if (category == "Academic")
            {
                AcademicTask old = _existingTask as AcademicTask;
                string course = PromptRequired("Course name", old == null ? null : old.CourseName);
                return new AcademicTask(taskId, _ownerId, title, description, deadline, priority, course);
            }

            if (category == "Work")
            {
                WorkTask old = _existingTask as WorkTask;
                string workplace = PromptRequired("Workplace", old == null ? null : old.Workplace);
                TimeSpan shiftStart = dtpStartTime.Value.TimeOfDay;
                TimeSpan shiftEnd = dtpEndTime.Value.TimeOfDay;
                return new WorkTask(taskId, _ownerId, title, description, deadline, priority,
                    workplace, shiftStart, shiftEnd);
            }

            if (category == "Personal")
            {
                PersonalTask old = _existingTask as PersonalTask;
                string activity = PromptRequired("Activity type", old == null ? null : old.ActivityType);
                return new PersonalTask(taskId, _ownerId, title, description, deadline, priority,
                    activity, old != null && old.IsRecurring);
            }

            if (category == "Event")
            {
                EventTask old = _existingTask as EventTask;
                string venue = PromptRequired("Event venue", old == null ? null : old.Venue);
                DateTime eventDate = _existingTask is EventTask
                    ? ((EventTask)_existingTask).StartTime.Date
                    : dtpDeadline.Value.Date;
                DateTime start = eventDate.Add(dtpStartTime.Value.TimeOfDay);
                DateTime end = eventDate.Add(dtpEndTime.Value.TimeOfDay);
                if (end <= start)
                    end = end.AddDays(1);

                return new EventTask(taskId, _ownerId, title, description, deadline, priority,
                    venue, start, end);
            }

            if (category == "Organisational")
            {
                OrganisationalTask old = _existingTask as OrganisationalTask;
                string organisation = PromptRequired("Organisation name", old == null ? null : old.OrganisationName);
                string role = PromptRequired("Your role", old == null ? null : old.Role);
                return new OrganisationalTask(taskId, _ownerId, title, description, deadline, priority,
                    organisation, role);
            }

            throw new InvalidOperationException("The selected task category is not supported.");
        }

        private string PromptRequired(string fieldName, string initialValue)
        {
            using (Form dialog = new Form())
            using (Label label = new Label())
            using (TextBox input = new TextBox())
            using (Button save = new Button())
            using (Button cancel = new Button())
            {
                dialog.Text = fieldName;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new Size(380, 132);
                dialog.BackColor = Color.FromArgb(31, 41, 55);
                dialog.ForeColor = Color.White;

                label.Text = fieldName + " is required:";
                label.SetBounds(16, 14, 348, 24);
                input.SetBounds(16, 43, 348, 28);
                input.Text = initialValue ?? string.Empty;
                save.Text = "Continue";
                save.DialogResult = DialogResult.OK;
                save.SetBounds(188, 88, 84, 30);
                cancel.Text = "Cancel";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.SetBounds(280, 88, 84, 30);

                dialog.Controls.AddRange(new Control[] { label, input, save, cancel });
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    throw new OperationCanceledException();

                string value = input.Text.Trim();
                if (value.Length == 0)
                    throw new ArgumentException(fieldName + " cannot be empty.");

                return value;
            }
        }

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
                return;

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

        private void ApplyPlaceholders()
        {
            SetCueBanner(txtTaskTitle, "Enter task title...");
            SetCueBanner(txtDescription, "Enter task description or instructions...");
            SetCueBanner(txtSubtaskTitle, "Enter subtask title...");
        }

        private static void SetCueBanner(TextBox textBox, string placeholder)
        {
            if (textBox == null || !textBox.IsHandleCreated)
                return;

            SendMessage(textBox.Handle, EmSetCueBanner, new IntPtr(1), placeholder);
        }

        private void ApplyAllRegions()
        {
            Panel[] sections = { pnlBasicInformation, pnlDeadline, pnlPriority, pnlSubtasks };
            foreach (Panel section in sections)
                ApplyRoundedRegion(section, SectionCornerRadius);

            Panel[] cards = { pnlSubtask1, pnlSubtask2, pnlSubtask3 };
            foreach (Panel card in cards)
                ApplyRoundedRegion(card, SubCardCornerRadius);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width <= 0 || control.Height <= 0)
                return;

            Rectangle bounds = new Rectangle(0, 0, control.Width, control.Height);
            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, radius))
            {
                Region previous = control.Region;
                control.Region = new Region(path);
                if (previous != null)
                    previous.Dispose();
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

        private void SectionPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(1, 1, panel.Width - 3, panel.Height - 3);
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, SectionCornerRadius - 1))
            using (Pen pen = new Pen(BorderColor))
                e.Graphics.DrawPath(pen, path);
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(1, 1, panel.Width - 3, panel.Height - 3);
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, SubCardCornerRadius - 1))
            using (Pen pen = new Pen(SubCardBorderColor))
                e.Graphics.DrawPath(pen, path);
        }

        private void InputPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, 6))
            using (Pen pen = new Pen(BorderColor))
                e.Graphics.DrawPath(pen, path);
        }

        private void LayoutSections()
        {
            if (flpSections == null || flpSections.IsDisposed)
                return;

            int available = flpSections.ClientSize.Width - flpSections.Padding.Horizontal;
            int contentHeight = flpSections.Padding.Vertical;

            for (int i = 0; i < flpSections.Controls.Count; i++)
            {
                Control child = flpSections.Controls[i];
                contentHeight += child.Height + child.Margin.Vertical;
            }

            if (contentHeight > flpSections.ClientSize.Height)
                available -= SystemInformation.VerticalScrollBarWidth;

            available = Math.Max(320, available - 1);
            for (int i = 0; i < flpSections.Controls.Count; i++)
                flpSections.Controls[i].Width = available;
        }

        private void LayoutSubtasks()
        {
            if (flpSubtasks == null || flpSubtasks.IsDisposed)
                return;

            int available = flpSubtasks.ClientSize.Width - flpSubtasks.Padding.Horizontal;
            int contentHeight = flpSubtasks.Padding.Vertical;

            for (int i = 0; i < flpSubtasks.Controls.Count; i++)
            {
                Control child = flpSubtasks.Controls[i];
                contentHeight += child.Height + child.Margin.Vertical;
            }

            if (contentHeight > flpSubtasks.ClientSize.Height)
                available -= SystemInformation.VerticalScrollBarWidth;

            available = Math.Max(240, available - 1);
            for (int i = 0; i < flpSubtasks.Controls.Count; i++)
                flpSubtasks.Controls[i].Width = available;
        }
    }
}