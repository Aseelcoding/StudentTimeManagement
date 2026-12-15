using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using StudentTimeManagement.Forms.UI;

namespace StudentTimeManagement.Forms
{
    public class FrmMain : Form
    {
        private readonly Dictionary<string, RoundedButton> _navButtons =
            new Dictionary<string, RoundedButton>(StringComparer.OrdinalIgnoreCase);
        private Panel _content;
        private RoundedButton _settingsButton;
        private Label _userNameLabel;
        private Form _currentPage;

        public event EventHandler LogoutRequested;

        public FrmMain()
        {
            BuildShell();
            ShowPage("dashboard");
        }

        public void SetStudentName(string fullName)
        {
            string name = string.IsNullOrWhiteSpace(fullName) ? "Student" : fullName.Trim();
            _userNameLabel.Text = "Welcome back, " + name;
        }

        private void BuildShell()
        {
            Text = "Student Time and Priority Management System";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 700);
            ClientSize = new Size(1366, 850);
            BackColor = Color.FromArgb(17, 24, 39);
            Font = new Font("Segoe UI", 9F);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 2;
            root.RowCount = 1;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.Margin = Padding.Empty;

            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Fill;
            sidebar.BackColor = Color.FromArgb(31, 41, 55);
            sidebar.Padding = new Padding(12, 16, 12, 14);

            TableLayoutPanel sidebarLayout = new TableLayoutPanel();
            sidebarLayout.Dock = DockStyle.Fill;
            sidebarLayout.ColumnCount = 1;
            sidebarLayout.RowCount = 3;
            sidebarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

            Panel brand = new Panel();
            brand.Dock = DockStyle.Fill;
            Label brandTitle = new Label();
            brandTitle.Text = "Student Time";
            brandTitle.Dock = DockStyle.Top;
            brandTitle.Height = 30;
            brandTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            brandTitle.ForeColor = Color.FromArgb(249, 250, 251);
            Label brandSubtitle = new Label();
            brandSubtitle.Text = "TASK & PRIORITY MANAGEMENT";
            brandSubtitle.Dock = DockStyle.Bottom;
            brandSubtitle.Height = 24;
            brandSubtitle.Font = new Font("Segoe UI", 8F);
            brandSubtitle.ForeColor = Color.FromArgb(156, 163, 175);
            brand.Controls.Add(brandTitle);
            brand.Controls.Add(brandSubtitle);

            FlowLayoutPanel navigation = new FlowLayoutPanel();
            navigation.Dock = DockStyle.Fill;
            navigation.FlowDirection = FlowDirection.TopDown;
            navigation.WrapContents = false;
            navigation.AutoScroll = true;
            navigation.BackColor = Color.FromArgb(31, 41, 55);
            navigation.Padding = new Padding(0, 12, 0, 0);

            AddNavigationButton(navigation, "dashboard", "Dashboard");
            AddNavigationButton(navigation, "tasks", "My Tasks");
            AddNavigationButton(navigation, "calendar", "Calendar");
            AddNavigationButton(navigation, "reminders", "Reminders");
            AddNavigationButton(navigation, "profile", "My Profile");

            RoundedButton logout = CreateButton("Logout", Color.FromArgb(31, 41, 55));
            logout.ForeColor = Color.FromArgb(248, 113, 113);
            logout.HoverBackColor = Color.FromArgb(55, 41, 55);
            logout.Dock = DockStyle.Fill;
            logout.Click += delegate
            {
                EventHandler handler = LogoutRequested;
                if (handler != null) handler(this, EventArgs.Empty);
                else Close();
            };

            sidebarLayout.Controls.Add(brand, 0, 0);
            sidebarLayout.Controls.Add(navigation, 0, 1);
            sidebarLayout.Controls.Add(logout, 0, 2);
            sidebar.Controls.Add(sidebarLayout);

            Panel workspace = new Panel();
            workspace.Dock = DockStyle.Fill;
            workspace.BackColor = Color.FromArgb(17, 24, 39);

            Panel topBar = new Panel();
            topBar.Dock = DockStyle.Top;
            topBar.Height = 70;
            topBar.Padding = new Padding(24, 8, 24, 8);
            topBar.BackColor = Color.FromArgb(17, 24, 39);

