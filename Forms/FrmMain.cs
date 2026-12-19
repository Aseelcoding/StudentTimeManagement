using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using StudentTimeManagement.Forms.UI;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;

namespace StudentTimeManagement.Forms
{
    public partial class FrmMain : Form
    {
        private readonly Dictionary<string, RoundedButton> _navButtons =
            new Dictionary<string, RoundedButton>(StringComparer.OrdinalIgnoreCase);

        private Form _currentPage;
        private string _selectedTaskId;
        private readonly StudentAccount _student;
        private readonly StudentTaskService _taskService;
        private readonly ReminderManager _reminderManager;
        private Timer _reminderTimer;
        private Timer _toastDismissTimer;
        private Panel _reminderToast;
        private Label _toastTitle;
        private Label _toastMessage;

        public event EventHandler LogoutRequested;

        public FrmMain() : this(null, null, null)
        {
        }

        public FrmMain(StudentAccount student, StudentTaskService taskService, ReminderManager reminderManager)
        {
            _student = student;
            _taskService = taskService;
            _reminderManager = reminderManager;
            InitializeComponent();

            _navButtons.Add("dashboard", btnDashboard);
            _navButtons.Add("tasks", btnTasks);
            _navButtons.Add("calendar", btnCalendar);
            _navButtons.Add("reminders", btnReminders);
            _navButtons.Add("profile", btnProfile);

            WireShellEvents();
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            if (_student != null)
                SetStudentName(_student.FullName);

            // Avoid creating child forms while the Visual Studio Designer loads this form.
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                ShowPage("dashboard");
                InitializeReminderNotifications();
            }
        }

        private void InitializeReminderNotifications()
        {
            if (_student == null || _taskService == null || _reminderManager == null)
                return;

            CreateReminderToast();

            _reminderTimer = new Timer { Interval = 15000 };
            _reminderTimer.Tick += delegate { CheckDueReminders(); };
            Shown += delegate
            {
                CheckDueReminders();
                _reminderTimer.Start();
            };
        }

        private void CheckDueReminders()
        {
            if (_student == null || _taskService == null || _reminderManager == null ||
                _reminderToast == null)
                return;

            try
            {
                // Keep deadline-based reminders synchronized while the application is running.
                _reminderManager.ScheduleAutomaticReminders(_student.StudentId);

                Dictionary<string, string> taskTitles = new Dictionary<string, string>();
                foreach (TaskItem task in _taskService.GetAll())
                    taskTitles[task.TaskId] = task.Title;

                IList<Reminder> due = _reminderManager.GetDueReminders(_student.StudentId, DateTime.Now);
                if (due.Count == 0)
                    return;

                List<string> messages = new List<string>();
                foreach (Reminder reminder in due)
                {
                    string title;
                    if (!taskTitles.TryGetValue(reminder.TaskId, out title))
                        title = "your task";
                    messages.Add(reminder.GetMessage(title));
                }

                string body = due.Count == 1
                    ? messages[0]
                    : due.Count + " reminders are due:\n" + string.Join("\n", messages.GetRange(0, Math.Min(3, messages.Count)));
                if (messages.Count > 3)
                    body += "\nAnd " + (messages.Count - 3) + " more...";

                ShowReminderToast(
                    due.Count == 1 ? "TASK REMINDER" : due.Count + " TASK REMINDERS",
                    body);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Reminder notification error: " + ex);
            }
        }

        private void CreateReminderToast()
        {
            _reminderToast = new Panel
            {
                Name = "pnlReminderToast",
                Size = new System.Drawing.Size(370, 118),
                BackColor = System.Drawing.Color.FromArgb(31, 41, 55),
                Visible = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Padding = new Padding(16, 12, 16, 12)
            };

            Panel accent = new Panel
            {
                BackColor = System.Drawing.Color.FromArgb(59, 130, 246),
                Dock = DockStyle.Left,
                Width = 4
            };
            _toastTitle = new Label
            {
                AutoSize = false,
                Location = new System.Drawing.Point(18, 12),
                Size = new System.Drawing.Size(292, 22),
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(96, 165, 250),
                Text = "TASK REMINDER"
            };
            _toastMessage = new Label
            {
                AutoSize = false,
                Location = new System.Drawing.Point(18, 38),
                Size = new System.Drawing.Size(330, 62),
                Font = new System.Drawing.Font("Segoe UI", 9F),
                ForeColor = System.Drawing.Color.FromArgb(243, 244, 246),
                Text = string.Empty
            };
            Button close = new Button
            {
                Text = "×",
                FlatStyle = FlatStyle.Flat,
                BackColor = System.Drawing.Color.FromArgb(31, 41, 55),
                ForeColor = System.Drawing.Color.FromArgb(156, 163, 175),
                Font = new System.Drawing.Font("Segoe UI", 12F),
                Size = new System.Drawing.Size(28, 28),
                Location = new System.Drawing.Point(334, 6),
                Cursor = Cursors.Hand
            };
            close.FlatAppearance.BorderSize = 0;
            close.Click += delegate { HideReminderToast(); };

            _reminderToast.Controls.Add(accent);
            _reminderToast.Controls.Add(_toastTitle);
            _reminderToast.Controls.Add(_toastMessage);
            _reminderToast.Controls.Add(close);
            _reminderToast.Click += delegate { OpenRemindersFromToast(); };
            _toastTitle.Click += delegate { OpenRemindersFromToast(); };
            _toastMessage.Click += delegate { OpenRemindersFromToast(); };
            pnlWorkspace.Controls.Add(_reminderToast);
            _reminderToast.BringToFront();

            _toastDismissTimer = new Timer { Interval = 8000 };
            _toastDismissTimer.Tick += delegate { HideReminderToast(); };
            pnlWorkspace.Resize += delegate { PositionReminderToast(); };
            PositionReminderToast();
        }

