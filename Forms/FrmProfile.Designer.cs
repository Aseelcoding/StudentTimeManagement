namespace StudentTimeManagement.Forms
{
    partial class FrmProfile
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
            this.tlpContent = new System.Windows.Forms.TableLayoutPanel();
            this.pnlProfileOverview = new System.Windows.Forms.Panel();
            this.tlpProfileOverview = new System.Windows.Forms.TableLayoutPanel();
            this.lblAvatarInitials = new System.Windows.Forms.Label();
            this.tlpProfileOverviewText = new System.Windows.Forms.TableLayoutPanel();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblUsernameProfile = new System.Windows.Forms.Label();
            this.lblStudentId = new System.Windows.Forms.Label();
            this.lblAccountStatus = new System.Windows.Forms.Label();
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPersonalInformation = new System.Windows.Forms.Panel();
            this.tlpPersonalContent = new System.Windows.Forms.TableLayoutPanel();
            this.lblPersonalInformationTitle = new System.Windows.Forms.Label();
            this.tlpPersonalFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblFullNameField = new System.Windows.Forms.Label();
            this.pnlFullNameInput = new System.Windows.Forms.Panel();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblStudentIdField = new System.Windows.Forms.Label();
            this.pnlStudentIdInput = new System.Windows.Forms.Panel();
            this.txtStudentId = new System.Windows.Forms.TextBox();
            this.lblUsernameField = new System.Windows.Forms.Label();
            this.pnlUsernameInput = new System.Windows.Forms.Panel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.tlpPersonalButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnEditProfile = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnSaveChanges = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnCancel = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.tlpRightColumn = new System.Windows.Forms.TableLayoutPanel();
            this.pnlAccountInformation = new System.Windows.Forms.Panel();
            this.tlpAccountInformation = new System.Windows.Forms.TableLayoutPanel();
            this.lblAccountInformationTitle = new System.Windows.Forms.Label();
            this.lblAccountCreatedCaption = new System.Windows.Forms.Label();
            this.lblAccountCreated = new System.Windows.Forms.Label();
            this.lblAccountStatusCaption = new System.Windows.Forms.Label();
            this.lblAccountStatusInfo = new System.Windows.Forms.Label();
            this.lblAuthenticationCaption = new System.Windows.Forms.Label();
            this.lblAuthenticationMethod = new System.Windows.Forms.Label();
            this.pnlSecurity = new System.Windows.Forms.Panel();
            this.tlpSecurityContent = new System.Windows.Forms.TableLayoutPanel();
            this.lblSecurityTitle = new System.Windows.Forms.Label();
            this.lblSecurityDescription = new System.Windows.Forms.Label();
            this.btnChangePassword = new StudentTimeManagement.Forms.UI.RoundedButton();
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
            this.tlpContent.SuspendLayout();
            this.pnlProfileOverview.SuspendLayout();
            this.tlpProfileOverview.SuspendLayout();
            this.tlpProfileOverviewText.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.pnlPersonalInformation.SuspendLayout();
            this.tlpPersonalContent.SuspendLayout();
            this.tlpPersonalFields.SuspendLayout();
            this.pnlFullNameInput.SuspendLayout();
            this.pnlStudentIdInput.SuspendLayout();
            this.pnlUsernameInput.SuspendLayout();
            this.tlpPersonalButtons.SuspendLayout();
            this.tlpRightColumn.SuspendLayout();
            this.pnlAccountInformation.SuspendLayout();
            this.tlpAccountInformation.SuspendLayout();
            this.pnlSecurity.SuspendLayout();
            this.tlpSecurityContent.SuspendLayout();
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
            this.btnProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnProfile.CornerRadius = 8;
            this.btnProfile.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnProfile.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnProfile.Location = new System.Drawing.Point(0, 196);
            this.btnProfile.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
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
            this.tlpMain.Controls.Add(this.tlpContent, 0, 2);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.tlpMain.RowCount = 3;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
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
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnSettings.CornerRadius = 8;
            this.btnSettings.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnSettings.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnSettings.Location = new System.Drawing.Point(826, 10);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(0);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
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
            this.lblPageTitle.Text = "My Profile";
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
            this.lblPageSubtitle.Text = "View and manage your personal information.";
            this.lblPageSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpContent
            // 
            this.tlpContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpContent.ColumnCount = 1;
            this.tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Controls.Add(this.pnlProfileOverview, 0, 0);
            this.tlpContent.Controls.Add(this.tlpBody, 0, 1);
            this.tlpContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContent.Location = new System.Drawing.Point(24, 158);
            this.tlpContent.Margin = new System.Windows.Forms.Padding(0);
            this.tlpContent.Name = "tlpContent";
            this.tlpContent.RowCount = 2;
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Size = new System.Drawing.Size(922, 672);
            this.tlpContent.TabIndex = 2;
            // 
            // pnlProfileOverview
            // 
            this.pnlProfileOverview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlProfileOverview.Controls.Add(this.tlpProfileOverview);
            this.pnlProfileOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProfileOverview.Location = new System.Drawing.Point(0, 0);
            this.pnlProfileOverview.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlProfileOverview.Name = "pnlProfileOverview";
            this.pnlProfileOverview.Padding = new System.Windows.Forms.Padding(20);
            this.pnlProfileOverview.Size = new System.Drawing.Size(922, 148);
            this.pnlProfileOverview.TabIndex = 0;
            this.pnlProfileOverview.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlProfileOverview.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpProfileOverview
            // 
            this.tlpProfileOverview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpProfileOverview.ColumnCount = 3;
            this.tlpProfileOverview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpProfileOverview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpProfileOverview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpProfileOverview.Controls.Add(this.lblAvatarInitials, 0, 0);
            this.tlpProfileOverview.Controls.Add(this.tlpProfileOverviewText, 1, 0);
            this.tlpProfileOverview.Controls.Add(this.lblAccountStatus, 2, 0);
            this.tlpProfileOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpProfileOverview.Location = new System.Drawing.Point(20, 20);
            this.tlpProfileOverview.Margin = new System.Windows.Forms.Padding(0);
            this.tlpProfileOverview.Name = "tlpProfileOverview";
            this.tlpProfileOverview.RowCount = 1;
            this.tlpProfileOverview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpProfileOverview.Size = new System.Drawing.Size(882, 108);
            this.tlpProfileOverview.TabIndex = 0;
            // 
            // lblAvatarInitials
            // 
            this.lblAvatarInitials.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblAvatarInitials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblAvatarInitials.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblAvatarInitials.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblAvatarInitials.Location = new System.Drawing.Point(10, 4);
            this.lblAvatarInitials.Margin = new System.Windows.Forms.Padding(0);
            this.lblAvatarInitials.Name = "lblAvatarInitials";
            this.lblAvatarInitials.Size = new System.Drawing.Size(100, 100);
            this.lblAvatarInitials.TabIndex = 0;
            this.lblAvatarInitials.Text = "AS";
            this.lblAvatarInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpProfileOverviewText
            // 
            this.tlpProfileOverviewText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpProfileOverviewText.ColumnCount = 1;
            this.tlpProfileOverviewText.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpProfileOverviewText.Controls.Add(this.lblFullName, 0, 0);
            this.tlpProfileOverviewText.Controls.Add(this.lblUsernameProfile, 0, 1);
            this.tlpProfileOverviewText.Controls.Add(this.lblStudentId, 0, 2);
            this.tlpProfileOverviewText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpProfileOverviewText.Location = new System.Drawing.Point(120, 0);
            this.tlpProfileOverviewText.Margin = new System.Windows.Forms.Padding(0);
            this.tlpProfileOverviewText.Name = "tlpProfileOverviewText";
            this.tlpProfileOverviewText.RowCount = 3;
            this.tlpProfileOverviewText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpProfileOverviewText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpProfileOverviewText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpProfileOverviewText.Size = new System.Drawing.Size(622, 108);
            this.tlpProfileOverviewText.TabIndex = 1;
            // 
            // lblFullName
            // 
            this.lblFullName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblFullName.Location = new System.Drawing.Point(0, 0);
            this.lblFullName.Margin = new System.Windows.Forms.Padding(0);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(622, 46);
            this.lblFullName.TabIndex = 0;
            this.lblFullName.Text = "Aseel Ahmed";
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUsernameProfile
            // 
            this.lblUsernameProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUsernameProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUsernameProfile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUsernameProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblUsernameProfile.Location = new System.Drawing.Point(0, 46);
            this.lblUsernameProfile.Margin = new System.Windows.Forms.Padding(0);
            this.lblUsernameProfile.Name = "lblUsernameProfile";
            this.lblUsernameProfile.Size = new System.Drawing.Size(622, 28);
            this.lblUsernameProfile.TabIndex = 1;
            this.lblUsernameProfile.Text = "Username: aseel_student";
            this.lblUsernameProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStudentId
            // 
            this.lblStudentId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStudentId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStudentId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStudentId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblStudentId.Location = new System.Drawing.Point(0, 74);
            this.lblStudentId.Margin = new System.Windows.Forms.Padding(0);
            this.lblStudentId.Name = "lblStudentId";
            this.lblStudentId.Size = new System.Drawing.Size(622, 34);
            this.lblStudentId.TabIndex = 2;
            this.lblStudentId.Text = "Student ID: 202300123";
            this.lblStudentId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAccountStatus
            // 
            this.lblAccountStatus.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblAccountStatus.AutoSize = true;
            this.lblAccountStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblAccountStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAccountStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblAccountStatus.Location = new System.Drawing.Point(805, 39);
            this.lblAccountStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblAccountStatus.Name = "lblAccountStatus";
            this.lblAccountStatus.Padding = new System.Windows.Forms.Padding(12, 5, 12, 5);
            this.lblAccountStatus.Size = new System.Drawing.Size(77, 30);
            this.lblAccountStatus.TabIndex = 2;
            this.lblAccountStatus.Text = "Active";
            // 
            // tlpBody
            // 
            this.tlpBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpBody.ColumnCount = 2;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpBody.Controls.Add(this.pnlPersonalInformation, 0, 0);
            this.tlpBody.Controls.Add(this.tlpRightColumn, 1, 0);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Location = new System.Drawing.Point(0, 160);
            this.tlpBody.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Size = new System.Drawing.Size(922, 512);
            this.tlpBody.TabIndex = 1;
            // 
            // pnlPersonalInformation
            // 
            this.pnlPersonalInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlPersonalInformation.Controls.Add(this.tlpPersonalContent);
            this.pnlPersonalInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPersonalInformation.Location = new System.Drawing.Point(0, 0);
            this.pnlPersonalInformation.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlPersonalInformation.Name = "pnlPersonalInformation";
            this.pnlPersonalInformation.Size = new System.Drawing.Size(522, 512);
            this.pnlPersonalInformation.TabIndex = 0;
            this.pnlPersonalInformation.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlPersonalInformation.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpPersonalContent
            // 
            this.tlpPersonalContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpPersonalContent.ColumnCount = 1;
            this.tlpPersonalContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPersonalContent.Controls.Add(this.lblPersonalInformationTitle, 0, 0);
            this.tlpPersonalContent.Controls.Add(this.tlpPersonalFields, 0, 1);
            this.tlpPersonalContent.Controls.Add(this.tlpPersonalButtons, 0, 2);
            this.tlpPersonalContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPersonalContent.Location = new System.Drawing.Point(0, 0);
            this.tlpPersonalContent.Name = "tlpPersonalContent";
            this.tlpPersonalContent.Padding = new System.Windows.Forms.Padding(16);
            this.tlpPersonalContent.RowCount = 3;
            this.tlpPersonalContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpPersonalContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPersonalContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpPersonalContent.Size = new System.Drawing.Size(522, 512);
            this.tlpPersonalContent.TabIndex = 0;
            // 
            // lblPersonalInformationTitle
            // 
            this.lblPersonalInformationTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPersonalInformationTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPersonalInformationTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPersonalInformationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblPersonalInformationTitle.Location = new System.Drawing.Point(16, 16);
            this.lblPersonalInformationTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPersonalInformationTitle.Name = "lblPersonalInformationTitle";
            this.lblPersonalInformationTitle.Size = new System.Drawing.Size(490, 30);
            this.lblPersonalInformationTitle.TabIndex = 0;
            this.lblPersonalInformationTitle.Text = "Personal Information";
            this.lblPersonalInformationTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpPersonalFields
            // 
            this.tlpPersonalFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpPersonalFields.ColumnCount = 1;
            this.tlpPersonalFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPersonalFields.Controls.Add(this.lblFullNameField, 0, 0);
            this.tlpPersonalFields.Controls.Add(this.pnlFullNameInput, 0, 1);
            this.tlpPersonalFields.Controls.Add(this.lblStudentIdField, 0, 2);
            this.tlpPersonalFields.Controls.Add(this.pnlStudentIdInput, 0, 3);
            this.tlpPersonalFields.Controls.Add(this.lblUsernameField, 0, 4);
            this.tlpPersonalFields.Controls.Add(this.pnlUsernameInput, 0, 5);
            this.tlpPersonalFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPersonalFields.Location = new System.Drawing.Point(16, 46);
            this.tlpPersonalFields.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPersonalFields.Name = "tlpPersonalFields";
            this.tlpPersonalFields.RowCount = 6;
            this.tlpPersonalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpPersonalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpPersonalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpPersonalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpPersonalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpPersonalFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpPersonalFields.Size = new System.Drawing.Size(490, 402);
            this.tlpPersonalFields.TabIndex = 1;
            // 
            // lblFullNameField
            // 
            this.lblFullNameField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblFullNameField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFullNameField.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFullNameField.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblFullNameField.Location = new System.Drawing.Point(0, 0);
            this.lblFullNameField.Margin = new System.Windows.Forms.Padding(0);
            this.lblFullNameField.Name = "lblFullNameField";
            this.lblFullNameField.Size = new System.Drawing.Size(490, 20);
            this.lblFullNameField.TabIndex = 0;
            this.lblFullNameField.Text = "Full Name";
            this.lblFullNameField.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFullNameInput
            // 
            this.pnlFullNameInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlFullNameInput.Controls.Add(this.txtFullName);
            this.pnlFullNameInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFullNameInput.Location = new System.Drawing.Point(0, 20);
            this.pnlFullNameInput.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFullNameInput.Name = "pnlFullNameInput";
            this.pnlFullNameInput.Padding = new System.Windows.Forms.Padding(12);
            this.pnlFullNameInput.Size = new System.Drawing.Size(490, 48);
            this.pnlFullNameInput.TabIndex = 1;
            this.pnlFullNameInput.Paint += new System.Windows.Forms.PaintEventHandler(this.InputPanel_Paint);
            // 
            // txtFullName
            // 
            this.txtFullName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.txtFullName.Location = new System.Drawing.Point(12, 12);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.ReadOnly = true;
            this.txtFullName.Size = new System.Drawing.Size(466, 23);
            this.txtFullName.TabIndex = 0;
            this.txtFullName.TabStop = false;
            this.txtFullName.Text = "Aseel Ahmed";
            // 
            // lblStudentIdField
            // 
            this.lblStudentIdField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStudentIdField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStudentIdField.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStudentIdField.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblStudentIdField.Location = new System.Drawing.Point(0, 68);
            this.lblStudentIdField.Margin = new System.Windows.Forms.Padding(0);
            this.lblStudentIdField.Name = "lblStudentIdField";
            this.lblStudentIdField.Size = new System.Drawing.Size(490, 20);
            this.lblStudentIdField.TabIndex = 2;
            this.lblStudentIdField.Text = "Student ID";
            this.lblStudentIdField.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStudentIdInput
            // 
            this.pnlStudentIdInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlStudentIdInput.Controls.Add(this.txtStudentId);
            this.pnlStudentIdInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStudentIdInput.Location = new System.Drawing.Point(0, 88);
            this.pnlStudentIdInput.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStudentIdInput.Name = "pnlStudentIdInput";
            this.pnlStudentIdInput.Padding = new System.Windows.Forms.Padding(12);
            this.pnlStudentIdInput.Size = new System.Drawing.Size(490, 48);
            this.pnlStudentIdInput.TabIndex = 3;
            this.pnlStudentIdInput.Paint += new System.Windows.Forms.PaintEventHandler(this.InputPanel_Paint);
            // 
            // txtStudentId
            // 
            this.txtStudentId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtStudentId.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStudentId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStudentId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtStudentId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.txtStudentId.Location = new System.Drawing.Point(12, 12);
            this.txtStudentId.Name = "txtStudentId";
            this.txtStudentId.ReadOnly = true;
            this.txtStudentId.Size = new System.Drawing.Size(466, 23);
            this.txtStudentId.TabIndex = 0;
            this.txtStudentId.TabStop = false;
            this.txtStudentId.Text = "202300123";
            // 
            // lblUsernameField
            // 
            this.lblUsernameField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUsernameField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUsernameField.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsernameField.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblUsernameField.Location = new System.Drawing.Point(0, 136);
            this.lblUsernameField.Margin = new System.Windows.Forms.Padding(0);
            this.lblUsernameField.Name = "lblUsernameField";
            this.lblUsernameField.Size = new System.Drawing.Size(490, 20);
            this.lblUsernameField.TabIndex = 4;
            this.lblUsernameField.Text = "Username";
            this.lblUsernameField.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlUsernameInput
            // 
            this.pnlUsernameInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlUsernameInput.Controls.Add(this.txtUsername);
            this.pnlUsernameInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUsernameInput.Location = new System.Drawing.Point(0, 156);
            this.pnlUsernameInput.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUsernameInput.Name = "pnlUsernameInput";
            this.pnlUsernameInput.Padding = new System.Windows.Forms.Padding(12);
            this.pnlUsernameInput.Size = new System.Drawing.Size(490, 246);
            this.pnlUsernameInput.TabIndex = 5;
            this.pnlUsernameInput.Paint += new System.Windows.Forms.PaintEventHandler(this.InputPanel_Paint);
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.txtUsername.Location = new System.Drawing.Point(12, 12);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.ReadOnly = true;
            this.txtUsername.Size = new System.Drawing.Size(466, 23);
            this.txtUsername.TabIndex = 0;
            this.txtUsername.TabStop = false;
            this.txtUsername.Text = "aseel_student";
            // 
            // tlpPersonalButtons
            // 
            this.tlpPersonalButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpPersonalButtons.ColumnCount = 4;
            this.tlpPersonalButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPersonalButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpPersonalButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpPersonalButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpPersonalButtons.Controls.Add(this.btnEditProfile, 1, 0);
            this.tlpPersonalButtons.Controls.Add(this.btnSaveChanges, 2, 0);
            this.tlpPersonalButtons.Controls.Add(this.btnCancel, 3, 0);
            this.tlpPersonalButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPersonalButtons.Location = new System.Drawing.Point(16, 448);
            this.tlpPersonalButtons.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPersonalButtons.Name = "tlpPersonalButtons";
            this.tlpPersonalButtons.RowCount = 1;
            this.tlpPersonalButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPersonalButtons.Size = new System.Drawing.Size(490, 48);
            this.tlpPersonalButtons.TabIndex = 2;
            // 
            // btnEditProfile
            // 
            this.btnEditProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnEditProfile.CornerRadius = 8;
            this.btnEditProfile.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnEditProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEditProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditProfile.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnEditProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnEditProfile.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnEditProfile.Location = new System.Drawing.Point(134, 4);
            this.btnEditProfile.Margin = new System.Windows.Forms.Padding(4);
            this.btnEditProfile.Name = "btnEditProfile";
            this.btnEditProfile.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnEditProfile.Size = new System.Drawing.Size(112, 40);
            this.btnEditProfile.TabIndex = 0;
            this.btnEditProfile.Text = "Edit Profile";
            this.btnEditProfile.UseVisualStyleBackColor = false;
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSaveChanges.CornerRadius = 8;
            this.btnSaveChanges.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnSaveChanges.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveChanges.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveChanges.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveChanges.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnSaveChanges.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSaveChanges.Location = new System.Drawing.Point(254, 4);
            this.btnSaveChanges.Margin = new System.Windows.Forms.Padding(4);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnSaveChanges.Size = new System.Drawing.Size(122, 40);
            this.btnSaveChanges.TabIndex = 1;
            this.btnSaveChanges.Text = "Save Changes";
            this.btnSaveChanges.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCancel.CornerRadius = 8;
            this.btnCancel.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnCancel.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnCancel.Location = new System.Drawing.Point(384, 4);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnCancel.Size = new System.Drawing.Size(102, 40);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // tlpRightColumn
            // 
            this.tlpRightColumn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpRightColumn.ColumnCount = 1;
            this.tlpRightColumn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightColumn.Controls.Add(this.pnlAccountInformation, 0, 0);
            this.tlpRightColumn.Controls.Add(this.pnlSecurity, 0, 1);
            this.tlpRightColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRightColumn.Location = new System.Drawing.Point(534, 0);
            this.tlpRightColumn.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRightColumn.Name = "tlpRightColumn";
            this.tlpRightColumn.RowCount = 2;
            this.tlpRightColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpRightColumn.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightColumn.Size = new System.Drawing.Size(388, 512);
            this.tlpRightColumn.TabIndex = 1;
            // 
            // pnlAccountInformation
            // 
            this.pnlAccountInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlAccountInformation.Controls.Add(this.tlpAccountInformation);
            this.pnlAccountInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAccountInformation.Location = new System.Drawing.Point(0, 0);
            this.pnlAccountInformation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlAccountInformation.Name = "pnlAccountInformation";
            this.pnlAccountInformation.Size = new System.Drawing.Size(388, 128);
            this.pnlAccountInformation.TabIndex = 0;
            this.pnlAccountInformation.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlAccountInformation.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpAccountInformation
            // 
            this.tlpAccountInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpAccountInformation.ColumnCount = 2;
            this.tlpAccountInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpAccountInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAccountInformation.Controls.Add(this.lblAccountInformationTitle, 0, 0);
            this.tlpAccountInformation.Controls.Add(this.lblAccountCreatedCaption, 0, 1);
            this.tlpAccountInformation.Controls.Add(this.lblAccountCreated, 1, 1);
            this.tlpAccountInformation.Controls.Add(this.lblAccountStatusCaption, 0, 2);
            this.tlpAccountInformation.Controls.Add(this.lblAccountStatusInfo, 1, 2);
            this.tlpAccountInformation.Controls.Add(this.lblAuthenticationCaption, 0, 3);
            this.tlpAccountInformation.Controls.Add(this.lblAuthenticationMethod, 1, 3);
            this.tlpAccountInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAccountInformation.Location = new System.Drawing.Point(0, 0);
            this.tlpAccountInformation.Name = "tlpAccountInformation";
            this.tlpAccountInformation.Padding = new System.Windows.Forms.Padding(12);
            this.tlpAccountInformation.RowCount = 4;
            this.tlpAccountInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpAccountInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpAccountInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpAccountInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAccountInformation.Size = new System.Drawing.Size(388, 128);
            this.tlpAccountInformation.TabIndex = 0;
            // 
            // lblAccountInformationTitle
            // 
            this.lblAccountInformationTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpAccountInformation.SetColumnSpan(this.lblAccountInformationTitle, 2);
            this.lblAccountInformationTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAccountInformationTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAccountInformationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblAccountInformationTitle.Location = new System.Drawing.Point(12, 12);
            this.lblAccountInformationTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblAccountInformationTitle.Name = "lblAccountInformationTitle";
            this.lblAccountInformationTitle.Size = new System.Drawing.Size(364, 24);
            this.lblAccountInformationTitle.TabIndex = 0;
            this.lblAccountInformationTitle.Text = "Account Information";
            this.lblAccountInformationTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAccountCreatedCaption
            // 
            this.lblAccountCreatedCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAccountCreatedCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAccountCreatedCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAccountCreatedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblAccountCreatedCaption.Location = new System.Drawing.Point(12, 36);
            this.lblAccountCreatedCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblAccountCreatedCaption.Name = "lblAccountCreatedCaption";
            this.lblAccountCreatedCaption.Size = new System.Drawing.Size(110, 24);
            this.lblAccountCreatedCaption.TabIndex = 1;
            this.lblAccountCreatedCaption.Text = "Account Created";
            this.lblAccountCreatedCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAccountCreated
            // 
            this.lblAccountCreated.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAccountCreated.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAccountCreated.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAccountCreated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblAccountCreated.Location = new System.Drawing.Point(122, 36);
            this.lblAccountCreated.Margin = new System.Windows.Forms.Padding(0);
            this.lblAccountCreated.Name = "lblAccountCreated";
            this.lblAccountCreated.Size = new System.Drawing.Size(254, 24);
            this.lblAccountCreated.TabIndex = 2;
            this.lblAccountCreated.Text = "December 10, 2026";
            this.lblAccountCreated.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAccountStatusCaption
            // 
            this.lblAccountStatusCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAccountStatusCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAccountStatusCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAccountStatusCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblAccountStatusCaption.Location = new System.Drawing.Point(12, 60);
            this.lblAccountStatusCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblAccountStatusCaption.Name = "lblAccountStatusCaption";
            this.lblAccountStatusCaption.Size = new System.Drawing.Size(110, 24);
            this.lblAccountStatusCaption.TabIndex = 3;
            this.lblAccountStatusCaption.Text = "Account Status";
            this.lblAccountStatusCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAccountStatusInfo
            // 
            this.lblAccountStatusInfo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAccountStatusInfo.AutoSize = true;
            this.lblAccountStatusInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblAccountStatusInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAccountStatusInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblAccountStatusInfo.Location = new System.Drawing.Point(122, 60);
            this.lblAccountStatusInfo.Margin = new System.Windows.Forms.Padding(0);
            this.lblAccountStatusInfo.Name = "lblAccountStatusInfo";
            this.lblAccountStatusInfo.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.lblAccountStatusInfo.Size = new System.Drawing.Size(73, 24);
            this.lblAccountStatusInfo.TabIndex = 4;
            this.lblAccountStatusInfo.Text = "Active";
            // 
            // lblAuthenticationCaption
            // 
            this.lblAuthenticationCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAuthenticationCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuthenticationCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAuthenticationCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblAuthenticationCaption.Location = new System.Drawing.Point(12, 84);
            this.lblAuthenticationCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblAuthenticationCaption.Name = "lblAuthenticationCaption";
            this.lblAuthenticationCaption.Size = new System.Drawing.Size(110, 32);
            this.lblAuthenticationCaption.TabIndex = 5;
            this.lblAuthenticationCaption.Text = "Authentication";
            this.lblAuthenticationCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAuthenticationMethod
            // 
            this.lblAuthenticationMethod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAuthenticationMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuthenticationMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAuthenticationMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblAuthenticationMethod.Location = new System.Drawing.Point(122, 84);
            this.lblAuthenticationMethod.Margin = new System.Windows.Forms.Padding(0);
            this.lblAuthenticationMethod.Name = "lblAuthenticationMethod";
            this.lblAuthenticationMethod.Size = new System.Drawing.Size(254, 32);
            this.lblAuthenticationMethod.TabIndex = 6;
            this.lblAuthenticationMethod.Text = "Username and Password";
            this.lblAuthenticationMethod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSecurity
            // 
            this.pnlSecurity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlSecurity.Controls.Add(this.tlpSecurityContent);
            this.pnlSecurity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSecurity.Location = new System.Drawing.Point(0, 140);
            this.pnlSecurity.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSecurity.Name = "pnlSecurity";
            this.pnlSecurity.Size = new System.Drawing.Size(388, 372);
            this.pnlSecurity.TabIndex = 1;
            this.pnlSecurity.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlSecurity.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpSecurityContent
            // 
            this.tlpSecurityContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpSecurityContent.ColumnCount = 1;
            this.tlpSecurityContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSecurityContent.Controls.Add(this.lblSecurityTitle, 0, 0);
            this.tlpSecurityContent.Controls.Add(this.lblSecurityDescription, 0, 1);
            this.tlpSecurityContent.Controls.Add(this.btnChangePassword, 0, 2);
            this.tlpSecurityContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSecurityContent.Location = new System.Drawing.Point(0, 0);
            this.tlpSecurityContent.Name = "tlpSecurityContent";
            this.tlpSecurityContent.Padding = new System.Windows.Forms.Padding(12);
            this.tlpSecurityContent.RowCount = 3;
            this.tlpSecurityContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpSecurityContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSecurityContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpSecurityContent.Size = new System.Drawing.Size(388, 372);
            this.tlpSecurityContent.TabIndex = 0;
            // 
            // lblSecurityTitle
            // 
            this.lblSecurityTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSecurityTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSecurityTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSecurityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblSecurityTitle.Location = new System.Drawing.Point(12, 12);
            this.lblSecurityTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblSecurityTitle.Name = "lblSecurityTitle";
            this.lblSecurityTitle.Size = new System.Drawing.Size(364, 30);
            this.lblSecurityTitle.TabIndex = 0;
            this.lblSecurityTitle.Text = "Security";
            this.lblSecurityTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSecurityDescription
            // 
            this.lblSecurityDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSecurityDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSecurityDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSecurityDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblSecurityDescription.Location = new System.Drawing.Point(12, 42);
            this.lblSecurityDescription.Margin = new System.Windows.Forms.Padding(0);
            this.lblSecurityDescription.Name = "lblSecurityDescription";
            this.lblSecurityDescription.Size = new System.Drawing.Size(364, 272);
            this.lblSecurityDescription.TabIndex = 1;
            this.lblSecurityDescription.Text = "Keep your account secure by updating your password regularly.";
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnChangePassword.CornerRadius = 8;
            this.btnChangePassword.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnChangePassword.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnChangePassword.Location = new System.Drawing.Point(12, 317);
            this.btnChangePassword.Margin = new System.Windows.Forms.Padding(0);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnChangePassword.Size = new System.Drawing.Size(170, 40);
            this.btnChangePassword.TabIndex = 2;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            // 
            // FrmProfile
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
            this.Name = "FrmProfile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Profile";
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
            this.tlpContent.ResumeLayout(false);
            this.pnlProfileOverview.ResumeLayout(false);
            this.tlpProfileOverview.ResumeLayout(false);
            this.tlpProfileOverview.PerformLayout();
            this.tlpProfileOverviewText.ResumeLayout(false);
            this.tlpBody.ResumeLayout(false);
            this.pnlPersonalInformation.ResumeLayout(false);
            this.tlpPersonalContent.ResumeLayout(false);
            this.tlpPersonalFields.ResumeLayout(false);
            this.pnlFullNameInput.ResumeLayout(false);
            this.pnlFullNameInput.PerformLayout();
            this.pnlStudentIdInput.ResumeLayout(false);
            this.pnlStudentIdInput.PerformLayout();
            this.pnlUsernameInput.ResumeLayout(false);
            this.pnlUsernameInput.PerformLayout();
            this.tlpPersonalButtons.ResumeLayout(false);
            this.tlpRightColumn.ResumeLayout(false);
            this.pnlAccountInformation.ResumeLayout(false);
            this.tlpAccountInformation.ResumeLayout(false);
            this.tlpAccountInformation.PerformLayout();
            this.pnlSecurity.ResumeLayout(false);
            this.tlpSecurityContent.ResumeLayout(false);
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

        private System.Windows.Forms.TableLayoutPanel tlpContent;
        private System.Windows.Forms.Panel pnlProfileOverview;
        private System.Windows.Forms.TableLayoutPanel tlpProfileOverview;
        private System.Windows.Forms.Label lblAvatarInitials;
        private System.Windows.Forms.TableLayoutPanel tlpProfileOverviewText;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblUsernameProfile;
        private System.Windows.Forms.Label lblStudentId;
        private System.Windows.Forms.Label lblAccountStatus;

        private System.Windows.Forms.TableLayoutPanel tlpBody;

        private System.Windows.Forms.Panel pnlPersonalInformation;
        private System.Windows.Forms.TableLayoutPanel tlpPersonalContent;
        private System.Windows.Forms.Label lblPersonalInformationTitle;
        private System.Windows.Forms.TableLayoutPanel tlpPersonalFields;
        private System.Windows.Forms.Label lblFullNameField;
        private System.Windows.Forms.Panel pnlFullNameInput;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblStudentIdField;
        private System.Windows.Forms.Panel pnlStudentIdInput;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Label lblUsernameField;
        private System.Windows.Forms.Panel pnlUsernameInput;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TableLayoutPanel tlpPersonalButtons;
        private StudentTimeManagement.Forms.UI.RoundedButton btnEditProfile;
        private StudentTimeManagement.Forms.UI.RoundedButton btnSaveChanges;
        private StudentTimeManagement.Forms.UI.RoundedButton btnCancel;

        private System.Windows.Forms.TableLayoutPanel tlpRightColumn;
        private System.Windows.Forms.Panel pnlAccountInformation;
        private System.Windows.Forms.TableLayoutPanel tlpAccountInformation;
        private System.Windows.Forms.Label lblAccountInformationTitle;
        private System.Windows.Forms.Label lblAccountCreatedCaption;
        private System.Windows.Forms.Label lblAccountCreated;
        private System.Windows.Forms.Label lblAccountStatusCaption;
        private System.Windows.Forms.Label lblAccountStatusInfo;
        private System.Windows.Forms.Label lblAuthenticationCaption;
        private System.Windows.Forms.Label lblAuthenticationMethod;

        private System.Windows.Forms.Panel pnlSecurity;
        private System.Windows.Forms.TableLayoutPanel tlpSecurityContent;
        private System.Windows.Forms.Label lblSecurityTitle;
        private System.Windows.Forms.Label lblSecurityDescription;
        private StudentTimeManagement.Forms.UI.RoundedButton btnChangePassword;
    }
}