            TableLayoutPanel topLayout = new TableLayoutPanel();
            topLayout.Dock = DockStyle.Fill;
            topLayout.ColumnCount = 2;
            topLayout.RowCount = 1;
            topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));

            Panel userInfo = new Panel();
            userInfo.Dock = DockStyle.Fill;
            _userNameLabel = new Label();
            _userNameLabel.Text = "Welcome back, Student";
            _userNameLabel.Dock = DockStyle.Top;
            _userNameLabel.Height = 26;
            _userNameLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _userNameLabel.ForeColor = Color.FromArgb(249, 250, 251);
            Label dateLabel = new Label();
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            dateLabel.Dock = DockStyle.Bottom;
            dateLabel.Height = 22;
            dateLabel.Font = new Font("Segoe UI", 8.5F);
            dateLabel.ForeColor = Color.FromArgb(156, 163, 175);
            userInfo.Controls.Add(_userNameLabel);
            userInfo.Controls.Add(dateLabel);

            _settingsButton = CreateButton("Settings", Color.FromArgb(31, 41, 55));
            _settingsButton.Dock = DockStyle.Fill;
            _settingsButton.Click += delegate { ShowPage("settings"); };

            topLayout.Controls.Add(userInfo, 0, 0);
            topLayout.Controls.Add(_settingsButton, 1, 0);
            topBar.Controls.Add(topLayout);

            _content = new Panel();
            _content.Dock = DockStyle.Fill;
            _content.BackColor = Color.FromArgb(17, 24, 39);

            workspace.Controls.Add(_content);
            workspace.Controls.Add(topBar);
            root.Controls.Add(sidebar, 0, 0);
            root.Controls.Add(workspace, 1, 0);
            Controls.Add(root);
        }

        private void AddNavigationButton(FlowLayoutPanel parent, string key, string text)
        {
            RoundedButton button = CreateButton(text, Color.FromArgb(31, 41, 55));
            button.Width = 202;
            button.Height = 42;
            button.Margin = new Padding(0, 0, 0, 8);
            button.HoverBackColor = Color.FromArgb(55, 65, 81);
            button.Click += delegate { ShowPage(key); };
            _navButtons.Add(key, button);
            parent.Controls.Add(button);
        }

        private static RoundedButton CreateButton(string text, Color backColor)
        {
            RoundedButton button = new RoundedButton();
            button.Text = text;
            button.BackColor = backColor;
            button.ForeColor = Color.FromArgb(249, 250, 251);
            button.Font = new Font("Segoe UI", 10F);
            button.CornerRadius = 8;
            button.HoverBackColor = Color.FromArgb(55, 65, 81);
            button.PressedBackColor = Color.FromArgb(29, 78, 216);
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            return button;
        }

        private void SetActiveNavigation(string key)
        {
            foreach (KeyValuePair<string, RoundedButton> item in _navButtons)
            {
                bool selected = string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase);
                item.Value.BackColor = selected
                    ? Color.FromArgb(37, 99, 235)
                    : Color.FromArgb(31, 41, 55);
                item.Value.HoverBackColor = selected
                    ? Color.FromArgb(29, 78, 216)
                    : Color.FromArgb(55, 65, 81);
                item.Value.Invalidate();
            }

            bool settingsSelected = string.Equals(key, "settings", StringComparison.OrdinalIgnoreCase);
            _settingsButton.BackColor = settingsSelected
                ? Color.FromArgb(37, 99, 235)
                : Color.FromArgb(31, 41, 55);
            _settingsButton.Invalidate();
        }

        private void ShowPage(string key)
        {
            Form page = CreatePage(key);
            if (page == null) return;

            if (_currentPage != null)
            {
                _content.Controls.Remove(_currentPage);
                _currentPage.Dispose();
                _currentPage = null;
            }

            PreparePageForHosting(page);
            WirePageNavigation(page);

            _currentPage = page;
            _content.Controls.Add(page);
            page.Show();
            page.BringToFront();

            if (key == "task-details" || key == "add-edit-task")
                SetActiveNavigation("tasks");
            else
                SetActiveNavigation(key);
        }

        private static Form CreatePage(string key)
        {
            switch (key)
            {
                case "dashboard": return new FrmDashboard();
                case "tasks": return new FrmTasks();
                case "calendar": return new FrmCalendar();
                case "reminders": return new FrmReminders();
                case "profile": return new FrmProfile();
                case "settings": return new FrmSettings();
                case "task-details": return new FrmTaskDetails();
                case "add-edit-task": return new FrmAddEditTask();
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
            if (mainPanel != null) mainPanel.Dock = DockStyle.Fill;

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
            WireButton(page, "btnViewDetails", delegate { ShowPage("task-details"); });
            WireButton(page, "btnViewDetails1", delegate { ShowPage("task-details"); });
            WireButton(page, "btnViewDetails2", delegate { ShowPage("task-details"); });
            WireButton(page, "btnEditTask", delegate { ShowPage("add-edit-task"); });
            WireButton(page, "btnEditTaskFooter", delegate { ShowPage("add-edit-task"); });
            WireButton(page, "btnBackToTasks", delegate { ShowPage("tasks"); });
            WireButton(page, "btnCancel", delegate { ShowPage("tasks"); });
        }

        private void WireButton(Form page, string name, EventHandler handler)
        {
            Button button = FindControl(page, name) as Button;
            if (button != null) button.Click += handler;
        }

        private static Control FindControl(Control parent, string name)
        {
            if (parent == null) return null;
            Control[] matches = parent.Controls.Find(name, true);
            return matches.Length == 0 ? null : matches[0];
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_currentPage != null)
            {
                _content.Controls.Remove(_currentPage);
                _currentPage.Dispose();
                _currentPage = null;
            }
            base.OnFormClosed(e);
        }
    }
}