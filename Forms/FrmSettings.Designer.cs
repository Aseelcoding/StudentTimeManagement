namespace StudentTimeManagement.Forms
{
    partial class FrmSettings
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlNav = new System.Windows.Forms.Panel();
            this.tlpNav = new System.Windows.Forms.TableLayoutPanel();
            this.btnDashboard = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnTasks = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnCalendar = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnReminders = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnProfile = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnLogout = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.lblAppName = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.tlpTopBar = new System.Windows.Forms.TableLayoutPanel();
            this.tlpUserInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblCurrentDate = new System.Windows.Forms.Label();
            this.btnSettings = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.tlpHeaderText = new System.Windows.Forms.TableLayoutPanel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.flpSections = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlGeneralPreferences = new System.Windows.Forms.Panel();
            this.tlpGeneral = new System.Windows.Forms.TableLayoutPanel();
            this.lblGeneralPreferencesTitle = new System.Windows.Forms.Label();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.lblDateFormat = new System.Windows.Forms.Label();
            this.cmbDateFormat = new System.Windows.Forms.ComboBox();
            this.lblStartOfWeek = new System.Windows.Forms.Label();
            this.cmbStartOfWeek = new System.Windows.Forms.ComboBox();
            this.pnlNotificationPreferences = new System.Windows.Forms.Panel();
            this.tlpNotifications = new System.Windows.Forms.TableLayoutPanel();
            this.lblNotificationPreferencesTitle = new System.Windows.Forms.Label();
            this.chkEnableNotifications = new System.Windows.Forms.CheckBox();
            this.lblEnableNotificationsDesc = new System.Windows.Forms.Label();
            this.chkDeadlineReminders = new System.Windows.Forms.CheckBox();
            this.lblDeadlineRemindersDesc = new System.Windows.Forms.Label();
            this.chkTaskCompletionNotifications = new System.Windows.Forms.CheckBox();
            this.lblTaskCompletionNotificationsDesc = new System.Windows.Forms.Label();
            this.chkUpcomingTaskNotifications = new System.Windows.Forms.CheckBox();
            this.lblUpcomingTaskNotificationsDesc = new System.Windows.Forms.Label();
            this.pnlTaskPreferences = new System.Windows.Forms.Panel();
            this.tlpTaskPreferences = new System.Windows.Forms.TableLayoutPanel();
            this.lblTaskPreferencesTitle = new System.Windows.Forms.Label();
            this.lblDefaultPriority = new System.Windows.Forms.Label();
            this.cmbDefaultPriority = new System.Windows.Forms.ComboBox();
            this.lblDefaultTaskView = new System.Windows.Forms.Label();
            this.cmbDefaultTaskView = new System.Windows.Forms.ComboBox();
            this.chkAutomaticPriority = new System.Windows.Forms.CheckBox();
            this.lblAutomaticPriorityDesc = new System.Windows.Forms.Label();
            this.pnlDataStorage = new System.Windows.Forms.Panel();
            this.tlpDataStorage = new System.Windows.Forms.TableLayoutPanel();
            this.lblDataStorageTitle = new System.Windows.Forms.Label();
            this.lblStorageLocation = new System.Windows.Forms.Label();
            this.lblStorageFormat = new System.Windows.Forms.Label();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.btnOpenStorageFolder = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.pnlAbout = new System.Windows.Forms.Panel();
            this.tlpAbout = new System.Windows.Forms.TableLayoutPanel();
            this.lblAboutTitle = new System.Windows.Forms.Label();
            this.lblApplicationName = new System.Windows.Forms.Label();
            this.lblApplicationVersion = new System.Windows.Forms.Label();
            this.lblApplicationDescription = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.btnResetDefaults = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnSaveSettings = new StudentTimeManagement.Forms.UI.RoundedButton();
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
            this.flpSections.SuspendLayout();
            this.pnlGeneralPreferences.SuspendLayout();
            this.tlpGeneral.SuspendLayout();
            this.pnlNotificationPreferences.SuspendLayout();
            this.tlpNotifications.SuspendLayout();
            this.pnlTaskPreferences.SuspendLayout();
            this.tlpTaskPreferences.SuspendLayout();
            this.pnlDataStorage.SuspendLayout();
            this.tlpDataStorage.SuspendLayout();
            this.pnlAbout.SuspendLayout();
            this.tlpAbout.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.tlpFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlSidebar.Controls.Add(this.pnlNav);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(12, 16, 12, 16);
            this.pnlSidebar.Size = new System.Drawing.Size(230, 850);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlNav
            // 
            this.pnlNav.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlNav.Controls.Add(this.tlpNav);
            this.pnlNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNav.Location = new System.Drawing.Point(12, 76);
            this.pnlNav.Name = "pnlNav";
            this.pnlNav.Size = new System.Drawing.Size(206, 718);
            this.pnlNav.TabIndex = 1;
            // 
            // tlpNav
            // 
            this.tlpNav.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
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
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnDashboard.CornerRadius = 8;
            this.btnDashboard.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnDashboard.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnDashboard.Location = new System.Drawing.Point(0, 12);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnDashboard.Size = new System.Drawing.Size(206, 40);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            // 
            // btnTasks
            // 
            this.btnTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnTasks.CornerRadius = 8;
            this.btnTasks.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTasks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTasks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnTasks.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnTasks.Location = new System.Drawing.Point(0, 58);
            this.btnTasks.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnTasks.Name = "btnTasks";
            this.btnTasks.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnTasks.Size = new System.Drawing.Size(206, 40);
            this.btnTasks.TabIndex = 1;
            this.btnTasks.Text = "My Tasks";
            this.btnTasks.UseVisualStyleBackColor = false;
            // 
            // btnCalendar
            // 
            this.btnCalendar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCalendar.CornerRadius = 8;
            this.btnCalendar.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCalendar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalendar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCalendar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnCalendar.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCalendar.Location = new System.Drawing.Point(0, 104);
            this.btnCalendar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnCalendar.Name = "btnCalendar";
            this.btnCalendar.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCalendar.Size = new System.Drawing.Size(206, 40);
            this.btnCalendar.TabIndex = 2;
            this.btnCalendar.Text = "Calendar";
            this.btnCalendar.UseVisualStyleBackColor = false;
            // 
            // btnReminders
            // 
            this.btnReminders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnReminders.CornerRadius = 8;
            this.btnReminders.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReminders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReminders.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReminders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnReminders.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnReminders.Location = new System.Drawing.Point(0, 150);
            this.btnReminders.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnReminders.Name = "btnReminders";
            this.btnReminders.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnReminders.Size = new System.Drawing.Size(206, 40);
            this.btnReminders.TabIndex = 3;
            this.btnReminders.Text = "Reminders";
            this.btnReminders.UseVisualStyleBackColor = false;
            // 
            // btnProfile
            // 
            this.btnProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnProfile.CornerRadius = 8;
            this.btnProfile.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnProfile.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnProfile.Location = new System.Drawing.Point(0, 196);
            this.btnProfile.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnProfile.Size = new System.Drawing.Size(206, 40);
            this.btnProfile.TabIndex = 4;
            this.btnProfile.Text = "My Profile";
            this.btnProfile.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnLogout.CornerRadius = 8;
            this.btnLogout.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnLogout.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnLogout.Location = new System.Drawing.Point(12, 794);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnLogout.Size = new System.Drawing.Size(206, 40);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // lblAppName
            // 
            this.lblAppName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAppName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblAppName.Location = new System.Drawing.Point(12, 16);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lblAppName.Size = new System.Drawing.Size(206, 60);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "Student Time";
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlMain.Controls.Add(this.tlpMain);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(230, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(970, 850);
            this.pnlMain.TabIndex = 1;
            // 
            // tlpMain
            // 
            this.tlpMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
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
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tlpMain.Size = new System.Drawing.Size(970, 850);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlTopBar.Controls.Add(this.tlpTopBar);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopBar.Location = new System.Drawing.Point(24, 20);
            this.pnlTopBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(922, 54);
            this.pnlTopBar.TabIndex = 0;
            // 
            // tlpTopBar
            // 
            this.tlpTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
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
            // 
            // tlpUserInfo
            // 
            this.tlpUserInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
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
            // 
            // lblUserName
            // 
            this.lblUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblUserName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblUserName.Location = new System.Drawing.Point(0, 0);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(812, 27);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Welcome, Student";
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCurrentDate
            // 
            this.lblCurrentDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCurrentDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCurrentDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblCurrentDate.Location = new System.Drawing.Point(0, 27);
            this.lblCurrentDate.Margin = new System.Windows.Forms.Padding(0);
            this.lblCurrentDate.Name = "lblCurrentDate";
            this.lblCurrentDate.Size = new System.Drawing.Size(812, 27);
            this.lblCurrentDate.TabIndex = 1;
            this.lblCurrentDate.Text = "Monday, December 14, 2026";
            this.lblCurrentDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSettings
            // 
            this.btnSettings.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSettings.CornerRadius = 8;
            this.btnSettings.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnSettings.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSettings.Location = new System.Drawing.Point(826, 10);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(0);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSettings.Size = new System.Drawing.Size(96, 34);
            this.btnSettings.TabIndex = 1;
            this.btnSettings.Text = "Settings";
            this.btnSettings.UseVisualStyleBackColor = false;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(24, 82);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(922, 64);
            this.pnlHeader.TabIndex = 1;
            // 
            // tlpHeader
            // 
            this.tlpHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpHeader.ColumnCount = 1;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Controls.Add(this.tlpHeaderText, 0, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(922, 64);
            this.tlpHeader.TabIndex = 0;
            // 
            // tlpHeaderText
            // 
            this.tlpHeaderText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpHeaderText.ColumnCount = 1;
            this.tlpHeaderText.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderText.Controls.Add(this.lblPageTitle, 0, 0);
            this.tlpHeaderText.Controls.Add(this.lblPageSubtitle, 0, 1);
            this.tlpHeaderText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeaderText.Location = new System.Drawing.Point(0, 0);
            this.tlpHeaderText.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeaderText.Name = "tlpHeaderText";
            this.tlpHeaderText.RowCount = 2;
            this.tlpHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderText.Size = new System.Drawing.Size(922, 64);
            this.tlpHeaderText.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(922, 38);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Settings";
            this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblPageSubtitle.Location = new System.Drawing.Point(0, 38);
            this.lblPageSubtitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(922, 26);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "Customize your application preferences.";
            this.lblPageSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpSections
            // 
            this.flpSections.AutoScroll = true;
            this.flpSections.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.flpSections.Controls.Add(this.pnlGeneralPreferences);
            this.flpSections.Controls.Add(this.pnlNotificationPreferences);
            this.flpSections.Controls.Add(this.pnlTaskPreferences);
            this.flpSections.Controls.Add(this.pnlDataStorage);
            this.flpSections.Controls.Add(this.pnlAbout);
            this.flpSections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSections.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpSections.Location = new System.Drawing.Point(27, 161);
            this.flpSections.Name = "flpSections";
            this.flpSections.Size = new System.Drawing.Size(916, 598);
            this.flpSections.TabIndex = 2;
            this.flpSections.WrapContents = false;
            // 
            // pnlGeneralPreferences
            // 
            this.pnlGeneralPreferences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlGeneralPreferences.Controls.Add(this.tlpGeneral);
            this.pnlGeneralPreferences.Location = new System.Drawing.Point(0, 0);
            this.pnlGeneralPreferences.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlGeneralPreferences.Name = "pnlGeneralPreferences";
            this.pnlGeneralPreferences.Size = new System.Drawing.Size(900, 200);
            this.pnlGeneralPreferences.TabIndex = 0;
            this.pnlGeneralPreferences.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlGeneralPreferences.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpGeneral
            // 
            this.tlpGeneral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpGeneral.ColumnCount = 2;
            this.tlpGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpGeneral.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpGeneral.Controls.Add(this.lblGeneralPreferencesTitle, 0, 0);
            this.tlpGeneral.Controls.Add(this.lblLanguage, 0, 1);
            this.tlpGeneral.Controls.Add(this.cmbLanguage, 1, 1);
            this.tlpGeneral.Controls.Add(this.lblDateFormat, 0, 2);
            this.tlpGeneral.Controls.Add(this.cmbDateFormat, 1, 2);
            this.tlpGeneral.Controls.Add(this.lblStartOfWeek, 0, 3);
            this.tlpGeneral.Controls.Add(this.cmbStartOfWeek, 1, 3);
            this.tlpGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpGeneral.Location = new System.Drawing.Point(0, 0);
            this.tlpGeneral.Name = "tlpGeneral";
            this.tlpGeneral.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tlpGeneral.RowCount = 4;
            this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpGeneral.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpGeneral.Size = new System.Drawing.Size(900, 200);
            this.tlpGeneral.TabIndex = 0;
            // 
            // lblGeneralPreferencesTitle
            // 
            this.lblGeneralPreferencesTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpGeneral.SetColumnSpan(this.lblGeneralPreferencesTitle, 2);
            this.lblGeneralPreferencesTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGeneralPreferencesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblGeneralPreferencesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblGeneralPreferencesTitle.Location = new System.Drawing.Point(16, 12);
            this.lblGeneralPreferencesTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblGeneralPreferencesTitle.Name = "lblGeneralPreferencesTitle";
            this.lblGeneralPreferencesTitle.Size = new System.Drawing.Size(868, 26);
            this.lblGeneralPreferencesTitle.TabIndex = 0;
            this.lblGeneralPreferencesTitle.Text = "General Preferences";
            this.lblGeneralPreferencesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLanguage
            // 
            this.lblLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblLanguage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLanguage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblLanguage.Location = new System.Drawing.Point(16, 50);
            this.lblLanguage.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(295, 28);
            this.lblLanguage.TabIndex = 1;
            this.lblLanguage.Text = "Language";
            this.lblLanguage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbLanguage
            // 
            this.cmbLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.cmbLanguage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLanguage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbLanguage.FormattingEnabled = true;
            this.cmbLanguage.Items.AddRange(new object[] {
            "English",
            "Indonesian",
            "Arabic"});
            this.cmbLanguage.Location = new System.Drawing.Point(319, 50);
            this.cmbLanguage.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.Size = new System.Drawing.Size(565, 31);
            this.cmbLanguage.TabIndex = 2;
            // 
            // lblDateFormat
            // 
            this.lblDateFormat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDateFormat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDateFormat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDateFormat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblDateFormat.Location = new System.Drawing.Point(16, 94);
            this.lblDateFormat.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            this.lblDateFormat.Name = "lblDateFormat";
            this.lblDateFormat.Size = new System.Drawing.Size(295, 28);
            this.lblDateFormat.TabIndex = 3;
            this.lblDateFormat.Text = "Date Format";
            this.lblDateFormat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbDateFormat
            // 
            this.cmbDateFormat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.cmbDateFormat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbDateFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDateFormat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDateFormat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDateFormat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbDateFormat.FormattingEnabled = true;
            this.cmbDateFormat.Items.AddRange(new object[] {
            "DD/MM/YYYY",
            "MM/DD/YYYY",
            "YYYY-MM-DD"});
            this.cmbDateFormat.Location = new System.Drawing.Point(319, 94);
            this.cmbDateFormat.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.cmbDateFormat.Name = "cmbDateFormat";
            this.cmbDateFormat.Size = new System.Drawing.Size(565, 31);
            this.cmbDateFormat.TabIndex = 4;
            // 
            // lblStartOfWeek
            // 
            this.lblStartOfWeek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStartOfWeek.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStartOfWeek.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStartOfWeek.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblStartOfWeek.Location = new System.Drawing.Point(16, 138);
            this.lblStartOfWeek.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            this.lblStartOfWeek.Name = "lblStartOfWeek";
            this.lblStartOfWeek.Size = new System.Drawing.Size(295, 42);
            this.lblStartOfWeek.TabIndex = 5;
            this.lblStartOfWeek.Text = "Start of Week";
            this.lblStartOfWeek.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbStartOfWeek
            // 
            this.cmbStartOfWeek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.cmbStartOfWeek.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStartOfWeek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStartOfWeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStartOfWeek.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStartOfWeek.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbStartOfWeek.FormattingEnabled = true;
            this.cmbStartOfWeek.Items.AddRange(new object[] {
            "Sunday",
            "Monday"});
            this.cmbStartOfWeek.Location = new System.Drawing.Point(319, 138);
            this.cmbStartOfWeek.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.cmbStartOfWeek.Name = "cmbStartOfWeek";
            this.cmbStartOfWeek.Size = new System.Drawing.Size(565, 31);
            this.cmbStartOfWeek.TabIndex = 6;
            // 
            // pnlNotificationPreferences
            // 
            this.pnlNotificationPreferences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlNotificationPreferences.Controls.Add(this.tlpNotifications);
            this.pnlNotificationPreferences.Location = new System.Drawing.Point(0, 212);
            this.pnlNotificationPreferences.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlNotificationPreferences.Name = "pnlNotificationPreferences";
            this.pnlNotificationPreferences.Size = new System.Drawing.Size(900, 250);
            this.pnlNotificationPreferences.TabIndex = 1;
            this.pnlNotificationPreferences.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlNotificationPreferences.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpNotifications
            // 
            this.tlpNotifications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpNotifications.ColumnCount = 1;
            this.tlpNotifications.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNotifications.Controls.Add(this.lblNotificationPreferencesTitle, 0, 0);
            this.tlpNotifications.Controls.Add(this.chkEnableNotifications, 0, 1);
            this.tlpNotifications.Controls.Add(this.lblEnableNotificationsDesc, 0, 2);
            this.tlpNotifications.Controls.Add(this.chkDeadlineReminders, 0, 3);
            this.tlpNotifications.Controls.Add(this.lblDeadlineRemindersDesc, 0, 4);
            this.tlpNotifications.Controls.Add(this.chkTaskCompletionNotifications, 0, 5);
            this.tlpNotifications.Controls.Add(this.lblTaskCompletionNotificationsDesc, 0, 6);
            this.tlpNotifications.Controls.Add(this.chkUpcomingTaskNotifications, 0, 7);
            this.tlpNotifications.Controls.Add(this.lblUpcomingTaskNotificationsDesc, 0, 8);
            this.tlpNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNotifications.Location = new System.Drawing.Point(0, 0);
            this.tlpNotifications.Name = "tlpNotifications";
            this.tlpNotifications.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tlpNotifications.RowCount = 9;
            this.tlpNotifications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpNotifications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpNotifications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpNotifications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpNotifications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpNotifications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpNotifications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpNotifications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpNotifications.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpNotifications.Size = new System.Drawing.Size(900, 250);
            this.tlpNotifications.TabIndex = 0;
            // 
            // lblNotificationPreferencesTitle
            // 
            this.lblNotificationPreferencesTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblNotificationPreferencesTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotificationPreferencesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNotificationPreferencesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblNotificationPreferencesTitle.Location = new System.Drawing.Point(16, 12);
            this.lblNotificationPreferencesTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblNotificationPreferencesTitle.Name = "lblNotificationPreferencesTitle";
            this.lblNotificationPreferencesTitle.Size = new System.Drawing.Size(868, 26);
            this.lblNotificationPreferencesTitle.TabIndex = 0;
            this.lblNotificationPreferencesTitle.Text = "Notification Preferences";
            this.lblNotificationPreferencesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkEnableNotifications
            // 
            this.chkEnableNotifications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkEnableNotifications.Checked = true;
            this.chkEnableNotifications.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEnableNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkEnableNotifications.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkEnableNotifications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.chkEnableNotifications.Location = new System.Drawing.Point(16, 46);
            this.chkEnableNotifications.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.chkEnableNotifications.Name = "chkEnableNotifications";
            this.chkEnableNotifications.Size = new System.Drawing.Size(868, 24);
            this.chkEnableNotifications.TabIndex = 1;
            this.chkEnableNotifications.Text = "Enable Notifications";
            this.chkEnableNotifications.UseVisualStyleBackColor = false;
            // 
            // lblEnableNotificationsDesc
            // 
            this.lblEnableNotificationsDesc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblEnableNotificationsDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEnableNotificationsDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEnableNotificationsDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblEnableNotificationsDesc.Location = new System.Drawing.Point(32, 70);
            this.lblEnableNotificationsDesc.Margin = new System.Windows.Forms.Padding(16, 0, 0, 4);
            this.lblEnableNotificationsDesc.Name = "lblEnableNotificationsDesc";
            this.lblEnableNotificationsDesc.Size = new System.Drawing.Size(852, 18);
            this.lblEnableNotificationsDesc.TabIndex = 2;
            this.lblEnableNotificationsDesc.Text = "Turn all notifications on or off.";
            this.lblEnableNotificationsDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkDeadlineReminders
            // 
            this.chkDeadlineReminders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkDeadlineReminders.Checked = true;
            this.chkDeadlineReminders.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDeadlineReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkDeadlineReminders.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDeadlineReminders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.chkDeadlineReminders.Location = new System.Drawing.Point(16, 96);
            this.chkDeadlineReminders.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.chkDeadlineReminders.Name = "chkDeadlineReminders";
            this.chkDeadlineReminders.Size = new System.Drawing.Size(868, 24);
            this.chkDeadlineReminders.TabIndex = 3;
            this.chkDeadlineReminders.Text = "Deadline Reminders";
            this.chkDeadlineReminders.UseVisualStyleBackColor = false;
            // 
            // lblDeadlineRemindersDesc
            // 
            this.lblDeadlineRemindersDesc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDeadlineRemindersDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDeadlineRemindersDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDeadlineRemindersDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblDeadlineRemindersDesc.Location = new System.Drawing.Point(32, 120);
            this.lblDeadlineRemindersDesc.Margin = new System.Windows.Forms.Padding(16, 0, 0, 4);
            this.lblDeadlineRemindersDesc.Name = "lblDeadlineRemindersDesc";
            this.lblDeadlineRemindersDesc.Size = new System.Drawing.Size(852, 18);
            this.lblDeadlineRemindersDesc.TabIndex = 4;
            this.lblDeadlineRemindersDesc.Text = "Receive reminders before task deadlines.";
            this.lblDeadlineRemindersDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkTaskCompletionNotifications
            // 
            this.chkTaskCompletionNotifications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkTaskCompletionNotifications.Checked = true;
            this.chkTaskCompletionNotifications.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTaskCompletionNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkTaskCompletionNotifications.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkTaskCompletionNotifications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.chkTaskCompletionNotifications.Location = new System.Drawing.Point(16, 146);
            this.chkTaskCompletionNotifications.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.chkTaskCompletionNotifications.Name = "chkTaskCompletionNotifications";
            this.chkTaskCompletionNotifications.Size = new System.Drawing.Size(868, 24);
            this.chkTaskCompletionNotifications.TabIndex = 5;
            this.chkTaskCompletionNotifications.Text = "Task Completion Notifications";
            this.chkTaskCompletionNotifications.UseVisualStyleBackColor = false;
            // 
            // lblTaskCompletionNotificationsDesc
            // 
            this.lblTaskCompletionNotificationsDesc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTaskCompletionNotificationsDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaskCompletionNotificationsDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTaskCompletionNotificationsDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblTaskCompletionNotificationsDesc.Location = new System.Drawing.Point(32, 170);
            this.lblTaskCompletionNotificationsDesc.Margin = new System.Windows.Forms.Padding(16, 0, 0, 4);
            this.lblTaskCompletionNotificationsDesc.Name = "lblTaskCompletionNotificationsDesc";
            this.lblTaskCompletionNotificationsDesc.Size = new System.Drawing.Size(852, 18);
            this.lblTaskCompletionNotificationsDesc.TabIndex = 6;
            this.lblTaskCompletionNotificationsDesc.Text = "Get notified when tasks are completed.";
            this.lblTaskCompletionNotificationsDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkUpcomingTaskNotifications
            // 
            this.chkUpcomingTaskNotifications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkUpcomingTaskNotifications.Checked = true;
            this.chkUpcomingTaskNotifications.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUpcomingTaskNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUpcomingTaskNotifications.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkUpcomingTaskNotifications.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.chkUpcomingTaskNotifications.Location = new System.Drawing.Point(16, 196);
            this.chkUpcomingTaskNotifications.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.chkUpcomingTaskNotifications.Name = "chkUpcomingTaskNotifications";
            this.chkUpcomingTaskNotifications.Size = new System.Drawing.Size(868, 24);
            this.chkUpcomingTaskNotifications.TabIndex = 7;
            this.chkUpcomingTaskNotifications.Text = "Upcoming Task Notifications";
            this.chkUpcomingTaskNotifications.UseVisualStyleBackColor = false;
            // 
            // lblUpcomingTaskNotificationsDesc
            // 
            this.lblUpcomingTaskNotificationsDesc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUpcomingTaskNotificationsDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUpcomingTaskNotificationsDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUpcomingTaskNotificationsDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblUpcomingTaskNotificationsDesc.Location = new System.Drawing.Point(32, 220);
            this.lblUpcomingTaskNotificationsDesc.Margin = new System.Windows.Forms.Padding(16, 0, 0, 4);
            this.lblUpcomingTaskNotificationsDesc.Name = "lblUpcomingTaskNotificationsDesc";
            this.lblUpcomingTaskNotificationsDesc.Size = new System.Drawing.Size(852, 18);
            this.lblUpcomingTaskNotificationsDesc.TabIndex = 8;
            this.lblUpcomingTaskNotificationsDesc.Text = "Be reminded about upcoming tasks.";
            this.lblUpcomingTaskNotificationsDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTaskPreferences
            // 
            this.pnlTaskPreferences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlTaskPreferences.Controls.Add(this.tlpTaskPreferences);
            this.pnlTaskPreferences.Location = new System.Drawing.Point(0, 474);
            this.pnlTaskPreferences.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlTaskPreferences.Name = "pnlTaskPreferences";
            this.pnlTaskPreferences.Size = new System.Drawing.Size(900, 220);
            this.pnlTaskPreferences.TabIndex = 2;
            this.pnlTaskPreferences.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlTaskPreferences.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpTaskPreferences
            // 
            this.tlpTaskPreferences.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpTaskPreferences.ColumnCount = 2;
            this.tlpTaskPreferences.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpTaskPreferences.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpTaskPreferences.Controls.Add(this.lblTaskPreferencesTitle, 0, 0);
            this.tlpTaskPreferences.Controls.Add(this.lblDefaultPriority, 0, 1);
            this.tlpTaskPreferences.Controls.Add(this.cmbDefaultPriority, 1, 1);
            this.tlpTaskPreferences.Controls.Add(this.lblDefaultTaskView, 0, 2);
            this.tlpTaskPreferences.Controls.Add(this.cmbDefaultTaskView, 1, 2);
            this.tlpTaskPreferences.Controls.Add(this.chkAutomaticPriority, 0, 3);
            this.tlpTaskPreferences.Controls.Add(this.lblAutomaticPriorityDesc, 0, 4);
            this.tlpTaskPreferences.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTaskPreferences.Location = new System.Drawing.Point(0, 0);
            this.tlpTaskPreferences.Name = "tlpTaskPreferences";
            this.tlpTaskPreferences.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tlpTaskPreferences.RowCount = 5;
            this.tlpTaskPreferences.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpTaskPreferences.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpTaskPreferences.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpTaskPreferences.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpTaskPreferences.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpTaskPreferences.Size = new System.Drawing.Size(900, 220);
            this.tlpTaskPreferences.TabIndex = 0;
            // 
            // lblTaskPreferencesTitle
            // 
            this.lblTaskPreferencesTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpTaskPreferences.SetColumnSpan(this.lblTaskPreferencesTitle, 2);
            this.lblTaskPreferencesTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaskPreferencesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTaskPreferencesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblTaskPreferencesTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTaskPreferencesTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblTaskPreferencesTitle.Name = "lblTaskPreferencesTitle";
            this.lblTaskPreferencesTitle.Size = new System.Drawing.Size(868, 26);
            this.lblTaskPreferencesTitle.TabIndex = 0;
            this.lblTaskPreferencesTitle.Text = "Task Preferences";
            this.lblTaskPreferencesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDefaultPriority
            // 
            this.lblDefaultPriority.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDefaultPriority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDefaultPriority.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDefaultPriority.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblDefaultPriority.Location = new System.Drawing.Point(16, 50);
            this.lblDefaultPriority.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            this.lblDefaultPriority.Name = "lblDefaultPriority";
            this.lblDefaultPriority.Size = new System.Drawing.Size(295, 28);
            this.lblDefaultPriority.TabIndex = 1;
            this.lblDefaultPriority.Text = "Default Priority";
            this.lblDefaultPriority.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbDefaultPriority
            // 
            this.cmbDefaultPriority.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.cmbDefaultPriority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbDefaultPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDefaultPriority.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDefaultPriority.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDefaultPriority.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbDefaultPriority.FormattingEnabled = true;
            this.cmbDefaultPriority.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbDefaultPriority.Location = new System.Drawing.Point(319, 50);
            this.cmbDefaultPriority.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.cmbDefaultPriority.Name = "cmbDefaultPriority";
            this.cmbDefaultPriority.Size = new System.Drawing.Size(565, 31);
            this.cmbDefaultPriority.TabIndex = 2;
            // 
            // lblDefaultTaskView
            // 
            this.lblDefaultTaskView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDefaultTaskView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDefaultTaskView.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDefaultTaskView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblDefaultTaskView.Location = new System.Drawing.Point(16, 94);
            this.lblDefaultTaskView.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            this.lblDefaultTaskView.Name = "lblDefaultTaskView";
            this.lblDefaultTaskView.Size = new System.Drawing.Size(295, 28);
            this.lblDefaultTaskView.TabIndex = 3;
            this.lblDefaultTaskView.Text = "Default Task View";
            this.lblDefaultTaskView.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbDefaultTaskView
            // 
            this.cmbDefaultTaskView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.cmbDefaultTaskView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbDefaultTaskView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDefaultTaskView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDefaultTaskView.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDefaultTaskView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbDefaultTaskView.FormattingEnabled = true;
            this.cmbDefaultTaskView.Items.AddRange(new object[] {
            "All Tasks",
            "Pending Tasks",
            "In Progress Tasks"});
            this.cmbDefaultTaskView.Location = new System.Drawing.Point(319, 94);
            this.cmbDefaultTaskView.Margin = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.cmbDefaultTaskView.Name = "cmbDefaultTaskView";
            this.cmbDefaultTaskView.Size = new System.Drawing.Size(565, 31);
            this.cmbDefaultTaskView.TabIndex = 4;
            // 
            // chkAutomaticPriority
            // 
            this.chkAutomaticPriority.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkAutomaticPriority.Checked = true;
            this.chkAutomaticPriority.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tlpTaskPreferences.SetColumnSpan(this.chkAutomaticPriority, 2);
            this.chkAutomaticPriority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkAutomaticPriority.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkAutomaticPriority.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.chkAutomaticPriority.Location = new System.Drawing.Point(16, 134);
            this.chkAutomaticPriority.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.chkAutomaticPriority.Name = "chkAutomaticPriority";
            this.chkAutomaticPriority.Size = new System.Drawing.Size(868, 24);
            this.chkAutomaticPriority.TabIndex = 5;
            this.chkAutomaticPriority.Text = "Enable Automatic Priority Calculation";
            this.chkAutomaticPriority.UseVisualStyleBackColor = false;
            // 
            // lblAutomaticPriorityDesc
            // 
            this.lblAutomaticPriorityDesc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpTaskPreferences.SetColumnSpan(this.lblAutomaticPriorityDesc, 2);
            this.lblAutomaticPriorityDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAutomaticPriorityDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAutomaticPriorityDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblAutomaticPriorityDesc.Location = new System.Drawing.Point(32, 158);
            this.lblAutomaticPriorityDesc.Margin = new System.Windows.Forms.Padding(16, 0, 0, 4);
            this.lblAutomaticPriorityDesc.Name = "lblAutomaticPriorityDesc";
            this.lblAutomaticPriorityDesc.Size = new System.Drawing.Size(852, 46);
            this.lblAutomaticPriorityDesc.TabIndex = 6;
            this.lblAutomaticPriorityDesc.Text = "Automatically calculate task priority based on the remaining time until its deadl" +
    "ine.";
            this.lblAutomaticPriorityDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDataStorage
            // 
            this.pnlDataStorage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlDataStorage.Controls.Add(this.tlpDataStorage);
            this.pnlDataStorage.Location = new System.Drawing.Point(0, 706);
            this.pnlDataStorage.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlDataStorage.Name = "pnlDataStorage";
            this.pnlDataStorage.Size = new System.Drawing.Size(900, 210);
            this.pnlDataStorage.TabIndex = 3;
            this.pnlDataStorage.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlDataStorage.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpDataStorage
            // 
            this.tlpDataStorage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpDataStorage.ColumnCount = 1;
            this.tlpDataStorage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDataStorage.Controls.Add(this.lblDataStorageTitle, 0, 0);
            this.tlpDataStorage.Controls.Add(this.lblStorageLocation, 0, 1);
            this.tlpDataStorage.Controls.Add(this.lblStorageFormat, 0, 2);
            this.tlpDataStorage.Controls.Add(this.lblConnectionStatus, 0, 3);
            this.tlpDataStorage.Controls.Add(this.btnOpenStorageFolder, 0, 4);
            this.tlpDataStorage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDataStorage.Location = new System.Drawing.Point(0, 0);
            this.tlpDataStorage.Name = "tlpDataStorage";
            this.tlpDataStorage.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tlpDataStorage.RowCount = 5;
            this.tlpDataStorage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpDataStorage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpDataStorage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpDataStorage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpDataStorage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpDataStorage.Size = new System.Drawing.Size(900, 210);
            this.tlpDataStorage.TabIndex = 0;
            // 
            // lblDataStorageTitle
            // 
            this.lblDataStorageTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDataStorageTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDataStorageTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDataStorageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblDataStorageTitle.Location = new System.Drawing.Point(16, 12);
            this.lblDataStorageTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblDataStorageTitle.Name = "lblDataStorageTitle";
            this.lblDataStorageTitle.Size = new System.Drawing.Size(868, 26);
            this.lblDataStorageTitle.TabIndex = 0;
            this.lblDataStorageTitle.Text = "Data and Storage";
            this.lblDataStorageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStorageLocation
            // 
            this.lblStorageLocation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStorageLocation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStorageLocation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStorageLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblStorageLocation.Location = new System.Drawing.Point(16, 42);
            this.lblStorageLocation.Margin = new System.Windows.Forms.Padding(0);
            this.lblStorageLocation.Name = "lblStorageLocation";
            this.lblStorageLocation.Size = new System.Drawing.Size(868, 26);
            this.lblStorageLocation.TabIndex = 1;
            this.lblStorageLocation.Text = "Storage Location: Local Application Data";
            this.lblStorageLocation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStorageFormat
            // 
            this.lblStorageFormat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStorageFormat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStorageFormat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStorageFormat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblStorageFormat.Location = new System.Drawing.Point(19, 68);
            this.lblStorageFormat.Name = "lblStorageFormat";
            this.lblStorageFormat.Size = new System.Drawing.Size(862, 26);
            this.lblStorageFormat.TabIndex = 2;
            this.lblStorageFormat.Text = "Storage Format: JSON";
            this.lblStorageFormat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblConnectionStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConnectionStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblConnectionStatus.Location = new System.Drawing.Point(16, 94);
            this.lblConnectionStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(868, 26);
            this.lblConnectionStatus.TabIndex = 3;
            this.lblConnectionStatus.Text = "Connection Status: Local Storage";
            this.lblConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnOpenStorageFolder
            // 
            this.btnOpenStorageFolder.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnOpenStorageFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnOpenStorageFolder.CornerRadius = 8;
            this.btnOpenStorageFolder.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnOpenStorageFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenStorageFolder.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnOpenStorageFolder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnOpenStorageFolder.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnOpenStorageFolder.Location = new System.Drawing.Point(16, 140);
            this.btnOpenStorageFolder.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnOpenStorageFolder.Name = "btnOpenStorageFolder";
            this.btnOpenStorageFolder.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnOpenStorageFolder.Size = new System.Drawing.Size(200, 38);
            this.btnOpenStorageFolder.TabIndex = 4;
            this.btnOpenStorageFolder.Text = "Open Storage Folder";
            this.btnOpenStorageFolder.UseVisualStyleBackColor = false;
            // 
            // pnlAbout
            // 
            this.pnlAbout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlAbout.Controls.Add(this.tlpAbout);
            this.pnlAbout.Location = new System.Drawing.Point(0, 928);
            this.pnlAbout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlAbout.Name = "pnlAbout";
            this.pnlAbout.Size = new System.Drawing.Size(900, 190);
            this.pnlAbout.TabIndex = 4;
            this.pnlAbout.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlAbout.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpAbout
            // 
            this.tlpAbout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpAbout.ColumnCount = 1;
            this.tlpAbout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAbout.Controls.Add(this.lblAboutTitle, 0, 0);
            this.tlpAbout.Controls.Add(this.lblApplicationName, 0, 1);
            this.tlpAbout.Controls.Add(this.lblApplicationVersion, 0, 2);
            this.tlpAbout.Controls.Add(this.lblApplicationDescription, 0, 3);
            this.tlpAbout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAbout.Location = new System.Drawing.Point(0, 0);
            this.tlpAbout.Name = "tlpAbout";
            this.tlpAbout.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tlpAbout.RowCount = 4;
            this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpAbout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpAbout.Size = new System.Drawing.Size(900, 190);
            this.tlpAbout.TabIndex = 0;
            // 
            // lblAboutTitle
            // 
            this.lblAboutTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAboutTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAboutTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAboutTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblAboutTitle.Location = new System.Drawing.Point(16, 12);
            this.lblAboutTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblAboutTitle.Name = "lblAboutTitle";
            this.lblAboutTitle.Size = new System.Drawing.Size(868, 26);
            this.lblAboutTitle.TabIndex = 0;
            this.lblAboutTitle.Text = "About";
            this.lblAboutTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblApplicationName
            // 
            this.lblApplicationName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblApplicationName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblApplicationName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblApplicationName.Location = new System.Drawing.Point(16, 42);
            this.lblApplicationName.Margin = new System.Windows.Forms.Padding(0);
            this.lblApplicationName.Name = "lblApplicationName";
            this.lblApplicationName.Size = new System.Drawing.Size(868, 26);
            this.lblApplicationName.TabIndex = 1;
            this.lblApplicationName.Text = "Application Name: Student Time and Priority Management System";
            this.lblApplicationName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblApplicationVersion
            // 
            this.lblApplicationVersion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblApplicationVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationVersion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblApplicationVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblApplicationVersion.Location = new System.Drawing.Point(16, 68);
            this.lblApplicationVersion.Margin = new System.Windows.Forms.Padding(0);
            this.lblApplicationVersion.Name = "lblApplicationVersion";
            this.lblApplicationVersion.Size = new System.Drawing.Size(868, 26);
            this.lblApplicationVersion.TabIndex = 2;
            this.lblApplicationVersion.Text = "Version: 1.0.0";
            this.lblApplicationVersion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblApplicationDescription
            // 
            this.lblApplicationDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblApplicationDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApplicationDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblApplicationDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblApplicationDescription.Location = new System.Drawing.Point(16, 94);
            this.lblApplicationDescription.Margin = new System.Windows.Forms.Padding(0);
            this.lblApplicationDescription.Name = "lblApplicationDescription";
            this.lblApplicationDescription.Size = new System.Drawing.Size(868, 84);
            this.lblApplicationDescription.TabIndex = 3;
            this.lblApplicationDescription.Text = "Description: A student-focused application for organizing tasks, deadlines, and p" +
    "riorities.";
            this.lblApplicationDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlFooter.Controls.Add(this.tlpFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(24, 762);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(922, 68);
            this.pnlFooter.TabIndex = 3;
            // 
            // tlpFooter
            // 
            this.tlpFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpFooter.ColumnCount = 3;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpFooter.Controls.Add(this.btnResetDefaults, 1, 0);
            this.tlpFooter.Controls.Add(this.btnSaveSettings, 2, 0);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(0, 0);
            this.tlpFooter.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.Size = new System.Drawing.Size(922, 68);
            this.tlpFooter.TabIndex = 0;
            // 
            // btnResetDefaults
            // 
            this.btnResetDefaults.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnResetDefaults.CornerRadius = 8;
            this.btnResetDefaults.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnResetDefaults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResetDefaults.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetDefaults.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnResetDefaults.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnResetDefaults.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnResetDefaults.Location = new System.Drawing.Point(562, 6);
            this.btnResetDefaults.Margin = new System.Windows.Forms.Padding(0, 6, 12, 6);
            this.btnResetDefaults.Name = "btnResetDefaults";
            this.btnResetDefaults.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnResetDefaults.Size = new System.Drawing.Size(188, 56);
            this.btnResetDefaults.TabIndex = 0;
            this.btnResetDefaults.Text = "Reset to Defaults";
            this.btnResetDefaults.UseVisualStyleBackColor = false;
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveSettings.CornerRadius = 8;
            this.btnSaveSettings.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnSaveSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnSaveSettings.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSaveSettings.Location = new System.Drawing.Point(762, 6);
            this.btnSaveSettings.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSaveSettings.Size = new System.Drawing.Size(160, 56);
            this.btnSaveSettings.TabIndex = 1;
            this.btnSaveSettings.Text = "Save Settings";
            this.btnSaveSettings.UseVisualStyleBackColor = false;
            // 
            // FrmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ClientSize = new System.Drawing.Size(1200, 850);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "FrmSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settings";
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
            this.flpSections.ResumeLayout(false);
            this.pnlGeneralPreferences.ResumeLayout(false);
            this.tlpGeneral.ResumeLayout(false);
            this.pnlNotificationPreferences.ResumeLayout(false);
            this.tlpNotifications.ResumeLayout(false);
            this.pnlTaskPreferences.ResumeLayout(false);
            this.tlpTaskPreferences.ResumeLayout(false);
            this.pnlDataStorage.ResumeLayout(false);
            this.tlpDataStorage.ResumeLayout(false);
            this.pnlAbout.ResumeLayout(false);
            this.tlpAbout.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.tlpFooter.ResumeLayout(false);
            this.ResumeLayout(false);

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

        private System.Windows.Forms.FlowLayoutPanel flpSections;

        private System.Windows.Forms.Panel pnlGeneralPreferences;
        private System.Windows.Forms.TableLayoutPanel tlpGeneral;
        private System.Windows.Forms.Label lblGeneralPreferencesTitle;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Label lblDateFormat;
        private System.Windows.Forms.ComboBox cmbDateFormat;
        private System.Windows.Forms.Label lblStartOfWeek;
        private System.Windows.Forms.ComboBox cmbStartOfWeek;

        private System.Windows.Forms.Panel pnlNotificationPreferences;
        private System.Windows.Forms.TableLayoutPanel tlpNotifications;
        private System.Windows.Forms.Label lblNotificationPreferencesTitle;
        private System.Windows.Forms.CheckBox chkEnableNotifications;
        private System.Windows.Forms.Label lblEnableNotificationsDesc;
        private System.Windows.Forms.CheckBox chkDeadlineReminders;
        private System.Windows.Forms.Label lblDeadlineRemindersDesc;
        private System.Windows.Forms.CheckBox chkTaskCompletionNotifications;
        private System.Windows.Forms.Label lblTaskCompletionNotificationsDesc;
        private System.Windows.Forms.CheckBox chkUpcomingTaskNotifications;
        private System.Windows.Forms.Label lblUpcomingTaskNotificationsDesc;

        private System.Windows.Forms.Panel pnlTaskPreferences;
        private System.Windows.Forms.TableLayoutPanel tlpTaskPreferences;
        private System.Windows.Forms.Label lblTaskPreferencesTitle;
        private System.Windows.Forms.Label lblDefaultPriority;
        private System.Windows.Forms.ComboBox cmbDefaultPriority;
        private System.Windows.Forms.Label lblDefaultTaskView;
        private System.Windows.Forms.ComboBox cmbDefaultTaskView;
        private System.Windows.Forms.CheckBox chkAutomaticPriority;
        private System.Windows.Forms.Label lblAutomaticPriorityDesc;

        private System.Windows.Forms.Panel pnlDataStorage;
        private System.Windows.Forms.TableLayoutPanel tlpDataStorage;
        private System.Windows.Forms.Label lblDataStorageTitle;
        private System.Windows.Forms.Label lblStorageLocation;
        private System.Windows.Forms.Label lblStorageFormat;
        private System.Windows.Forms.Label lblConnectionStatus;
        private StudentTimeManagement.Forms.UI.RoundedButton btnOpenStorageFolder;

        private System.Windows.Forms.Panel pnlAbout;
        private System.Windows.Forms.TableLayoutPanel tlpAbout;
        private System.Windows.Forms.Label lblAboutTitle;
        private System.Windows.Forms.Label lblApplicationName;
        private System.Windows.Forms.Label lblApplicationVersion;
        private System.Windows.Forms.Label lblApplicationDescription;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.TableLayoutPanel tlpFooter;
        private StudentTimeManagement.Forms.UI.RoundedButton btnResetDefaults;
        private StudentTimeManagement.Forms.UI.RoundedButton btnSaveSettings;
    }
}