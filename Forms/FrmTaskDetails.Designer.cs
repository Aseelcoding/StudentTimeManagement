namespace StudentTimeManagement.Forms
{
    partial class FrmTaskDetails
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // =================================================================
            //  Sidebar
            // =================================================================
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.pnlNav = new System.Windows.Forms.Panel();
            this.tlpNav = new System.Windows.Forms.TableLayoutPanel();
            this.btnDashboard = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnTasks = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnCalendar = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnReminders = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnProfile = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnLogout = new StudentTimeManagement.Forms.UI.RoundedButton();

            // =================================================================
            //  Main container
            // =================================================================
            this.pnlMain = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();

            // Top bar
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.tlpTopBar = new System.Windows.Forms.TableLayoutPanel();
            this.tlpUserInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblCurrentDate = new System.Windows.Forms.Label();
            this.btnSettings = new StudentTimeManagement.Forms.UI.RoundedButton();

            // Page header
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.tlpHeaderText = new System.Windows.Forms.TableLayoutPanel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.tlpHeaderButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnBackToTasks = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnEditTask = new StudentTimeManagement.Forms.UI.RoundedButton();

            // Content
            this.flpSections = new System.Windows.Forms.FlowLayoutPanel();

            // --- Task Overview ---
            this.pnlTaskOverview = new System.Windows.Forms.Panel();
            this.tlpOverviewContent = new System.Windows.Forms.TableLayoutPanel();
            this.lblTaskTitle = new System.Windows.Forms.Label();
            this.tlpBadgeCaptions = new System.Windows.Forms.TableLayoutPanel();
            this.lblCategoryCaption = new System.Windows.Forms.Label();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.lblPriorityCaption = new System.Windows.Forms.Label();
            this.tlpBadges = new System.Windows.Forms.TableLayoutPanel();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblTaskStatus = new System.Windows.Forms.Label();
            this.lblTaskPriority = new System.Windows.Forms.Label();
            this.tlpDeadlines = new System.Windows.Forms.TableLayoutPanel();
            this.lblDeadline = new System.Windows.Forms.Label();
            this.lblDeadlineTime = new System.Windows.Forms.Label();
            this.tlpProgressHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblProgress = new System.Windows.Forms.Label();
            this.lblProgressText = new System.Windows.Forms.Label();
            this.prgTaskProgress = new StudentTimeManagement.Forms.UI.RoundedProgressBar();

            // --- Description ---
            this.pnlDescription = new System.Windows.Forms.Panel();
            this.tlpDescriptionContent = new System.Windows.Forms.TableLayoutPanel();
            this.lblDescriptionTitle = new System.Windows.Forms.Label();
            this.lblTaskDescription = new System.Windows.Forms.Label();

            // --- Subtasks ---
            this.pnlSubtasks = new System.Windows.Forms.Panel();
            this.tlpSubtasksContent = new System.Windows.Forms.TableLayoutPanel();
            this.lblSubtasksTitle = new System.Windows.Forms.Label();
            this.lblSubtasksSubtitle = new System.Windows.Forms.Label();
            this.flpSubtasks = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlSubtask1 = new System.Windows.Forms.Panel();
            this.tlpSubtask1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblSubtaskCheck1 = new System.Windows.Forms.Label();
            this.lblSubtask1 = new System.Windows.Forms.Label();
            this.lblSubtaskStatus1 = new System.Windows.Forms.Label();
            this.pnlSubtask2 = new System.Windows.Forms.Panel();
            this.tlpSubtask2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblSubtaskCheck2 = new System.Windows.Forms.Label();
            this.lblSubtask2 = new System.Windows.Forms.Label();
            this.lblSubtaskStatus2 = new System.Windows.Forms.Label();
            this.pnlSubtask3 = new System.Windows.Forms.Panel();
            this.tlpSubtask3 = new System.Windows.Forms.TableLayoutPanel();
            this.lblSubtaskCheck3 = new System.Windows.Forms.Label();
            this.lblSubtask3 = new System.Windows.Forms.Label();
            this.lblSubtaskStatus3 = new System.Windows.Forms.Label();

            // --- Scheduling ---
            this.pnlScheduling = new System.Windows.Forms.Panel();
            this.tlpSchedulingContent = new System.Windows.Forms.TableLayoutPanel();
            this.lblSchedulingTitle = new System.Windows.Forms.Label();
            this.tlpSchedulingRow1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblSchedulingDeadline = new System.Windows.Forms.Label();
            this.lblSchedulingDeadlineTime = new System.Windows.Forms.Label();
            this.tlpSchedulingRow2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblCreatedDate = new System.Windows.Forms.Label();
            this.lblLastUpdated = new System.Windows.Forms.Label();

            // --- Reminders ---
            this.pnlReminders = new System.Windows.Forms.Panel();
            this.tlpRemindersContent = new System.Windows.Forms.TableLayoutPanel();
            this.lblRemindersTitle = new System.Windows.Forms.Label();
            this.flpReminders = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlReminder1 = new System.Windows.Forms.Panel();
            this.tlpReminder1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblReminderIcon1 = new System.Windows.Forms.Label();
            this.lblReminder1 = new System.Windows.Forms.Label();
            this.lblReminderStatus1 = new System.Windows.Forms.Label();
            this.pnlReminder2 = new System.Windows.Forms.Panel();
            this.tlpReminder2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblReminderIcon2 = new System.Windows.Forms.Label();
            this.lblReminder2 = new System.Windows.Forms.Label();
            this.lblReminderStatus2 = new System.Windows.Forms.Label();

            // Footer
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.btnEditTaskFooter = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnDeleteTask = new StudentTimeManagement.Forms.UI.RoundedButton();

            this.pnlSidebar.SuspendLayout();
            this.pnlNav.SuspendLayout();
            this.tlpNav.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.tlpTopBar.SuspendLayout();
            this.tlpUserInfo.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.tlpHeaderText.SuspendLayout();
            this.tlpHeaderButtons.SuspendLayout();
            this.flpSections.SuspendLayout();
            this.pnlTaskOverview.SuspendLayout();
            this.tlpOverviewContent.SuspendLayout();
            this.tlpBadgeCaptions.SuspendLayout();
            this.tlpBadges.SuspendLayout();
            this.tlpDeadlines.SuspendLayout();
            this.tlpProgressHeader.SuspendLayout();
            this.pnlDescription.SuspendLayout();
            this.tlpDescriptionContent.SuspendLayout();
            this.pnlSubtasks.SuspendLayout();
            this.tlpSubtasksContent.SuspendLayout();
            this.flpSubtasks.SuspendLayout();
            this.pnlSubtask1.SuspendLayout();
            this.tlpSubtask1.SuspendLayout();
            this.pnlSubtask2.SuspendLayout();
            this.tlpSubtask2.SuspendLayout();
            this.pnlSubtask3.SuspendLayout();
            this.tlpSubtask3.SuspendLayout();
            this.pnlScheduling.SuspendLayout();
            this.tlpSchedulingContent.SuspendLayout();
            this.tlpSchedulingRow1.SuspendLayout();
            this.tlpSchedulingRow2.SuspendLayout();
            this.pnlReminders.SuspendLayout();
            this.tlpRemindersContent.SuspendLayout();
            this.flpReminders.SuspendLayout();
            this.pnlReminder1.SuspendLayout();
            this.tlpReminder1.SuspendLayout();
            this.pnlReminder2.SuspendLayout();
            this.tlpReminder2.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.SuspendLayout();

            // =================================================================
            //  SIDEBAR
            // =================================================================
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlSidebar.Controls.Add(this.pnlNav);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(12, 16, 12, 16);
            this.pnlSidebar.Size = new System.Drawing.Size(230, 850);
            this.pnlSidebar.TabIndex = 0;

            this.lblAppName.AutoSize = false;
            this.lblAppName.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblAppName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblAppName.Location = new System.Drawing.Point(12, 16);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblAppName.Size = new System.Drawing.Size(206, 60);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "Student Time";
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.pnlNav.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlNav.Controls.Add(this.tlpNav);
            this.pnlNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNav.Location = new System.Drawing.Point(12, 76);
            this.pnlNav.Name = "pnlNav";
            this.pnlNav.Size = new System.Drawing.Size(206, 702);
            this.pnlNav.TabIndex = 1;

            this.tlpNav.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpNav.ColumnCount = 1;
            this.tlpNav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNav.Controls.Add(this.btnDashboard, 0, 0);
            this.tlpNav.Controls.Add(this.btnTasks, 0, 1);
            this.tlpNav.Controls.Add(this.btnCalendar, 0, 2);
            this.tlpNav.Controls.Add(this.btnReminders, 0, 3);
            this.tlpNav.Controls.Add(this.btnProfile, 0, 4);
            this.tlpNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpNav.Location = new System.Drawing.Point(0, 0);
            this.tlpNav.Name = "tlpNav";
            this.tlpNav.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpNav.RowCount = 5;
            this.tlpNav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpNav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpNav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpNav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpNav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpNav.Size = new System.Drawing.Size(206, 242);
            this.tlpNav.TabIndex = 0;

            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnDashboard.CornerRadius = 8;
            this.btnDashboard.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnDashboard.HoverBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnDashboard.Location = new System.Drawing.Point(0, 12);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.PressedBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnDashboard.Size = new System.Drawing.Size(206, 40);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;

            this.btnTasks.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTasks.CornerRadius = 8;
            this.btnTasks.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTasks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTasks.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnTasks.HoverBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnTasks.Location = new System.Drawing.Point(0, 58);
            this.btnTasks.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnTasks.Name = "btnTasks";
            this.btnTasks.PressedBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnTasks.Size = new System.Drawing.Size(206, 40);
            this.btnTasks.TabIndex = 1;
            this.btnTasks.Text = "My Tasks";
            this.btnTasks.UseVisualStyleBackColor = false;

            this.btnCalendar.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnCalendar.CornerRadius = 8;
            this.btnCalendar.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCalendar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalendar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCalendar.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnCalendar.HoverBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnCalendar.Location = new System.Drawing.Point(0, 104);
            this.btnCalendar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnCalendar.Name = "btnCalendar";
            this.btnCalendar.PressedBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnCalendar.Size = new System.Drawing.Size(206, 40);
            this.btnCalendar.TabIndex = 2;
            this.btnCalendar.Text = "Calendar";
            this.btnCalendar.UseVisualStyleBackColor = false;

            this.btnReminders.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnReminders.CornerRadius = 8;
            this.btnReminders.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReminders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReminders.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReminders.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnReminders.HoverBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnReminders.Location = new System.Drawing.Point(0, 150);
            this.btnReminders.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnReminders.Name = "btnReminders";
            this.btnReminders.PressedBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnReminders.Size = new System.Drawing.Size(206, 40);
            this.btnReminders.TabIndex = 3;
            this.btnReminders.Text = "Reminders";
            this.btnReminders.UseVisualStyleBackColor = false;

            this.btnProfile.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnProfile.CornerRadius = 8;
            this.btnProfile.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnProfile.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnProfile.HoverBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnProfile.Location = new System.Drawing.Point(0, 196);
            this.btnProfile.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.PressedBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnProfile.Size = new System.Drawing.Size(206, 40);
            this.btnProfile.TabIndex = 4;
            this.btnProfile.Text = "My Profile";
            this.btnProfile.UseVisualStyleBackColor = false;

            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnLogout.CornerRadius = 8;
            this.btnLogout.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnLogout.HoverBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnLogout.Location = new System.Drawing.Point(12, 794);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.PressedBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnLogout.Size = new System.Drawing.Size(206, 40);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;

            // =================================================================
            //  MAIN
            // =================================================================
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlMain.Controls.Add(this.tlpMain);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(230, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(970, 850);
            this.pnlMain.TabIndex = 1;

            this.tlpMain.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.pnlTopBar, 0, 0);
            this.tlpMain.Controls.Add(this.pnlHeader, 0, 1);
            this.tlpMain.Controls.Add(this.flpSections, 0, 2);
            this.tlpMain.Controls.Add(this.pnlFooter, 0, 3);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.tlpMain.RowCount = 4;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tlpMain.Size = new System.Drawing.Size(970, 850);
            this.tlpMain.TabIndex = 0;

            // =================================================================
            //  TOP BAR
            // =================================================================
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlTopBar.Controls.Add(this.tlpTopBar);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopBar.Location = new System.Drawing.Point(24, 20);
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(922, 54);
            this.pnlTopBar.TabIndex = 0;

            this.tlpTopBar.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpTopBar.ColumnCount = 2;
            this.tlpTopBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTopBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpTopBar.Controls.Add(this.tlpUserInfo, 0, 0);
            this.tlpTopBar.Controls.Add(this.btnSettings, 1, 0);
            this.tlpTopBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTopBar.Location = new System.Drawing.Point(0, 0);
            this.tlpTopBar.Name = "tlpTopBar";
            this.tlpTopBar.RowCount = 1;
            this.tlpTopBar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTopBar.Size = new System.Drawing.Size(922, 54);
            this.tlpTopBar.TabIndex = 0;

            this.tlpUserInfo.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpUserInfo.ColumnCount = 1;
            this.tlpUserInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpUserInfo.Controls.Add(this.lblUserName, 0, 0);
            this.tlpUserInfo.Controls.Add(this.lblCurrentDate, 0, 1);
            this.tlpUserInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpUserInfo.Location = new System.Drawing.Point(0, 0);
            this.tlpUserInfo.Margin = new System.Windows.Forms.Padding(0);
            this.tlpUserInfo.Name = "tlpUserInfo";
            this.tlpUserInfo.RowCount = 2;
            this.tlpUserInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpUserInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpUserInfo.Size = new System.Drawing.Size(812, 54);
            this.tlpUserInfo.TabIndex = 0;

            this.lblUserName.AutoSize = false;
            this.lblUserName.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblUserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblUserName.Location = new System.Drawing.Point(0, 0);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(812, 27);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Welcome, Student";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblCurrentDate.AutoSize = false;
            this.lblCurrentDate.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblCurrentDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCurrentDate.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblCurrentDate.Location = new System.Drawing.Point(0, 27);
            this.lblCurrentDate.Margin = new System.Windows.Forms.Padding(0);
            this.lblCurrentDate.Name = "lblCurrentDate";
            this.lblCurrentDate.Size = new System.Drawing.Size(812, 27);
            this.lblCurrentDate.TabIndex = 1;
            this.lblCurrentDate.Text = "Monday, December 14, 2026";
            this.lblCurrentDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnSettings.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnSettings.CornerRadius = 8;
            this.btnSettings.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnSettings.HoverBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnSettings.Location = new System.Drawing.Point(826, 10);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(0);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.PressedBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnSettings.Size = new System.Drawing.Size(96, 34);
            this.btnSettings.TabIndex = 1;
            this.btnSettings.Text = "Settings";
            this.btnSettings.UseVisualStyleBackColor = false;

            // =================================================================
            //  PAGE HEADER
            // =================================================================
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(24, 82);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(922, 74);
            this.pnlHeader.TabIndex = 1;

            this.tlpHeader.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpHeader.ColumnCount = 2;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.tlpHeader.Controls.Add(this.tlpHeaderText, 0, 0);
            this.tlpHeader.Controls.Add(this.tlpHeaderButtons, 1, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(922, 74);
            this.tlpHeader.TabIndex = 0;

            this.tlpHeaderText.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpHeaderText.ColumnCount = 1;
            this.tlpHeaderText.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderText.Controls.Add(this.lblPageTitle, 0, 0);
            this.tlpHeaderText.Controls.Add(this.lblPageSubtitle, 0, 1);
            this.tlpHeaderText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeaderText.Location = new System.Drawing.Point(0, 0);
            this.tlpHeaderText.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeaderText.Name = "tlpHeaderText";
            this.tlpHeaderText.RowCount = 2;
            this.tlpHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderText.Size = new System.Drawing.Size(642, 74);
            this.tlpHeaderText.TabIndex = 0;

            this.lblPageTitle.AutoSize = false;
            this.lblPageTitle.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblPageTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(642, 42);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Task Details";
            this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblPageSubtitle.AutoSize = false;
            this.lblPageSubtitle.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblPageSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblPageSubtitle.Location = new System.Drawing.Point(0, 42);
            this.lblPageSubtitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(642, 32);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "View and review all information about your task.";
            this.lblPageSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tlpHeaderButtons.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpHeaderButtons.ColumnCount = 2;
            this.tlpHeaderButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHeaderButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHeaderButtons.Controls.Add(this.btnBackToTasks, 0, 0);
            this.tlpHeaderButtons.Controls.Add(this.btnEditTask, 1, 0);
            this.tlpHeaderButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeaderButtons.Location = new System.Drawing.Point(642, 0);
            this.tlpHeaderButtons.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeaderButtons.Name = "tlpHeaderButtons";
            this.tlpHeaderButtons.RowCount = 1;
            this.tlpHeaderButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderButtons.Size = new System.Drawing.Size(280, 74);
            this.tlpHeaderButtons.TabIndex = 1;

            this.btnBackToTasks.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnBackToTasks.BackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnBackToTasks.CornerRadius = 8;
            this.btnBackToTasks.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnBackToTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToTasks.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnBackToTasks.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnBackToTasks.HoverBackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnBackToTasks.Location = new System.Drawing.Point(4, 17);
            this.btnBackToTasks.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnBackToTasks.Name = "btnBackToTasks";
            this.btnBackToTasks.PressedBackColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.btnBackToTasks.Size = new System.Drawing.Size(128, 40);
            this.btnBackToTasks.TabIndex = 0;
            this.btnBackToTasks.Text = "Back to Tasks";
            this.btnBackToTasks.UseVisualStyleBackColor = false;

            this.btnEditTask.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnEditTask.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnEditTask.CornerRadius = 8;
            this.btnEditTask.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnEditTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditTask.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEditTask.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnEditTask.HoverBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnEditTask.Location = new System.Drawing.Point(148, 17);
            this.btnEditTask.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnEditTask.Name = "btnEditTask";
            this.btnEditTask.PressedBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnEditTask.Size = new System.Drawing.Size(128, 40);
            this.btnEditTask.TabIndex = 1;
            this.btnEditTask.Text = "Edit Task";
            this.btnEditTask.UseVisualStyleBackColor = false;

            // =================================================================
            //  CONTENT (scrollable)
            // =================================================================
            this.flpSections.AutoScroll = true;
            this.flpSections.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.flpSections.Controls.Add(this.pnlTaskOverview);
            this.flpSections.Controls.Add(this.pnlDescription);
            this.flpSections.Controls.Add(this.pnlSubtasks);
            this.flpSections.Controls.Add(this.pnlScheduling);
            this.flpSections.Controls.Add(this.pnlReminders);
            this.flpSections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSections.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpSections.Location = new System.Drawing.Point(24, 168);
            this.flpSections.Name = "flpSections";
            this.flpSections.Padding = new System.Windows.Forms.Padding(0);
            this.flpSections.Size = new System.Drawing.Size(922, 592);
            this.flpSections.TabIndex = 2;
            this.flpSections.WrapContents = false;

            // ---------- TASK OVERVIEW ----------
            this.pnlTaskOverview.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlTaskOverview.Controls.Add(this.tlpOverviewContent);
            this.pnlTaskOverview.Location = new System.Drawing.Point(0, 0);
            this.pnlTaskOverview.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlTaskOverview.Name = "pnlTaskOverview";
            this.pnlTaskOverview.Size = new System.Drawing.Size(900, 220);
            this.pnlTaskOverview.TabIndex = 0;
            this.pnlTaskOverview.Paint += new System.Windows.Forms.PaintEventHandler(this.SectionPanel_Paint);
            this.pnlTaskOverview.SizeChanged += new System.EventHandler(this.SectionPanel_SizeChanged);

            this.tlpOverviewContent.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpOverviewContent.ColumnCount = 1;
            this.tlpOverviewContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOverviewContent.Controls.Add(this.lblTaskTitle, 0, 0);
            this.tlpOverviewContent.Controls.Add(this.tlpBadgeCaptions, 0, 1);
            this.tlpOverviewContent.Controls.Add(this.tlpBadges, 0, 2);
            this.tlpOverviewContent.Controls.Add(this.tlpDeadlines, 0, 3);
            this.tlpOverviewContent.Controls.Add(this.tlpProgressHeader, 0, 4);
            this.tlpOverviewContent.Controls.Add(this.prgTaskProgress, 0, 5);
            this.tlpOverviewContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOverviewContent.Location = new System.Drawing.Point(0, 0);
            this.tlpOverviewContent.Name = "tlpOverviewContent";
            this.tlpOverviewContent.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.tlpOverviewContent.RowCount = 6;
            this.tlpOverviewContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpOverviewContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tlpOverviewContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpOverviewContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpOverviewContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpOverviewContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tlpOverviewContent.Size = new System.Drawing.Size(900, 220);
            this.tlpOverviewContent.TabIndex = 0;

            this.lblTaskTitle.AutoSize = false;
            this.lblTaskTitle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTaskTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaskTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTaskTitle.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblTaskTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTaskTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblTaskTitle.Name = "lblTaskTitle";
            this.lblTaskTitle.Size = new System.Drawing.Size(860, 48);
            this.lblTaskTitle.TabIndex = 0;
            this.lblTaskTitle.Text = "Complete Database Assignment";
            this.lblTaskTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tlpBadgeCaptions.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpBadgeCaptions.ColumnCount = 3;
            this.tlpBadgeCaptions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpBadgeCaptions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpBadgeCaptions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpBadgeCaptions.Controls.Add(this.lblCategoryCaption, 0, 0);
            this.tlpBadgeCaptions.Controls.Add(this.lblStatusCaption, 1, 0);
            this.tlpBadgeCaptions.Controls.Add(this.lblPriorityCaption, 2, 0);
            this.tlpBadgeCaptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBadgeCaptions.Location = new System.Drawing.Point(20, 64);
            this.tlpBadgeCaptions.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBadgeCaptions.Name = "tlpBadgeCaptions";
            this.tlpBadgeCaptions.RowCount = 1;
            this.tlpBadgeCaptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBadgeCaptions.Size = new System.Drawing.Size(860, 18);
            this.tlpBadgeCaptions.TabIndex = 1;

            this.lblCategoryCaption.AutoSize = false;
            this.lblCategoryCaption.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblCategoryCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCategoryCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCategoryCaption.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblCategoryCaption.Location = new System.Drawing.Point(0, 0);
            this.lblCategoryCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblCategoryCaption.Name = "lblCategoryCaption";
            this.lblCategoryCaption.Size = new System.Drawing.Size(283, 18);
            this.lblCategoryCaption.TabIndex = 0;
            this.lblCategoryCaption.Text = "CATEGORY";
            this.lblCategoryCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblStatusCaption.AutoSize = false;
            this.lblStatusCaption.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblStatusCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStatusCaption.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblStatusCaption.Location = new System.Drawing.Point(283, 0);
            this.lblStatusCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.Size = new System.Drawing.Size(283, 18);
            this.lblStatusCaption.TabIndex = 1;
            this.lblStatusCaption.Text = "STATUS";
            this.lblStatusCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblPriorityCaption.AutoSize = false;
            this.lblPriorityCaption.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblPriorityCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPriorityCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblPriorityCaption.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblPriorityCaption.Location = new System.Drawing.Point(566, 0);
            this.lblPriorityCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblPriorityCaption.Name = "lblPriorityCaption";
            this.lblPriorityCaption.Size = new System.Drawing.Size(294, 18);
            this.lblPriorityCaption.TabIndex = 2;
            this.lblPriorityCaption.Text = "PRIORITY";
            this.lblPriorityCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tlpBadges.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpBadges.ColumnCount = 3;
            this.tlpBadges.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpBadges.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpBadges.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpBadges.Controls.Add(this.lblCategory, 0, 0);
            this.tlpBadges.Controls.Add(this.lblTaskStatus, 1, 0);
            this.tlpBadges.Controls.Add(this.lblTaskPriority, 2, 0);
            this.tlpBadges.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBadges.Location = new System.Drawing.Point(20, 82);
            this.tlpBadges.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBadges.Name = "tlpBadges";
            this.tlpBadges.RowCount = 1;
            this.tlpBadges.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBadges.Size = new System.Drawing.Size(860, 36);
            this.tlpBadges.TabIndex = 2;

            this.lblCategory.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCategory.AutoSize = true;
            this.lblCategory.BackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblCategory.Location = new System.Drawing.Point(0, 8);
            this.lblCategory.Margin = new System.Windows.Forms.Padding(0);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.lblCategory.TabIndex = 0;
            this.lblCategory.Text = "Academic";

            this.lblTaskStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTaskStatus.AutoSize = true;
            this.lblTaskStatus.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTaskStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTaskStatus.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblTaskStatus.Location = new System.Drawing.Point(283, 8);
            this.lblTaskStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblTaskStatus.Name = "lblTaskStatus";
            this.lblTaskStatus.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.lblTaskStatus.TabIndex = 1;
            this.lblTaskStatus.Text = "In Progress";

            this.lblTaskPriority.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTaskPriority.AutoSize = true;
            this.lblTaskPriority.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.lblTaskPriority.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTaskPriority.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblTaskPriority.Location = new System.Drawing.Point(566, 8);
            this.lblTaskPriority.Margin = new System.Windows.Forms.Padding(0);
            this.lblTaskPriority.Name = "lblTaskPriority";
            this.lblTaskPriority.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.lblTaskPriority.TabIndex = 2;
            this.lblTaskPriority.Text = "High";

            this.tlpDeadlines.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpDeadlines.ColumnCount = 2;
            this.tlpDeadlines.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDeadlines.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDeadlines.Controls.Add(this.lblDeadline, 0, 0);
            this.tlpDeadlines.Controls.Add(this.lblDeadlineTime, 1, 0);
            this.tlpDeadlines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDeadlines.Location = new System.Drawing.Point(20, 118);
            this.tlpDeadlines.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDeadlines.Name = "tlpDeadlines";
            this.tlpDeadlines.RowCount = 1;
            this.tlpDeadlines.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDeadlines.Size = new System.Drawing.Size(860, 26);
            this.tlpDeadlines.TabIndex = 3;

            this.lblDeadline.AutoSize = false;
            this.lblDeadline.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblDeadline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDeadline.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDeadline.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblDeadline.Location = new System.Drawing.Point(0, 0);
            this.lblDeadline.Margin = new System.Windows.Forms.Padding(0);
            this.lblDeadline.Name = "lblDeadline";
            this.lblDeadline.Size = new System.Drawing.Size(430, 26);
            this.lblDeadline.TabIndex = 0;
            this.lblDeadline.Text = "Deadline: December 15, 2026";
            this.lblDeadline.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblDeadlineTime.AutoSize = false;
            this.lblDeadlineTime.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblDeadlineTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDeadlineTime.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDeadlineTime.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblDeadlineTime.Location = new System.Drawing.Point(430, 0);
            this.lblDeadlineTime.Margin = new System.Windows.Forms.Padding(0);
            this.lblDeadlineTime.Name = "lblDeadlineTime";
            this.lblDeadlineTime.Size = new System.Drawing.Size(430, 26);
            this.lblDeadlineTime.TabIndex = 1;
            this.lblDeadlineTime.Text = "Deadline Time: 11:59 PM";
            this.lblDeadlineTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tlpProgressHeader.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpProgressHeader.ColumnCount = 2;
            this.tlpProgressHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpProgressHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpProgressHeader.Controls.Add(this.lblProgress, 0, 0);
            this.tlpProgressHeader.Controls.Add(this.lblProgressText, 1, 0);
            this.tlpProgressHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpProgressHeader.Location = new System.Drawing.Point(20, 144);
            this.tlpProgressHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tlpProgressHeader.Name = "tlpProgressHeader";
            this.tlpProgressHeader.RowCount = 1;
            this.tlpProgressHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpProgressHeader.Size = new System.Drawing.Size(860, 24);
            this.tlpProgressHeader.TabIndex = 4;

            this.lblProgress.AutoSize = false;
            this.lblProgress.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblProgress.Location = new System.Drawing.Point(0, 0);
            this.lblProgress.Margin = new System.Windows.Forms.Padding(0);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(344, 24);
            this.lblProgress.TabIndex = 0;
            this.lblProgress.Text = "Progress";
            this.lblProgress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblProgressText.AutoSize = false;
            this.lblProgressText.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblProgressText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProgressText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblProgressText.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblProgressText.Location = new System.Drawing.Point(344, 0);
            this.lblProgressText.Margin = new System.Windows.Forms.Padding(0);
            this.lblProgressText.Name = "lblProgressText";
            this.lblProgressText.Size = new System.Drawing.Size(516, 24);
            this.lblProgressText.TabIndex = 1;
            this.lblProgressText.Text = "2 of 3 subtasks completed";
            this.lblProgressText.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.prgTaskProgress.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.prgTaskProgress.BarColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.prgTaskProgress.CornerRadius = 6;
            this.prgTaskProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgTaskProgress.Location = new System.Drawing.Point(20, 168);
            this.prgTaskProgress.Maximum = 100;
            this.prgTaskProgress.Name = "prgTaskProgress";
            this.prgTaskProgress.Size = new System.Drawing.Size(860, 16);
            this.prgTaskProgress.TabIndex = 5;
            this.prgTaskProgress.TrackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.prgTaskProgress.Value = 67;

            // ---------- DESCRIPTION ----------
            this.pnlDescription.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlDescription.Controls.Add(this.tlpDescriptionContent);
            this.pnlDescription.Location = new System.Drawing.Point(0, 232);
            this.pnlDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlDescription.Name = "pnlDescription";
            this.pnlDescription.Size = new System.Drawing.Size(900, 140);
            this.pnlDescription.TabIndex = 1;
            this.pnlDescription.Paint += new System.Windows.Forms.PaintEventHandler(this.SectionPanel_Paint);
            this.pnlDescription.SizeChanged += new System.EventHandler(this.SectionPanel_SizeChanged);

            this.tlpDescriptionContent.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpDescriptionContent.ColumnCount = 1;
            this.tlpDescriptionContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDescriptionContent.Controls.Add(this.lblDescriptionTitle, 0, 0);
            this.tlpDescriptionContent.Controls.Add(this.lblTaskDescription, 0, 1);
            this.tlpDescriptionContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDescriptionContent.Location = new System.Drawing.Point(0, 0);
            this.tlpDescriptionContent.Name = "tlpDescriptionContent";
            this.tlpDescriptionContent.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.tlpDescriptionContent.RowCount = 2;
            this.tlpDescriptionContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpDescriptionContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDescriptionContent.Size = new System.Drawing.Size(900, 140);
            this.tlpDescriptionContent.TabIndex = 0;

            this.lblDescriptionTitle.AutoSize = false;
            this.lblDescriptionTitle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblDescriptionTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescriptionTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDescriptionTitle.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblDescriptionTitle.Location = new System.Drawing.Point(20, 16);
            this.lblDescriptionTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblDescriptionTitle.Name = "lblDescriptionTitle";
            this.lblDescriptionTitle.Size = new System.Drawing.Size(860, 30);
            this.lblDescriptionTitle.TabIndex = 0;
            this.lblDescriptionTitle.Text = "Description";
            this.lblDescriptionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblTaskDescription.AutoSize = false;
            this.lblTaskDescription.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTaskDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaskDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTaskDescription.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblTaskDescription.Location = new System.Drawing.Point(20, 46);
            this.lblTaskDescription.Margin = new System.Windows.Forms.Padding(0);
            this.lblTaskDescription.Name = "lblTaskDescription";
            this.lblTaskDescription.Size = new System.Drawing.Size(860, 78);
            this.lblTaskDescription.TabIndex = 1;
            this.lblTaskDescription.Text = "Complete the database assignment by designing the required database structure, writing SQL queries, and preparing the final submission.";
            this.lblTaskDescription.TextAlign = System.Drawing.ContentAlignment.TopLeft;

            // ---------- SUBTASKS ----------
            this.pnlSubtasks.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlSubtasks.Controls.Add(this.tlpSubtasksContent);
            this.pnlSubtasks.Location = new System.Drawing.Point(0, 384);
            this.pnlSubtasks.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlSubtasks.Name = "pnlSubtasks";
            this.pnlSubtasks.Size = new System.Drawing.Size(900, 240);
            this.pnlSubtasks.TabIndex = 2;
            this.pnlSubtasks.Paint += new System.Windows.Forms.PaintEventHandler(this.SectionPanel_Paint);
            this.pnlSubtasks.SizeChanged += new System.EventHandler(this.SectionPanel_SizeChanged);

            this.tlpSubtasksContent.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpSubtasksContent.ColumnCount = 1;
            this.tlpSubtasksContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubtasksContent.Controls.Add(this.lblSubtasksTitle, 0, 0);
            this.tlpSubtasksContent.Controls.Add(this.lblSubtasksSubtitle, 0, 1);
            this.tlpSubtasksContent.Controls.Add(this.flpSubtasks, 0, 2);
            this.tlpSubtasksContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSubtasksContent.Location = new System.Drawing.Point(0, 0);
            this.tlpSubtasksContent.Name = "tlpSubtasksContent";
            this.tlpSubtasksContent.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.tlpSubtasksContent.RowCount = 3;
            this.tlpSubtasksContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpSubtasksContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpSubtasksContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubtasksContent.Size = new System.Drawing.Size(900, 240);
            this.tlpSubtasksContent.TabIndex = 0;

            this.lblSubtasksTitle.AutoSize = false;
            this.lblSubtasksTitle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblSubtasksTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtasksTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSubtasksTitle.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblSubtasksTitle.Location = new System.Drawing.Point(20, 16);
            this.lblSubtasksTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtasksTitle.Name = "lblSubtasksTitle";
            this.lblSubtasksTitle.Size = new System.Drawing.Size(860, 28);
            this.lblSubtasksTitle.TabIndex = 0;
            this.lblSubtasksTitle.Text = "Subtasks";
            this.lblSubtasksTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSubtasksSubtitle.AutoSize = false;
            this.lblSubtasksSubtitle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblSubtasksSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtasksSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtasksSubtitle.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblSubtasksSubtitle.Location = new System.Drawing.Point(20, 44);
            this.lblSubtasksSubtitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtasksSubtitle.Name = "lblSubtasksSubtitle";
            this.lblSubtasksSubtitle.Size = new System.Drawing.Size(860, 22);
            this.lblSubtasksSubtitle.TabIndex = 1;
            this.lblSubtasksSubtitle.Text = "Track the progress of individual steps.";
            this.lblSubtasksSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.flpSubtasks.AutoScroll = true;
            this.flpSubtasks.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.flpSubtasks.Controls.Add(this.pnlSubtask1);
            this.flpSubtasks.Controls.Add(this.pnlSubtask2);
            this.flpSubtasks.Controls.Add(this.pnlSubtask3);
            this.flpSubtasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSubtasks.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpSubtasks.Location = new System.Drawing.Point(20, 66);
            this.flpSubtasks.Margin = new System.Windows.Forms.Padding(0);
            this.flpSubtasks.Name = "flpSubtasks";
            this.flpSubtasks.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flpSubtasks.Size = new System.Drawing.Size(860, 158);
            this.flpSubtasks.TabIndex = 2;
            this.flpSubtasks.WrapContents = false;

            this.pnlSubtask1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlSubtask1.Controls.Add(this.tlpSubtask1);
            this.pnlSubtask1.Location = new System.Drawing.Point(0, 6);
            this.pnlSubtask1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlSubtask1.Name = "pnlSubtask1";
            this.pnlSubtask1.Size = new System.Drawing.Size(840, 44);
            this.pnlSubtask1.TabIndex = 0;
            this.pnlSubtask1.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            this.pnlSubtask1.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);

            this.tlpSubtask1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpSubtask1.ColumnCount = 3;
            this.tlpSubtask1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpSubtask1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubtask1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpSubtask1.Controls.Add(this.lblSubtaskCheck1, 0, 0);
            this.tlpSubtask1.Controls.Add(this.lblSubtask1, 1, 0);
            this.tlpSubtask1.Controls.Add(this.lblSubtaskStatus1, 2, 0);
            this.tlpSubtask1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSubtask1.Location = new System.Drawing.Point(0, 0);
            this.tlpSubtask1.Name = "tlpSubtask1";
            this.tlpSubtask1.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.tlpSubtask1.RowCount = 1;
            this.tlpSubtask1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubtask1.Size = new System.Drawing.Size(840, 44);
            this.tlpSubtask1.TabIndex = 0;

            this.lblSubtaskCheck1.AutoSize = false;
            this.lblSubtaskCheck1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtaskCheck1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtaskCheck1.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblSubtaskCheck1.ForeColor = System.Drawing.Color.FromArgb(34, 197, 94);
            this.lblSubtaskCheck1.Location = new System.Drawing.Point(8, 4);
            this.lblSubtaskCheck1.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtaskCheck1.Name = "lblSubtaskCheck1";
            this.lblSubtaskCheck1.Size = new System.Drawing.Size(32, 36);
            this.lblSubtaskCheck1.TabIndex = 0;
            this.lblSubtaskCheck1.Text = "\u2713";
            this.lblSubtaskCheck1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSubtask1.AutoSize = false;
            this.lblSubtask1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtask1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtask1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtask1.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblSubtask1.Location = new System.Drawing.Point(40, 4);
            this.lblSubtask1.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtask1.Name = "lblSubtask1";
            this.lblSubtask1.Size = new System.Drawing.Size(692, 36);
            this.lblSubtask1.TabIndex = 1;
            this.lblSubtask1.Text = "Review the assignment requirements";
            this.lblSubtask1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSubtaskStatus1.AutoSize = false;
            this.lblSubtaskStatus1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtaskStatus1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtaskStatus1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtaskStatus1.ForeColor = System.Drawing.Color.FromArgb(34, 197, 94);
            this.lblSubtaskStatus1.Location = new System.Drawing.Point(732, 4);
            this.lblSubtaskStatus1.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtaskStatus1.Name = "lblSubtaskStatus1";
            this.lblSubtaskStatus1.Size = new System.Drawing.Size(100, 36);
            this.lblSubtaskStatus1.TabIndex = 2;
            this.lblSubtaskStatus1.Text = "Completed";
            this.lblSubtaskStatus1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlSubtask2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlSubtask2.Controls.Add(this.tlpSubtask2);
            this.pnlSubtask2.Location = new System.Drawing.Point(0, 58);
            this.pnlSubtask2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlSubtask2.Name = "pnlSubtask2";
            this.pnlSubtask2.Size = new System.Drawing.Size(840, 44);
            this.pnlSubtask2.TabIndex = 1;
            this.pnlSubtask2.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            this.pnlSubtask2.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);

            this.tlpSubtask2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpSubtask2.ColumnCount = 3;
            this.tlpSubtask2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpSubtask2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubtask2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpSubtask2.Controls.Add(this.lblSubtaskCheck2, 0, 0);
            this.tlpSubtask2.Controls.Add(this.lblSubtask2, 1, 0);
            this.tlpSubtask2.Controls.Add(this.lblSubtaskStatus2, 2, 0);
            this.tlpSubtask2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSubtask2.Location = new System.Drawing.Point(0, 0);
            this.tlpSubtask2.Name = "tlpSubtask2";
            this.tlpSubtask2.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.tlpSubtask2.RowCount = 1;
            this.tlpSubtask2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubtask2.Size = new System.Drawing.Size(840, 44);
            this.tlpSubtask2.TabIndex = 0;

            this.lblSubtaskCheck2.AutoSize = false;
            this.lblSubtaskCheck2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtaskCheck2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtaskCheck2.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblSubtaskCheck2.ForeColor = System.Drawing.Color.FromArgb(34, 197, 94);
            this.lblSubtaskCheck2.Location = new System.Drawing.Point(8, 4);
            this.lblSubtaskCheck2.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtaskCheck2.Name = "lblSubtaskCheck2";
            this.lblSubtaskCheck2.Size = new System.Drawing.Size(32, 36);
            this.lblSubtaskCheck2.TabIndex = 0;
            this.lblSubtaskCheck2.Text = "\u2713";
            this.lblSubtaskCheck2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSubtask2.AutoSize = false;
            this.lblSubtask2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtask2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtask2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtask2.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblSubtask2.Location = new System.Drawing.Point(40, 4);
            this.lblSubtask2.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtask2.Name = "lblSubtask2";
            this.lblSubtask2.Size = new System.Drawing.Size(692, 36);
            this.lblSubtask2.TabIndex = 1;
            this.lblSubtask2.Text = "Complete the database structure";
            this.lblSubtask2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSubtaskStatus2.AutoSize = false;
            this.lblSubtaskStatus2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtaskStatus2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtaskStatus2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtaskStatus2.ForeColor = System.Drawing.Color.FromArgb(34, 197, 94);
            this.lblSubtaskStatus2.Location = new System.Drawing.Point(732, 4);
            this.lblSubtaskStatus2.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtaskStatus2.Name = "lblSubtaskStatus2";
            this.lblSubtaskStatus2.Size = new System.Drawing.Size(100, 36);
            this.lblSubtaskStatus2.TabIndex = 2;
            this.lblSubtaskStatus2.Text = "Completed";
            this.lblSubtaskStatus2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlSubtask3.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlSubtask3.Controls.Add(this.tlpSubtask3);
            this.pnlSubtask3.Location = new System.Drawing.Point(0, 110);
            this.pnlSubtask3.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlSubtask3.Name = "pnlSubtask3";
            this.pnlSubtask3.Size = new System.Drawing.Size(840, 44);
            this.pnlSubtask3.TabIndex = 2;
            this.pnlSubtask3.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            this.pnlSubtask3.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);

            this.tlpSubtask3.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpSubtask3.ColumnCount = 3;
            this.tlpSubtask3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpSubtask3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubtask3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpSubtask3.Controls.Add(this.lblSubtaskCheck3, 0, 0);
            this.tlpSubtask3.Controls.Add(this.lblSubtask3, 1, 0);
            this.tlpSubtask3.Controls.Add(this.lblSubtaskStatus3, 2, 0);
            this.tlpSubtask3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSubtask3.Location = new System.Drawing.Point(0, 0);
            this.tlpSubtask3.Name = "tlpSubtask3";
            this.tlpSubtask3.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.tlpSubtask3.RowCount = 1;
            this.tlpSubtask3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSubtask3.Size = new System.Drawing.Size(840, 44);
            this.tlpSubtask3.TabIndex = 0;

            this.lblSubtaskCheck3.AutoSize = false;
            this.lblSubtaskCheck3.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtaskCheck3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtaskCheck3.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblSubtaskCheck3.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblSubtaskCheck3.Location = new System.Drawing.Point(8, 4);
            this.lblSubtaskCheck3.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtaskCheck3.Name = "lblSubtaskCheck3";
            this.lblSubtaskCheck3.Size = new System.Drawing.Size(32, 36);
            this.lblSubtaskCheck3.TabIndex = 0;
            this.lblSubtaskCheck3.Text = "\u25CB";
            this.lblSubtaskCheck3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSubtask3.AutoSize = false;
            this.lblSubtask3.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtask3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtask3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtask3.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblSubtask3.Location = new System.Drawing.Point(40, 4);
            this.lblSubtask3.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtask3.Name = "lblSubtask3";
            this.lblSubtask3.Size = new System.Drawing.Size(692, 36);
            this.lblSubtask3.TabIndex = 1;
            this.lblSubtask3.Text = "Write SQL queries and finalize the submission";
            this.lblSubtask3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSubtaskStatus3.AutoSize = false;
            this.lblSubtaskStatus3.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblSubtaskStatus3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtaskStatus3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtaskStatus3.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblSubtaskStatus3.Location = new System.Drawing.Point(732, 4);
            this.lblSubtaskStatus3.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtaskStatus3.Name = "lblSubtaskStatus3";
            this.lblSubtaskStatus3.Size = new System.Drawing.Size(100, 36);
            this.lblSubtaskStatus3.TabIndex = 2;
            this.lblSubtaskStatus3.Text = "Pending";
            this.lblSubtaskStatus3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ---------- SCHEDULING ----------
            this.pnlScheduling.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlScheduling.Controls.Add(this.tlpSchedulingContent);
            this.pnlScheduling.Location = new System.Drawing.Point(0, 636);
            this.pnlScheduling.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlScheduling.Name = "pnlScheduling";
            this.pnlScheduling.Size = new System.Drawing.Size(900, 160);
            this.pnlScheduling.TabIndex = 3;
            this.pnlScheduling.Paint += new System.Windows.Forms.PaintEventHandler(this.SectionPanel_Paint);
            this.pnlScheduling.SizeChanged += new System.EventHandler(this.SectionPanel_SizeChanged);

            this.tlpSchedulingContent.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpSchedulingContent.ColumnCount = 1;
            this.tlpSchedulingContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSchedulingContent.Controls.Add(this.lblSchedulingTitle, 0, 0);
            this.tlpSchedulingContent.Controls.Add(this.tlpSchedulingRow1, 0, 1);
            this.tlpSchedulingContent.Controls.Add(this.tlpSchedulingRow2, 0, 2);
            this.tlpSchedulingContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSchedulingContent.Location = new System.Drawing.Point(0, 0);
            this.tlpSchedulingContent.Name = "tlpSchedulingContent";
            this.tlpSchedulingContent.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.tlpSchedulingContent.RowCount = 3;
            this.tlpSchedulingContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpSchedulingContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpSchedulingContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSchedulingContent.Size = new System.Drawing.Size(900, 160);
            this.tlpSchedulingContent.TabIndex = 0;

            this.lblSchedulingTitle.AutoSize = false;
            this.lblSchedulingTitle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblSchedulingTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSchedulingTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSchedulingTitle.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblSchedulingTitle.Location = new System.Drawing.Point(20, 16);
            this.lblSchedulingTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblSchedulingTitle.Name = "lblSchedulingTitle";
            this.lblSchedulingTitle.Size = new System.Drawing.Size(860, 30);
            this.lblSchedulingTitle.TabIndex = 0;
            this.lblSchedulingTitle.Text = "Scheduling Information";
            this.lblSchedulingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tlpSchedulingRow1.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpSchedulingRow1.ColumnCount = 2;
            this.tlpSchedulingRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSchedulingRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSchedulingRow1.Controls.Add(this.lblSchedulingDeadline, 0, 0);
            this.tlpSchedulingRow1.Controls.Add(this.lblSchedulingDeadlineTime, 1, 0);
            this.tlpSchedulingRow1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSchedulingRow1.Location = new System.Drawing.Point(20, 46);
            this.tlpSchedulingRow1.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSchedulingRow1.Name = "tlpSchedulingRow1";
            this.tlpSchedulingRow1.RowCount = 1;
            this.tlpSchedulingRow1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSchedulingRow1.Size = new System.Drawing.Size(860, 28);
            this.tlpSchedulingRow1.TabIndex = 1;

            this.lblSchedulingDeadline.AutoSize = false;
            this.lblSchedulingDeadline.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblSchedulingDeadline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSchedulingDeadline.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSchedulingDeadline.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblSchedulingDeadline.Location = new System.Drawing.Point(0, 0);
            this.lblSchedulingDeadline.Margin = new System.Windows.Forms.Padding(0);
            this.lblSchedulingDeadline.Name = "lblSchedulingDeadline";
            this.lblSchedulingDeadline.Size = new System.Drawing.Size(430, 28);
            this.lblSchedulingDeadline.TabIndex = 0;
            this.lblSchedulingDeadline.Text = "Deadline: December 15, 2026";
            this.lblSchedulingDeadline.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSchedulingDeadlineTime.AutoSize = false;
            this.lblSchedulingDeadlineTime.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblSchedulingDeadlineTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSchedulingDeadlineTime.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSchedulingDeadlineTime.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblSchedulingDeadlineTime.Location = new System.Drawing.Point(430, 0);
            this.lblSchedulingDeadlineTime.Margin = new System.Windows.Forms.Padding(0);
            this.lblSchedulingDeadlineTime.Name = "lblSchedulingDeadlineTime";
            this.lblSchedulingDeadlineTime.Size = new System.Drawing.Size(430, 28);
            this.lblSchedulingDeadlineTime.TabIndex = 1;
            this.lblSchedulingDeadlineTime.Text = "Deadline Time: 11:59 PM";
            this.lblSchedulingDeadlineTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.tlpSchedulingRow2.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpSchedulingRow2.ColumnCount = 2;
            this.tlpSchedulingRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSchedulingRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSchedulingRow2.Controls.Add(this.lblCreatedDate, 0, 0);
            this.tlpSchedulingRow2.Controls.Add(this.lblLastUpdated, 1, 0);
            this.tlpSchedulingRow2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSchedulingRow2.Location = new System.Drawing.Point(20, 74);
            this.tlpSchedulingRow2.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSchedulingRow2.Name = "tlpSchedulingRow2";
            this.tlpSchedulingRow2.RowCount = 1;
            this.tlpSchedulingRow2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSchedulingRow2.Size = new System.Drawing.Size(860, 70);
            this.tlpSchedulingRow2.TabIndex = 2;

            this.lblCreatedDate.AutoSize = false;
            this.lblCreatedDate.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblCreatedDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCreatedDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCreatedDate.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblCreatedDate.Location = new System.Drawing.Point(0, 0);
            this.lblCreatedDate.Margin = new System.Windows.Forms.Padding(0);
            this.lblCreatedDate.Name = "lblCreatedDate";
            this.lblCreatedDate.Size = new System.Drawing.Size(430, 70);
            this.lblCreatedDate.TabIndex = 0;
            this.lblCreatedDate.Text = "Created Date: December 10, 2026";
            this.lblCreatedDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblLastUpdated.AutoSize = false;
            this.lblLastUpdated.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblLastUpdated.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLastUpdated.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLastUpdated.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblLastUpdated.Location = new System.Drawing.Point(430, 0);
            this.lblLastUpdated.Margin = new System.Windows.Forms.Padding(0);
            this.lblLastUpdated.Name = "lblLastUpdated";
            this.lblLastUpdated.Size = new System.Drawing.Size(430, 70);
            this.lblLastUpdated.TabIndex = 1;
            this.lblLastUpdated.Text = "Last Updated: December 13, 2026";
            this.lblLastUpdated.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ---------- REMINDERS ----------
            this.pnlReminders.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlReminders.Controls.Add(this.tlpRemindersContent);
            this.pnlReminders.Location = new System.Drawing.Point(0, 808);
            this.pnlReminders.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlReminders.Name = "pnlReminders";
            this.pnlReminders.Size = new System.Drawing.Size(900, 170);
            this.pnlReminders.TabIndex = 4;
            this.pnlReminders.Paint += new System.Windows.Forms.PaintEventHandler(this.SectionPanel_Paint);
            this.pnlReminders.SizeChanged += new System.EventHandler(this.SectionPanel_SizeChanged);

            this.tlpRemindersContent.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.tlpRemindersContent.ColumnCount = 1;
            this.tlpRemindersContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRemindersContent.Controls.Add(this.lblRemindersTitle, 0, 0);
            this.tlpRemindersContent.Controls.Add(this.flpReminders, 0, 1);
            this.tlpRemindersContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRemindersContent.Location = new System.Drawing.Point(0, 0);
            this.tlpRemindersContent.Name = "tlpRemindersContent";
            this.tlpRemindersContent.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.tlpRemindersContent.RowCount = 2;
            this.tlpRemindersContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpRemindersContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRemindersContent.Size = new System.Drawing.Size(900, 170);
            this.tlpRemindersContent.TabIndex = 0;

            this.lblRemindersTitle.AutoSize = false;
            this.lblRemindersTitle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblRemindersTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemindersTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRemindersTitle.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblRemindersTitle.Location = new System.Drawing.Point(20, 16);
            this.lblRemindersTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblRemindersTitle.Name = "lblRemindersTitle";
            this.lblRemindersTitle.Size = new System.Drawing.Size(860, 30);
            this.lblRemindersTitle.TabIndex = 0;
            this.lblRemindersTitle.Text = "Reminders";
            this.lblRemindersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.flpReminders.AutoScroll = true;
            this.flpReminders.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.flpReminders.Controls.Add(this.pnlReminder1);
            this.flpReminders.Controls.Add(this.pnlReminder2);
            this.flpReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpReminders.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpReminders.Location = new System.Drawing.Point(20, 46);
            this.flpReminders.Margin = new System.Windows.Forms.Padding(0);
            this.flpReminders.Name = "flpReminders";
            this.flpReminders.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flpReminders.Size = new System.Drawing.Size(860, 108);
            this.flpReminders.TabIndex = 1;
            this.flpReminders.WrapContents = false;

            this.pnlReminder1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlReminder1.Controls.Add(this.tlpReminder1);
            this.pnlReminder1.Location = new System.Drawing.Point(0, 6);
            this.pnlReminder1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlReminder1.Name = "pnlReminder1";
            this.pnlReminder1.Size = new System.Drawing.Size(840, 44);
            this.pnlReminder1.TabIndex = 0;
            this.pnlReminder1.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            this.pnlReminder1.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);

            this.tlpReminder1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpReminder1.ColumnCount = 3;
            this.tlpReminder1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpReminder1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReminder1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpReminder1.Controls.Add(this.lblReminderIcon1, 0, 0);
            this.tlpReminder1.Controls.Add(this.lblReminder1, 1, 0);
            this.tlpReminder1.Controls.Add(this.lblReminderStatus1, 2, 0);
            this.tlpReminder1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpReminder1.Location = new System.Drawing.Point(0, 0);
            this.tlpReminder1.Name = "tlpReminder1";
            this.tlpReminder1.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.tlpReminder1.RowCount = 1;
            this.tlpReminder1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReminder1.Size = new System.Drawing.Size(840, 44);
            this.tlpReminder1.TabIndex = 0;

            this.lblReminderIcon1.AutoSize = false;
            this.lblReminderIcon1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblReminderIcon1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReminderIcon1.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.lblReminderIcon1.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblReminderIcon1.Location = new System.Drawing.Point(8, 4);
            this.lblReminderIcon1.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminderIcon1.Name = "lblReminderIcon1";
            this.lblReminderIcon1.Size = new System.Drawing.Size(34, 36);
            this.lblReminderIcon1.TabIndex = 0;
            this.lblReminderIcon1.Text = "\u23F0";
            this.lblReminderIcon1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblReminder1.AutoSize = false;
            this.lblReminder1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblReminder1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReminder1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReminder1.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblReminder1.Location = new System.Drawing.Point(42, 4);
            this.lblReminder1.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminder1.Name = "lblReminder1";
            this.lblReminder1.Size = new System.Drawing.Size(700, 36);
            this.lblReminder1.TabIndex = 1;
            this.lblReminder1.Text = "1 day before deadline";
            this.lblReminder1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblReminderStatus1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblReminderStatus1.AutoSize = true;
            this.lblReminderStatus1.BackColor = System.Drawing.Color.FromArgb(34, 197, 94);
            this.lblReminderStatus1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblReminderStatus1.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblReminderStatus1.Location = new System.Drawing.Point(766, 11);
            this.lblReminderStatus1.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminderStatus1.Name = "lblReminderStatus1";
            this.lblReminderStatus1.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.lblReminderStatus1.TabIndex = 2;
            this.lblReminderStatus1.Text = "Active";

            this.pnlReminder2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlReminder2.Controls.Add(this.tlpReminder2);
            this.pnlReminder2.Location = new System.Drawing.Point(0, 58);
            this.pnlReminder2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlReminder2.Name = "pnlReminder2";
            this.pnlReminder2.Size = new System.Drawing.Size(840, 44);
            this.pnlReminder2.TabIndex = 1;
            this.pnlReminder2.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            this.pnlReminder2.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);

            this.tlpReminder2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpReminder2.ColumnCount = 3;
            this.tlpReminder2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpReminder2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReminder2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpReminder2.Controls.Add(this.lblReminderIcon2, 0, 0);
            this.tlpReminder2.Controls.Add(this.lblReminder2, 1, 0);
            this.tlpReminder2.Controls.Add(this.lblReminderStatus2, 2, 0);
            this.tlpReminder2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpReminder2.Location = new System.Drawing.Point(0, 0);
            this.tlpReminder2.Name = "tlpReminder2";
            this.tlpReminder2.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.tlpReminder2.RowCount = 1;
            this.tlpReminder2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReminder2.Size = new System.Drawing.Size(840, 44);
            this.tlpReminder2.TabIndex = 0;

            this.lblReminderIcon2.AutoSize = false;
            this.lblReminderIcon2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblReminderIcon2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReminderIcon2.Font = new System.Drawing.Font("Segoe UI Symbol", 13F);
            this.lblReminderIcon2.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblReminderIcon2.Location = new System.Drawing.Point(8, 4);
            this.lblReminderIcon2.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminderIcon2.Name = "lblReminderIcon2";
            this.lblReminderIcon2.Size = new System.Drawing.Size(34, 36);
            this.lblReminderIcon2.TabIndex = 0;
            this.lblReminderIcon2.Text = "\u23F0";
            this.lblReminderIcon2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblReminder2.AutoSize = false;
            this.lblReminder2.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblReminder2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReminder2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReminder2.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.lblReminder2.Location = new System.Drawing.Point(42, 4);
            this.lblReminder2.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminder2.Name = "lblReminder2";
            this.lblReminder2.Size = new System.Drawing.Size(700, 36);
            this.lblReminder2.TabIndex = 1;
            this.lblReminder2.Text = "1 hour before deadline";
            this.lblReminder2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblReminderStatus2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblReminderStatus2.AutoSize = true;
            this.lblReminderStatus2.BackColor = System.Drawing.Color.FromArgb(34, 197, 94);
            this.lblReminderStatus2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblReminderStatus2.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblReminderStatus2.Location = new System.Drawing.Point(766, 11);
            this.lblReminderStatus2.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminderStatus2.Name = "lblReminderStatus2";
            this.lblReminderStatus2.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.lblReminderStatus2.TabIndex = 2;
            this.lblReminderStatus2.Text = "Active";

            // =================================================================
            //  FOOTER
            // =================================================================
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(24, 760);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(922, 70);
            this.pnlFooter.TabIndex = 3;

            this.tlpFooter.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.tlpFooter.ColumnCount = 3;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpFooter.Controls.Add(this.btnEditTaskFooter, 1, 0);
            this.tlpFooter.Controls.Add(this.btnDeleteTask, 2, 0);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(0, 0);
            this.tlpFooter.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Size = new System.Drawing.Size(922, 70);
            this.tlpFooter.TabIndex = 0;

            this.btnEditTaskFooter.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnEditTaskFooter.CornerRadius = 8;
            this.btnEditTaskFooter.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnEditTaskFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEditTaskFooter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditTaskFooter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEditTaskFooter.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnEditTaskFooter.HoverBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnEditTaskFooter.Location = new System.Drawing.Point(662, 8);
            this.btnEditTaskFooter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnEditTaskFooter.Name = "btnEditTaskFooter";
            this.btnEditTaskFooter.PressedBackColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnEditTaskFooter.Size = new System.Drawing.Size(120, 54);
            this.btnEditTaskFooter.TabIndex = 0;
            this.btnEditTaskFooter.Text = "Edit Task";
            this.btnEditTaskFooter.UseVisualStyleBackColor = false;

            this.btnDeleteTask.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.btnDeleteTask.CornerRadius = 8;
            this.btnDeleteTask.DisabledBackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.btnDeleteTask.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDeleteTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteTask.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteTask.ForeColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.btnDeleteTask.HoverBackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDeleteTask.Location = new System.Drawing.Point(792, 8);
            this.btnDeleteTask.Margin = new System.Windows.Forms.Padding(0);
            this.btnDeleteTask.Name = "btnDeleteTask";
            this.btnDeleteTask.PressedBackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDeleteTask.Size = new System.Drawing.Size(130, 54);
            this.btnDeleteTask.TabIndex = 1;
            this.btnDeleteTask.Text = "Delete Task";
            this.btnDeleteTask.UseVisualStyleBackColor = false;

            // =================================================================
            //  FORM
            // =================================================================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.ClientSize = new System.Drawing.Size(1200, 850);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "FrmTaskDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Task Details";

            this.pnlSidebar.ResumeLayout(false);
            this.pnlNav.ResumeLayout(false);
            this.tlpNav.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.tlpTopBar.ResumeLayout(false);
            this.tlpUserInfo.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeaderText.ResumeLayout(false);
            this.tlpHeaderButtons.ResumeLayout(false);
            this.flpSections.ResumeLayout(false);
            this.pnlTaskOverview.ResumeLayout(false);
            this.tlpOverviewContent.ResumeLayout(false);
            this.tlpOverviewContent.PerformLayout();
            this.tlpBadgeCaptions.ResumeLayout(false);
            this.tlpBadges.ResumeLayout(false);
            this.tlpBadges.PerformLayout();
            this.tlpDeadlines.ResumeLayout(false);
            this.tlpProgressHeader.ResumeLayout(false);
            this.pnlDescription.ResumeLayout(false);
            this.tlpDescriptionContent.ResumeLayout(false);
            this.pnlSubtasks.ResumeLayout(false);
            this.tlpSubtasksContent.ResumeLayout(false);
            this.flpSubtasks.ResumeLayout(false);
            this.pnlSubtask1.ResumeLayout(false);
            this.tlpSubtask1.ResumeLayout(false);
            this.pnlSubtask2.ResumeLayout(false);
            this.tlpSubtask2.ResumeLayout(false);
            this.pnlSubtask3.ResumeLayout(false);
            this.tlpSubtask3.ResumeLayout(false);
            this.pnlScheduling.ResumeLayout(false);
            this.tlpSchedulingContent.ResumeLayout(false);
            this.tlpSchedulingRow1.ResumeLayout(false);
            this.tlpSchedulingRow2.ResumeLayout(false);
            this.pnlReminders.ResumeLayout(false);
            this.tlpRemindersContent.ResumeLayout(false);
            this.flpReminders.ResumeLayout(false);
            this.pnlReminder1.ResumeLayout(false);
            this.tlpReminder1.ResumeLayout(false);
            this.pnlReminder2.ResumeLayout(false);
            this.tlpReminder2.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Panel pnlNav;
        private System.Windows.Forms.TableLayoutPanel tlpNav;
        private StudentTimeManagement.Forms.UI.RoundedButton btnDashboard;
        private StudentTimeManagement.Forms.UI.RoundedButton btnTasks;
        private StudentTimeManagement.Forms.UI.RoundedButton btnCalendar;
        private StudentTimeManagement.Forms.UI.RoundedButton btnReminders;
        private StudentTimeManagement.Forms.UI.RoundedButton btnProfile;
        private StudentTimeManagement.Forms.UI.RoundedButton btnLogout;

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.TableLayoutPanel tlpMain;

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.TableLayoutPanel tlpTopBar;
        private System.Windows.Forms.TableLayoutPanel tlpUserInfo;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblCurrentDate;
        private StudentTimeManagement.Forms.UI.RoundedButton btnSettings;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeaderText;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.TableLayoutPanel tlpHeaderButtons;
        private StudentTimeManagement.Forms.UI.RoundedButton btnBackToTasks;
        private StudentTimeManagement.Forms.UI.RoundedButton btnEditTask;

        private System.Windows.Forms.FlowLayoutPanel flpSections;

        private System.Windows.Forms.Panel pnlTaskOverview;
        private System.Windows.Forms.TableLayoutPanel tlpOverviewContent;
        private System.Windows.Forms.Label lblTaskTitle;
        private System.Windows.Forms.TableLayoutPanel tlpBadgeCaptions;
        private System.Windows.Forms.Label lblCategoryCaption;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.Label lblPriorityCaption;
        private System.Windows.Forms.TableLayoutPanel tlpBadges;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblTaskStatus;
        private System.Windows.Forms.Label lblTaskPriority;
        private System.Windows.Forms.TableLayoutPanel tlpDeadlines;
        private System.Windows.Forms.Label lblDeadline;
        private System.Windows.Forms.Label lblDeadlineTime;
        private System.Windows.Forms.TableLayoutPanel tlpProgressHeader;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Label lblProgressText;
        private StudentTimeManagement.Forms.UI.RoundedProgressBar prgTaskProgress;

        private System.Windows.Forms.Panel pnlDescription;
        private System.Windows.Forms.TableLayoutPanel tlpDescriptionContent;
        private System.Windows.Forms.Label lblDescriptionTitle;
        private System.Windows.Forms.Label lblTaskDescription;

        private System.Windows.Forms.Panel pnlSubtasks;
        private System.Windows.Forms.TableLayoutPanel tlpSubtasksContent;
        private System.Windows.Forms.Label lblSubtasksTitle;
        private System.Windows.Forms.Label lblSubtasksSubtitle;
        private System.Windows.Forms.FlowLayoutPanel flpSubtasks;
        private System.Windows.Forms.Panel pnlSubtask1;
        private System.Windows.Forms.TableLayoutPanel tlpSubtask1;
        private System.Windows.Forms.Label lblSubtaskCheck1;
        private System.Windows.Forms.Label lblSubtask1;
        private System.Windows.Forms.Label lblSubtaskStatus1;
        private System.Windows.Forms.Panel pnlSubtask2;
        private System.Windows.Forms.TableLayoutPanel tlpSubtask2;
        private System.Windows.Forms.Label lblSubtaskCheck2;
        private System.Windows.Forms.Label lblSubtask2;
        private System.Windows.Forms.Label lblSubtaskStatus2;
        private System.Windows.Forms.Panel pnlSubtask3;
        private System.Windows.Forms.TableLayoutPanel tlpSubtask3;
        private System.Windows.Forms.Label lblSubtaskCheck3;
        private System.Windows.Forms.Label lblSubtask3;
        private System.Windows.Forms.Label lblSubtaskStatus3;

        private System.Windows.Forms.Panel pnlScheduling;
        private System.Windows.Forms.TableLayoutPanel tlpSchedulingContent;
        private System.Windows.Forms.Label lblSchedulingTitle;
        private System.Windows.Forms.TableLayoutPanel tlpSchedulingRow1;
        private System.Windows.Forms.Label lblSchedulingDeadline;
        private System.Windows.Forms.Label lblSchedulingDeadlineTime;
        private System.Windows.Forms.TableLayoutPanel tlpSchedulingRow2;
        private System.Windows.Forms.Label lblCreatedDate;
        private System.Windows.Forms.Label lblLastUpdated;

        private System.Windows.Forms.Panel pnlReminders;
        private System.Windows.Forms.TableLayoutPanel tlpRemindersContent;
        private System.Windows.Forms.Label lblRemindersTitle;
        private System.Windows.Forms.FlowLayoutPanel flpReminders;
        private System.Windows.Forms.Panel pnlReminder1;
        private System.Windows.Forms.TableLayoutPanel tlpReminder1;
        private System.Windows.Forms.Label lblReminderIcon1;
        private System.Windows.Forms.Label lblReminder1;
        private System.Windows.Forms.Label lblReminderStatus1;
        private System.Windows.Forms.Panel pnlReminder2;
        private System.Windows.Forms.TableLayoutPanel tlpReminder2;
        private System.Windows.Forms.Label lblReminderIcon2;
        private System.Windows.Forms.Label lblReminder2;
        private System.Windows.Forms.Label lblReminderStatus2;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.TableLayoutPanel tlpFooter;
        private StudentTimeManagement.Forms.UI.RoundedButton btnEditTaskFooter;
        private StudentTimeManagement.Forms.UI.RoundedButton btnDeleteTask;
    }
}