        private void PositionReminderToast()
        {
            if (_reminderToast == null)
                return;

            _reminderToast.Location = new System.Drawing.Point(
                Math.Max(12, pnlWorkspace.ClientSize.Width - _reminderToast.Width - 24),
                86);
        }

        private void ShowReminderToast(string title, string message)
        {
            if (_reminderToast == null || IsDisposed)
                return;

            _toastTitle.Text = title;
            _toastMessage.Text = message;
            PositionReminderToast();
            _reminderToast.Visible = true;
            _reminderToast.BringToFront();
            _toastDismissTimer.Stop();
            _toastDismissTimer.Start();
        }

        private void HideReminderToast()
        {
            if (_toastDismissTimer != null)
                _toastDismissTimer.Stop();
            if (_reminderToast != null)
                _reminderToast.Visible = false;
        }

        private void OpenRemindersFromToast()
        {
            HideReminderToast();
            ShowPage("reminders");
        }

        public void SetStudentName(string fullName)
        {
            string name = string.IsNullOrWhiteSpace(fullName) ? "Student" : fullName.Trim();
            lblUserName.Text = "Welcome back, " + name;
        }

        private void WireShellEvents()
        {
            btnDashboard.Click += delegate { ShowPage("dashboard"); };
            btnTasks.Click += delegate { ShowPage("tasks"); };
            btnCalendar.Click += delegate { ShowPage("calendar"); };
            btnReminders.Click += delegate { ShowPage("reminders"); };
            btnProfile.Click += delegate { ShowPage("profile"); };
            btnSettings.Click += delegate { ShowPage("settings"); };

            btnLogout.Click += delegate
            {
                EventHandler handler = LogoutRequested;
                if (handler != null)
                    handler(this, EventArgs.Empty);
                else
                    Close();
            };
        }

        private void SetActiveNavigation(string key)
        {
            foreach (KeyValuePair<string, RoundedButton> item in _navButtons)
            {
                bool selected = string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase);
                item.Value.BackColor = selected
                    ? System.Drawing.Color.FromArgb(37, 99, 235)
                    : System.Drawing.Color.FromArgb(31, 41, 55);
                item.Value.HoverBackColor = selected
                    ? System.Drawing.Color.FromArgb(29, 78, 216)
                    : System.Drawing.Color.FromArgb(55, 65, 81);
                item.Value.Invalidate();
            }

            bool settingsSelected = string.Equals(key, "settings", StringComparison.OrdinalIgnoreCase);
            btnSettings.BackColor = settingsSelected
                ? System.Drawing.Color.FromArgb(37, 99, 235)
                : System.Drawing.Color.FromArgb(31, 41, 55);
            btnSettings.Invalidate();
        }

        private void ShowPage(string key)
        {
            ShowPage(key, null);
        }

        private void ShowPage(string key, TaskItem selectedTask)
        {
            if (selectedTask != null)
                _selectedTaskId = selectedTask.TaskId;
            else if (key == "tasks" || key == "dashboard")
                _selectedTaskId = null;

            Form page = CreatePage(key, selectedTask);
            if (page == null)
                return;

            if (_currentPage != null)
            {
                pnlContent.Controls.Remove(_currentPage);
                _currentPage.Dispose();
                _currentPage = null;
            }

            PreparePageForHosting(page);
            WirePageNavigation(page);

            _currentPage = page;
            pnlContent.Controls.Add(page);
            page.Show();
            page.BringToFront();

            if (key == "task-details" || key == "add-edit-task")
                SetActiveNavigation("tasks");
            else
                SetActiveNavigation(key);
        }

        private Form CreatePage(string key, TaskItem selectedTask)
        {
            switch (key)
            {
                case "dashboard":
                    FrmDashboard dashboard = new FrmDashboard();
                    dashboard.LoadTasks(_taskService == null
                        ? new List<StudentTimeManagement.Domain.Entities.TaskItem>()
                        : _taskService.GetAll());
                    return dashboard;
                case "tasks": return new FrmTasks(_taskService);
                case "calendar": return new FrmCalendar(_taskService);
                case "reminders": return new FrmReminders(_taskService, _reminderManager);
                case "profile":
                    FrmProfile profile = new FrmProfile();
                    if (_student != null)
                        profile.LoadStudent(_student);
                    return profile;
                case "settings": return new FrmSettings();
                case "task-details":
                    FrmTaskDetails details = new FrmTaskDetails(_taskService,
                        selectedTask ?? (_taskService == null || string.IsNullOrEmpty(_selectedTaskId)
                            ? null : _taskService.GetById(_selectedTaskId)));
                    details.EditRequested += delegate
                    {
                        TaskItem task = _taskService == null || string.IsNullOrEmpty(_selectedTaskId)
                            ? null : _taskService.GetById(_selectedTaskId);
                        if (task != null)
                            ShowPage("add-edit-task", task);
                    };
                    details.TaskDeleted += delegate { ShowPage("tasks"); };
                    return details;
                case "add-edit-task":
                    FrmAddEditTask editor = new FrmAddEditTask(_taskService,
                        _student == null ? null : _student.StudentId, selectedTask);
                    editor.TaskSaved += delegate { ShowPage("tasks"); };
                    return editor;
                default: return null;
            }
        }

        private static void PreparePageForHosting(Form page)
        {
            page.SuspendLayout();

            Control sidebar = FindControl(page, "pnlSidebar");
            if (sidebar != null && sidebar.Parent != null)
            {
                sidebar.Parent.Controls.Remove(sidebar);
                sidebar.Dispose();
            }

            Control topBar = FindControl(page, "pnlTopBar");
            if (topBar != null && topBar.Parent != null)
            {
                TableLayoutPanel table = topBar.Parent as TableLayoutPanel;
                int row = table == null ? -1 : table.GetRow(topBar);
                topBar.Parent.Controls.Remove(topBar);
                topBar.Dispose();

                if (table != null && row >= 0 && row < table.RowStyles.Count)
                {
                    table.RowStyles[row].SizeType = SizeType.Absolute;
                    table.RowStyles[row].Height = 0F;
                }
            }

            Control mainPanel = FindControl(page, "pnlMain");
            if (mainPanel != null)
                mainPanel.Dock = DockStyle.Fill;

            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.StartPosition = FormStartPosition.Manual;
            page.ShowInTaskbar = false;
            page.Dock = DockStyle.Fill;
            page.Margin = Padding.Empty;
            page.ResumeLayout(true);
        }

        private void WirePageNavigation(Form page)
        {
            WireButton(page, "btnAddTask", delegate { ShowPage("add-edit-task"); });
            WireButton(page, "btnViewAllTasks", delegate { ShowPage("tasks"); });

            FrmTasks tasksPage = page as FrmTasks;
            if (tasksPage != null)
            {
                WireButton(page, "btnViewDetails", delegate
                {
                    TaskItem task = tasksPage.SelectedTask;
                    if (task != null)
                        ShowPage("task-details", task);
                });
                WireButton(page, "btnEditTask", delegate
                {
                    TaskItem task = tasksPage.SelectedTask;
                    if (task != null)
                        ShowPage("add-edit-task", task);
                });
            }

            WireButton(page, "btnBackToTasks", delegate { ShowPage("tasks"); });
            WireButton(page, "btnCancel", delegate { ShowPage("tasks"); });

            WireButton(page, "btnDashboard", delegate { ShowPage("dashboard"); });
            WireButton(page, "btnTasks", delegate { ShowPage("tasks"); });
            WireButton(page, "btnCalendar", delegate { ShowPage("calendar"); });
            WireButton(page, "btnReminders", delegate { ShowPage("reminders"); });
            WireButton(page, "btnProfile", delegate { ShowPage("profile"); });
            WireButton(page, "btnSettings", delegate { ShowPage("settings"); });
            WireButton(page, "btnLogout", delegate
            {
                EventHandler handler = LogoutRequested;
                if (handler != null)
                    handler(this, EventArgs.Empty);
                else
                    Close();
            });
        }

        private static void WireButton(Form page, string name, EventHandler handler)
        {
            Button button = FindControl(page, name) as Button;
            if (button != null)
                button.Click += handler;
        }

        private static Control FindControl(Control parent, string name)
        {
            if (parent == null)
                return null;

            Control[] matches = parent.Controls.Find(name, true);
            return matches.Length == 0 ? null : matches[0];
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_reminderTimer != null)
            {
                _reminderTimer.Stop();
                _reminderTimer.Dispose();
                _reminderTimer = null;
            }

            if (_toastDismissTimer != null)
            {
                _toastDismissTimer.Stop();
                _toastDismissTimer.Dispose();
                _toastDismissTimer = null;
            }

            if (_reminderToast != null)
            {
                pnlWorkspace.Controls.Remove(_reminderToast);
                _reminderToast.Dispose();
                _reminderToast = null;
            }

            if (_currentPage != null)
            {
                pnlContent.Controls.Remove(_currentPage);
                _currentPage.Dispose();
                _currentPage = null;
            }

            base.OnFormClosed(e);
        }
    }
}
