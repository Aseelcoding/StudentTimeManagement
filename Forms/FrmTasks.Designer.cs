namespace StudentTimeManagement.Forms
{
    partial class FrmTasks
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.pnlPageHeader = new System.Windows.Forms.Panel();
            this.tlpPageHeader = new System.Windows.Forms.TableLayoutPanel();
            this.tlpPageHeaderText = new System.Windows.Forms.TableLayoutPanel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.btnAddTask = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.tlpTaskStatistics = new System.Windows.Forms.TableLayoutPanel();
            this.pnlAllTasks = new System.Windows.Forms.Panel();
            this.tlpAllTasks = new System.Windows.Forms.TableLayoutPanel();
            this.lblAllTasksIcon = new System.Windows.Forms.Label();
            this.lblAllTasksValue = new System.Windows.Forms.Label();
            this.lblAllTasksTitle = new System.Windows.Forms.Label();
            this.pnlPendingTasks = new System.Windows.Forms.Panel();
            this.tlpPendingTasks = new System.Windows.Forms.TableLayoutPanel();
            this.lblPendingTasksIcon = new System.Windows.Forms.Label();
            this.lblPendingTasksValue = new System.Windows.Forms.Label();
            this.lblPendingTasksTitle = new System.Windows.Forms.Label();
            this.pnlInProgressTasks = new System.Windows.Forms.Panel();
            this.tlpInProgressTasks = new System.Windows.Forms.TableLayoutPanel();
            this.lblInProgressTasksIcon = new System.Windows.Forms.Label();
            this.lblInProgressTasksValue = new System.Windows.Forms.Label();
            this.lblInProgressTasksTitle = new System.Windows.Forms.Label();
            this.pnlCompletedTasks = new System.Windows.Forms.Panel();
            this.tlpCompletedTasks = new System.Windows.Forms.TableLayoutPanel();
            this.lblCompletedTasksIcon = new System.Windows.Forms.Label();
            this.lblCompletedTasksValue = new System.Windows.Forms.Label();
            this.lblCompletedTasksTitle = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.tlpFilters = new System.Windows.Forms.TableLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlSearchInput = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCategoryFilter = new System.Windows.Forms.Label();
            this.cmbCategoryFilter = new System.Windows.Forms.ComboBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblPriorityFilter = new System.Windows.Forms.Label();
            this.cmbPriorityFilter = new System.Windows.Forms.ComboBox();
            this.btnClearFilters = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.pnlTasksList = new System.Windows.Forms.Panel();
            this.dgvTasks = new System.Windows.Forms.DataGridView();
            this.colTaskTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeadline = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriority = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTasksListHeader = new System.Windows.Forms.Panel();
            this.tlpTasksListHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblTasksListTitle = new System.Windows.Forms.Label();
            this.lblTaskCount = new System.Windows.Forms.Label();
            this.pnlTaskActions = new System.Windows.Forms.Panel();
            this.tlpTaskActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnViewDetails = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnEditTask = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnDeleteTask = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.pnlSidebar.SuspendLayout();
            this.pnlNav.SuspendLayout();
            this.tlpNav.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.tlpTopBar.SuspendLayout();
            this.tlpUserInfo.SuspendLayout();
            this.pnlPageHeader.SuspendLayout();
            this.tlpPageHeader.SuspendLayout();
            this.tlpPageHeaderText.SuspendLayout();
            this.tlpTaskStatistics.SuspendLayout();
            this.pnlAllTasks.SuspendLayout();
            this.tlpAllTasks.SuspendLayout();
            this.pnlPendingTasks.SuspendLayout();
            this.tlpPendingTasks.SuspendLayout();
            this.pnlInProgressTasks.SuspendLayout();
            this.tlpInProgressTasks.SuspendLayout();
            this.pnlCompletedTasks.SuspendLayout();
            this.tlpCompletedTasks.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.tlpFilters.SuspendLayout();
            this.pnlSearchInput.SuspendLayout();
            this.pnlTasksList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTasks)).BeginInit();
            this.pnlTasksListHeader.SuspendLayout();
            this.tlpTasksListHeader.SuspendLayout();
            this.pnlTaskActions.SuspendLayout();
            this.tlpTaskActions.SuspendLayout();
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
            this.btnTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnTasks.CornerRadius = 8;
            this.btnTasks.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTasks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTasks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnTasks.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnTasks.Location = new System.Drawing.Point(0, 58);
            this.btnTasks.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnTasks.Name = "btnTasks";
            this.btnTasks.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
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
            this.pnlMain.Size = new System.Drawing.Size(1136, 850);
            this.pnlMain.TabIndex = 1;
            // 
            // tlpMain
            // 
            this.tlpMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.pnlTopBar, 0, 0);
            this.tlpMain.Controls.Add(this.pnlPageHeader, 0, 1);
            this.tlpMain.Controls.Add(this.tlpTaskStatistics, 0, 2);
            this.tlpMain.Controls.Add(this.pnlFilters, 0, 3);
            this.tlpMain.Controls.Add(this.pnlTasksList, 0, 4);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.tlpMain.RowCount = 5;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(1136, 850);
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
            this.pnlTopBar.Size = new System.Drawing.Size(1088, 54);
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
            this.tlpTopBar.Size = new System.Drawing.Size(1088, 54);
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
            this.tlpUserInfo.Size = new System.Drawing.Size(978, 54);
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
            this.lblUserName.Size = new System.Drawing.Size(978, 27);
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
            this.lblCurrentDate.Size = new System.Drawing.Size(978, 27);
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
            this.btnSettings.Location = new System.Drawing.Point(992, 10);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(0);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnSettings.Size = new System.Drawing.Size(96, 34);
            this.btnSettings.TabIndex = 1;
            this.btnSettings.Text = "Settings";
            this.btnSettings.UseVisualStyleBackColor = false;
            // 
            // pnlPageHeader
            // 
            this.pnlPageHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlPageHeader.Controls.Add(this.tlpPageHeader);
            this.pnlPageHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPageHeader.Location = new System.Drawing.Point(24, 82);
            this.pnlPageHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlPageHeader.Name = "pnlPageHeader";
            this.pnlPageHeader.Size = new System.Drawing.Size(1088, 76);
            this.pnlPageHeader.TabIndex = 1;
            // 
            // tlpPageHeader
            // 
            this.tlpPageHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpPageHeader.ColumnCount = 2;
            this.tlpPageHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPageHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlpPageHeader.Controls.Add(this.tlpPageHeaderText, 0, 0);
            this.tlpPageHeader.Controls.Add(this.btnAddTask, 1, 0);
            this.tlpPageHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPageHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpPageHeader.Name = "tlpPageHeader";
            this.tlpPageHeader.RowCount = 1;
            this.tlpPageHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPageHeader.Size = new System.Drawing.Size(1088, 76);
            this.tlpPageHeader.TabIndex = 0;
            // 
            // tlpPageHeaderText
            // 
            this.tlpPageHeaderText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpPageHeaderText.ColumnCount = 1;
            this.tlpPageHeaderText.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPageHeaderText.Controls.Add(this.lblPageTitle, 0, 0);
            this.tlpPageHeaderText.Controls.Add(this.lblPageSubtitle, 0, 1);
            this.tlpPageHeaderText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPageHeaderText.Location = new System.Drawing.Point(0, 0);
            this.tlpPageHeaderText.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPageHeaderText.Name = "tlpPageHeaderText";
            this.tlpPageHeaderText.RowCount = 2;
            this.tlpPageHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpPageHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPageHeaderText.Size = new System.Drawing.Size(908, 76);
            this.tlpPageHeaderText.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(908, 42);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "My Tasks";
            this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblPageSubtitle.Location = new System.Drawing.Point(0, 42);
            this.lblPageSubtitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(908, 34);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "Manage and organize all your tasks in one place.";
            this.lblPageSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnAddTask
            // 
            this.btnAddTask.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnAddTask.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAddTask.CornerRadius = 8;
            this.btnAddTask.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnAddTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTask.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddTask.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnAddTask.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAddTask.Location = new System.Drawing.Point(926, 16);
            this.btnAddTask.Margin = new System.Windows.Forms.Padding(0);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAddTask.Size = new System.Drawing.Size(162, 44);
            this.btnAddTask.TabIndex = 1;
            this.btnAddTask.Text = "+ Add New Task";
            this.btnAddTask.UseVisualStyleBackColor = false;
            // 
            // tlpTaskStatistics
            // 
            this.tlpTaskStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpTaskStatistics.ColumnCount = 4;
            this.tlpTaskStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTaskStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTaskStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTaskStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTaskStatistics.Controls.Add(this.pnlAllTasks, 0, 0);
            this.tlpTaskStatistics.Controls.Add(this.pnlPendingTasks, 1, 0);
            this.tlpTaskStatistics.Controls.Add(this.pnlInProgressTasks, 2, 0);
            this.tlpTaskStatistics.Controls.Add(this.pnlCompletedTasks, 3, 0);
            this.tlpTaskStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTaskStatistics.Location = new System.Drawing.Point(24, 170);
            this.tlpTaskStatistics.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlpTaskStatistics.Name = "tlpTaskStatistics";
            this.tlpTaskStatistics.RowCount = 1;
            this.tlpTaskStatistics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTaskStatistics.Size = new System.Drawing.Size(1088, 108);
            this.tlpTaskStatistics.TabIndex = 2;
            // 
            // pnlAllTasks
            // 
            this.pnlAllTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlAllTasks.Controls.Add(this.tlpAllTasks);
            this.pnlAllTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAllTasks.Location = new System.Drawing.Point(0, 0);
            this.pnlAllTasks.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlAllTasks.Name = "pnlAllTasks";
            this.pnlAllTasks.Size = new System.Drawing.Size(260, 108);
            this.pnlAllTasks.TabIndex = 0;
            this.pnlAllTasks.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlAllTasks.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpAllTasks
            // 
            this.tlpAllTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpAllTasks.ColumnCount = 1;
            this.tlpAllTasks.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAllTasks.Controls.Add(this.lblAllTasksIcon, 0, 0);
            this.tlpAllTasks.Controls.Add(this.lblAllTasksValue, 0, 1);
            this.tlpAllTasks.Controls.Add(this.lblAllTasksTitle, 0, 2);
            this.tlpAllTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAllTasks.Location = new System.Drawing.Point(0, 0);
            this.tlpAllTasks.Margin = new System.Windows.Forms.Padding(0);
            this.tlpAllTasks.Name = "tlpAllTasks";
            this.tlpAllTasks.Padding = new System.Windows.Forms.Padding(14, 8, 12, 8);
            this.tlpAllTasks.RowCount = 3;
            this.tlpAllTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpAllTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpAllTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAllTasks.Size = new System.Drawing.Size(260, 108);
            this.tlpAllTasks.TabIndex = 0;
            // 
            // lblAllTasksIcon
            // 
            this.lblAllTasksIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAllTasksIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAllTasksIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblAllTasksIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblAllTasksIcon.Location = new System.Drawing.Point(14, 8);
            this.lblAllTasksIcon.Margin = new System.Windows.Forms.Padding(0);
            this.lblAllTasksIcon.Name = "lblAllTasksIcon";
            this.lblAllTasksIcon.Size = new System.Drawing.Size(234, 24);
            this.lblAllTasksIcon.TabIndex = 0;
            this.lblAllTasksIcon.Text = "≡";
            this.lblAllTasksIcon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAllTasksValue
            // 
            this.lblAllTasksValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAllTasksValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAllTasksValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblAllTasksValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblAllTasksValue.Location = new System.Drawing.Point(14, 32);
            this.lblAllTasksValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblAllTasksValue.Name = "lblAllTasksValue";
            this.lblAllTasksValue.Size = new System.Drawing.Size(234, 42);
            this.lblAllTasksValue.TabIndex = 1;
            this.lblAllTasksValue.Text = "24";
            this.lblAllTasksValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAllTasksTitle
            // 
            this.lblAllTasksTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblAllTasksTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAllTasksTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAllTasksTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblAllTasksTitle.Location = new System.Drawing.Point(14, 74);
            this.lblAllTasksTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblAllTasksTitle.Name = "lblAllTasksTitle";
            this.lblAllTasksTitle.Size = new System.Drawing.Size(234, 26);
            this.lblAllTasksTitle.TabIndex = 2;
            this.lblAllTasksTitle.Text = "All Tasks";
            this.lblAllTasksTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPendingTasks
            // 
            this.pnlPendingTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlPendingTasks.Controls.Add(this.tlpPendingTasks);
            this.pnlPendingTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPendingTasks.Location = new System.Drawing.Point(272, 0);
            this.pnlPendingTasks.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlPendingTasks.Name = "pnlPendingTasks";
            this.pnlPendingTasks.Size = new System.Drawing.Size(260, 108);
            this.pnlPendingTasks.TabIndex = 1;
            this.pnlPendingTasks.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlPendingTasks.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpPendingTasks
            // 
            this.tlpPendingTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpPendingTasks.ColumnCount = 1;
            this.tlpPendingTasks.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPendingTasks.Controls.Add(this.lblPendingTasksIcon, 0, 0);
            this.tlpPendingTasks.Controls.Add(this.lblPendingTasksValue, 0, 1);
            this.tlpPendingTasks.Controls.Add(this.lblPendingTasksTitle, 0, 2);
            this.tlpPendingTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPendingTasks.Location = new System.Drawing.Point(0, 0);
            this.tlpPendingTasks.Margin = new System.Windows.Forms.Padding(0);
            this.tlpPendingTasks.Name = "tlpPendingTasks";
            this.tlpPendingTasks.Padding = new System.Windows.Forms.Padding(14, 8, 12, 8);
            this.tlpPendingTasks.RowCount = 3;
            this.tlpPendingTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpPendingTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpPendingTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPendingTasks.Size = new System.Drawing.Size(260, 108);
            this.tlpPendingTasks.TabIndex = 0;
            // 
            // lblPendingTasksIcon
            // 
            this.lblPendingTasksIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPendingTasksIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPendingTasksIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblPendingTasksIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(191)))), ((int)(((byte)(36)))));
            this.lblPendingTasksIcon.Location = new System.Drawing.Point(14, 8);
            this.lblPendingTasksIcon.Margin = new System.Windows.Forms.Padding(0);
            this.lblPendingTasksIcon.Name = "lblPendingTasksIcon";
            this.lblPendingTasksIcon.Size = new System.Drawing.Size(234, 24);
            this.lblPendingTasksIcon.TabIndex = 0;
            this.lblPendingTasksIcon.Text = "◷";
            this.lblPendingTasksIcon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPendingTasksValue
            // 
            this.lblPendingTasksValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPendingTasksValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPendingTasksValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPendingTasksValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblPendingTasksValue.Location = new System.Drawing.Point(14, 32);
            this.lblPendingTasksValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblPendingTasksValue.Name = "lblPendingTasksValue";
            this.lblPendingTasksValue.Size = new System.Drawing.Size(234, 42);
            this.lblPendingTasksValue.TabIndex = 1;
            this.lblPendingTasksValue.Text = "8";
            this.lblPendingTasksValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPendingTasksTitle
            // 
            this.lblPendingTasksTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPendingTasksTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPendingTasksTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPendingTasksTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblPendingTasksTitle.Location = new System.Drawing.Point(14, 74);
            this.lblPendingTasksTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPendingTasksTitle.Name = "lblPendingTasksTitle";
            this.lblPendingTasksTitle.Size = new System.Drawing.Size(234, 26);
            this.lblPendingTasksTitle.TabIndex = 2;
            this.lblPendingTasksTitle.Text = "Pending";
            this.lblPendingTasksTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlInProgressTasks
            // 
            this.pnlInProgressTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlInProgressTasks.Controls.Add(this.tlpInProgressTasks);
            this.pnlInProgressTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInProgressTasks.Location = new System.Drawing.Point(544, 0);
            this.pnlInProgressTasks.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlInProgressTasks.Name = "pnlInProgressTasks";
            this.pnlInProgressTasks.Size = new System.Drawing.Size(260, 108);
            this.pnlInProgressTasks.TabIndex = 2;
            this.pnlInProgressTasks.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlInProgressTasks.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpInProgressTasks
            // 
            this.tlpInProgressTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpInProgressTasks.ColumnCount = 1;
            this.tlpInProgressTasks.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInProgressTasks.Controls.Add(this.lblInProgressTasksIcon, 0, 0);
            this.tlpInProgressTasks.Controls.Add(this.lblInProgressTasksValue, 0, 1);
            this.tlpInProgressTasks.Controls.Add(this.lblInProgressTasksTitle, 0, 2);
            this.tlpInProgressTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpInProgressTasks.Location = new System.Drawing.Point(0, 0);
            this.tlpInProgressTasks.Margin = new System.Windows.Forms.Padding(0);
            this.tlpInProgressTasks.Name = "tlpInProgressTasks";
            this.tlpInProgressTasks.Padding = new System.Windows.Forms.Padding(14, 8, 12, 8);
            this.tlpInProgressTasks.RowCount = 3;
            this.tlpInProgressTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpInProgressTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpInProgressTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInProgressTasks.Size = new System.Drawing.Size(260, 108);
            this.tlpInProgressTasks.TabIndex = 0;
            // 
            // lblInProgressTasksIcon
            // 
            this.lblInProgressTasksIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblInProgressTasksIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInProgressTasksIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblInProgressTasksIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblInProgressTasksIcon.Location = new System.Drawing.Point(14, 8);
            this.lblInProgressTasksIcon.Margin = new System.Windows.Forms.Padding(0);
            this.lblInProgressTasksIcon.Name = "lblInProgressTasksIcon";
            this.lblInProgressTasksIcon.Size = new System.Drawing.Size(234, 24);
            this.lblInProgressTasksIcon.TabIndex = 0;
            this.lblInProgressTasksIcon.Text = "◐";
            this.lblInProgressTasksIcon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInProgressTasksValue
            // 
            this.lblInProgressTasksValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblInProgressTasksValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInProgressTasksValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblInProgressTasksValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblInProgressTasksValue.Location = new System.Drawing.Point(14, 32);
            this.lblInProgressTasksValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblInProgressTasksValue.Name = "lblInProgressTasksValue";
            this.lblInProgressTasksValue.Size = new System.Drawing.Size(234, 42);
            this.lblInProgressTasksValue.TabIndex = 1;
            this.lblInProgressTasksValue.Text = "4";
            this.lblInProgressTasksValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInProgressTasksTitle
            // 
            this.lblInProgressTasksTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblInProgressTasksTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInProgressTasksTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInProgressTasksTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblInProgressTasksTitle.Location = new System.Drawing.Point(14, 74);
            this.lblInProgressTasksTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblInProgressTasksTitle.Name = "lblInProgressTasksTitle";
            this.lblInProgressTasksTitle.Size = new System.Drawing.Size(234, 26);
            this.lblInProgressTasksTitle.TabIndex = 2;
            this.lblInProgressTasksTitle.Text = "In Progress";
            this.lblInProgressTasksTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCompletedTasks
            // 
            this.pnlCompletedTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlCompletedTasks.Controls.Add(this.tlpCompletedTasks);
            this.pnlCompletedTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCompletedTasks.Location = new System.Drawing.Point(816, 0);
            this.pnlCompletedTasks.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCompletedTasks.Name = "pnlCompletedTasks";
            this.pnlCompletedTasks.Size = new System.Drawing.Size(272, 108);
            this.pnlCompletedTasks.TabIndex = 3;
            this.pnlCompletedTasks.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlCompletedTasks.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpCompletedTasks
            // 
            this.tlpCompletedTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpCompletedTasks.ColumnCount = 1;
            this.tlpCompletedTasks.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCompletedTasks.Controls.Add(this.lblCompletedTasksIcon, 0, 0);
            this.tlpCompletedTasks.Controls.Add(this.lblCompletedTasksValue, 0, 1);
            this.tlpCompletedTasks.Controls.Add(this.lblCompletedTasksTitle, 0, 2);
            this.tlpCompletedTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCompletedTasks.Location = new System.Drawing.Point(0, 0);
            this.tlpCompletedTasks.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCompletedTasks.Name = "tlpCompletedTasks";
            this.tlpCompletedTasks.Padding = new System.Windows.Forms.Padding(14, 8, 12, 8);
            this.tlpCompletedTasks.RowCount = 3;
            this.tlpCompletedTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpCompletedTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpCompletedTasks.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCompletedTasks.Size = new System.Drawing.Size(272, 108);
            this.tlpCompletedTasks.TabIndex = 0;
            // 
            // lblCompletedTasksIcon
            // 
            this.lblCompletedTasksIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCompletedTasksIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCompletedTasksIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblCompletedTasksIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblCompletedTasksIcon.Location = new System.Drawing.Point(14, 8);
            this.lblCompletedTasksIcon.Margin = new System.Windows.Forms.Padding(0);
            this.lblCompletedTasksIcon.Name = "lblCompletedTasksIcon";
            this.lblCompletedTasksIcon.Size = new System.Drawing.Size(246, 24);
            this.lblCompletedTasksIcon.TabIndex = 0;
            this.lblCompletedTasksIcon.Text = "✓";
            this.lblCompletedTasksIcon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCompletedTasksValue
            // 
            this.lblCompletedTasksValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCompletedTasksValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCompletedTasksValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCompletedTasksValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblCompletedTasksValue.Location = new System.Drawing.Point(14, 32);
            this.lblCompletedTasksValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblCompletedTasksValue.Name = "lblCompletedTasksValue";
            this.lblCompletedTasksValue.Size = new System.Drawing.Size(246, 42);
            this.lblCompletedTasksValue.TabIndex = 1;
            this.lblCompletedTasksValue.Text = "12";
            this.lblCompletedTasksValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCompletedTasksTitle
            // 
            this.lblCompletedTasksTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCompletedTasksTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCompletedTasksTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCompletedTasksTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblCompletedTasksTitle.Location = new System.Drawing.Point(14, 74);
            this.lblCompletedTasksTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblCompletedTasksTitle.Name = "lblCompletedTasksTitle";
            this.lblCompletedTasksTitle.Size = new System.Drawing.Size(246, 26);
            this.lblCompletedTasksTitle.TabIndex = 2;
            this.lblCompletedTasksTitle.Text = "Completed";
            this.lblCompletedTasksTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFilters
            // 
            this.pnlFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlFilters.Controls.Add(this.tlpFilters);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilters.Location = new System.Drawing.Point(24, 290);
            this.pnlFilters.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Size = new System.Drawing.Size(1088, 106);
            this.pnlFilters.TabIndex = 3;
            this.pnlFilters.SizeChanged += new System.EventHandler(this.SectionPanel_SizeChanged);
            this.pnlFilters.Paint += new System.Windows.Forms.PaintEventHandler(this.SectionPanel_Paint);
            // 
            // tlpFilters
            // 
            this.tlpFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpFilters.ColumnCount = 5;
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpFilters.Controls.Add(this.lblSearch, 0, 0);
            this.tlpFilters.Controls.Add(this.pnlSearchInput, 0, 1);
            this.tlpFilters.Controls.Add(this.lblCategoryFilter, 1, 0);
            this.tlpFilters.Controls.Add(this.cmbCategoryFilter, 1, 1);
            this.tlpFilters.Controls.Add(this.lblStatusFilter, 2, 0);
            this.tlpFilters.Controls.Add(this.cmbStatusFilter, 2, 1);
            this.tlpFilters.Controls.Add(this.lblPriorityFilter, 3, 0);
            this.tlpFilters.Controls.Add(this.cmbPriorityFilter, 3, 1);
            this.tlpFilters.Controls.Add(this.btnClearFilters, 4, 1);
            this.tlpFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilters.Location = new System.Drawing.Point(0, 0);
            this.tlpFilters.Name = "tlpFilters";
            this.tlpFilters.Padding = new System.Windows.Forms.Padding(16, 20, 16, 20);
            this.tlpFilters.RowCount = 2;
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFilters.Size = new System.Drawing.Size(1088, 106);
            this.tlpFilters.TabIndex = 0;
            // 
            // lblSearch
            // 
            this.lblSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblSearch.Location = new System.Drawing.Point(16, 20);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(325, 26);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search Tasks";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // pnlSearchInput
            // 
            this.pnlSearchInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlSearchInput.Controls.Add(this.txtSearch);
            this.pnlSearchInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearchInput.Location = new System.Drawing.Point(16, 46);
            this.pnlSearchInput.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSearchInput.Name = "pnlSearchInput";
            this.pnlSearchInput.Size = new System.Drawing.Size(325, 40);
            this.pnlSearchInput.TabIndex = 1;
            this.pnlSearchInput.Paint += new System.Windows.Forms.PaintEventHandler(this.InputPanel_Paint);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.txtSearch.Location = new System.Drawing.Point(12, 11);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(278, 23);
            this.txtSearch.TabIndex = 0;
            // 
            // lblCategoryFilter
            // 
            this.lblCategoryFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCategoryFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCategoryFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCategoryFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblCategoryFilter.Location = new System.Drawing.Point(353, 20);
            this.lblCategoryFilter.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblCategoryFilter.Name = "lblCategoryFilter";
            this.lblCategoryFilter.Size = new System.Drawing.Size(167, 26);
            this.lblCategoryFilter.TabIndex = 2;
            this.lblCategoryFilter.Text = "Category";
            this.lblCategoryFilter.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbCategoryFilter
            // 
            this.cmbCategoryFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbCategoryFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoryFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategoryFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategoryFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbCategoryFilter.FormattingEnabled = true;
            this.cmbCategoryFilter.Items.AddRange(new object[] {
            "All Categories",
            "Academic",
            "Work",
            "Personal",
            "Event",
            "Organisational"});
            this.cmbCategoryFilter.Location = new System.Drawing.Point(353, 46);
            this.cmbCategoryFilter.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cmbCategoryFilter.Name = "cmbCategoryFilter";
            this.cmbCategoryFilter.Size = new System.Drawing.Size(167, 31);
            this.cmbCategoryFilter.TabIndex = 3;
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStatusFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblStatusFilter.Location = new System.Drawing.Point(532, 20);
            this.lblStatusFilter.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(167, 26);
            this.lblStatusFilter.TabIndex = 4;
            this.lblStatusFilter.Text = "Status";
            this.lblStatusFilter.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbStatusFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Items.AddRange(new object[] {
            "All Statuses",
            "Pending",
            "In Progress",
            "Completed"});
            this.cmbStatusFilter.Location = new System.Drawing.Point(532, 46);
            this.cmbStatusFilter.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(167, 31);
            this.cmbStatusFilter.TabIndex = 5;
            // 
            // lblPriorityFilter
            // 
            this.lblPriorityFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPriorityFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPriorityFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPriorityFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblPriorityFilter.Location = new System.Drawing.Point(711, 20);
            this.lblPriorityFilter.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblPriorityFilter.Name = "lblPriorityFilter";
            this.lblPriorityFilter.Size = new System.Drawing.Size(167, 26);
            this.lblPriorityFilter.TabIndex = 6;
            this.lblPriorityFilter.Text = "Priority";
            this.lblPriorityFilter.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbPriorityFilter
            // 
            this.cmbPriorityFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbPriorityFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbPriorityFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriorityFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPriorityFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPriorityFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbPriorityFilter.FormattingEnabled = true;
            this.cmbPriorityFilter.Items.AddRange(new object[] {
            "All Priorities",
            "High",
            "Medium",
            "Low"});
            this.cmbPriorityFilter.Location = new System.Drawing.Point(711, 46);
            this.cmbPriorityFilter.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cmbPriorityFilter.Name = "cmbPriorityFilter";
            this.cmbPriorityFilter.Size = new System.Drawing.Size(167, 31);
            this.cmbPriorityFilter.TabIndex = 7;
            // 
            // btnClearFilters
            // 
            this.btnClearFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnClearFilters.CornerRadius = 8;
            this.btnClearFilters.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnClearFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnClearFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnClearFilters.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnClearFilters.Location = new System.Drawing.Point(890, 46);
            this.btnClearFilters.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnClearFilters.Size = new System.Drawing.Size(182, 40);
            this.btnClearFilters.TabIndex = 8;
            this.btnClearFilters.Text = "Clear Filters";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            // 
            // pnlTasksList
            // 
            this.pnlTasksList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlTasksList.Controls.Add(this.dgvTasks);
            this.pnlTasksList.Controls.Add(this.pnlTasksListHeader);
            this.pnlTasksList.Controls.Add(this.pnlTaskActions);
            this.pnlTasksList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTasksList.Location = new System.Drawing.Point(24, 408);
            this.pnlTasksList.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTasksList.Name = "pnlTasksList";
            this.pnlTasksList.Size = new System.Drawing.Size(1088, 422);
            this.pnlTasksList.TabIndex = 4;
            this.pnlTasksList.SizeChanged += new System.EventHandler(this.SectionPanel_SizeChanged);
            this.pnlTasksList.Paint += new System.Windows.Forms.PaintEventHandler(this.SectionPanel_Paint);
            // 
            // dgvTasks
            // 
            this.dgvTasks.AllowUserToAddRows = false;
            this.dgvTasks.AllowUserToDeleteRows = false;
            this.dgvTasks.AllowUserToResizeColumns = false;
            this.dgvTasks.AllowUserToResizeRows = false;
            this.dgvTasks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTasks.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.dgvTasks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTasks.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTasks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvTasks.ColumnHeadersHeight = 44;
            this.dgvTasks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTasks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTaskTitle,
            this.colCategory,
            this.colDeadline,
            this.colPriority,
            this.colStatus});
            this.dgvTasks.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTasks.EnableHeadersVisualStyles = false;
            this.dgvTasks.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.dgvTasks.Location = new System.Drawing.Point(0, 56);
            this.dgvTasks.MultiSelect = false;
            this.dgvTasks.Name = "dgvTasks";
            this.dgvTasks.ReadOnly = true;
            this.dgvTasks.RowHeadersVisible = false;
            this.dgvTasks.RowHeadersWidth = 51;
            this.dgvTasks.RowTemplate.Height = 44;
            this.dgvTasks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvTasks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTasks.Size = new System.Drawing.Size(1088, 302);
            this.dgvTasks.TabIndex = 2;
            // 
            // colTaskTitle
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.colTaskTitle.DefaultCellStyle = dataGridViewCellStyle6;
            this.colTaskTitle.FillWeight = 38F;
            this.colTaskTitle.HeaderText = "Task Title";
            this.colTaskTitle.MinimumWidth = 6;
            this.colTaskTitle.Name = "colTaskTitle";
            this.colTaskTitle.ReadOnly = true;
            // 
            // colCategory
            // 
            this.colCategory.FillWeight = 16F;
            this.colCategory.HeaderText = "Category";
            this.colCategory.MinimumWidth = 6;
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            // 
            // colDeadline
            // 
            this.colDeadline.FillWeight = 18F;
            this.colDeadline.HeaderText = "Deadline";
            this.colDeadline.MinimumWidth = 6;
            this.colDeadline.Name = "colDeadline";
            this.colDeadline.ReadOnly = true;
            // 
            // colPriority
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colPriority.DefaultCellStyle = dataGridViewCellStyle7;
            this.colPriority.FillWeight = 14F;
            this.colPriority.HeaderText = "Priority";
            this.colPriority.MinimumWidth = 6;
            this.colPriority.Name = "colPriority";
            this.colPriority.ReadOnly = true;
            // 
            // colStatus
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colStatus.DefaultCellStyle = dataGridViewCellStyle8;
            this.colStatus.FillWeight = 14F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // pnlTasksListHeader
            // 
            this.pnlTasksListHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlTasksListHeader.Controls.Add(this.tlpTasksListHeader);
            this.pnlTasksListHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTasksListHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTasksListHeader.Name = "pnlTasksListHeader";
            this.pnlTasksListHeader.Size = new System.Drawing.Size(1088, 56);
            this.pnlTasksListHeader.TabIndex = 0;
            // 
            // tlpTasksListHeader
            // 
            this.tlpTasksListHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpTasksListHeader.ColumnCount = 2;
            this.tlpTasksListHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTasksListHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpTasksListHeader.Controls.Add(this.lblTasksListTitle, 0, 0);
            this.tlpTasksListHeader.Controls.Add(this.lblTaskCount, 1, 0);
            this.tlpTasksListHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTasksListHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpTasksListHeader.Name = "tlpTasksListHeader";
            this.tlpTasksListHeader.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tlpTasksListHeader.RowCount = 1;
            this.tlpTasksListHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTasksListHeader.Size = new System.Drawing.Size(1088, 56);
            this.tlpTasksListHeader.TabIndex = 0;
            // 
            // lblTasksListTitle
            // 
            this.lblTasksListTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTasksListTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTasksListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTasksListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblTasksListTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTasksListTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblTasksListTitle.Name = "lblTasksListTitle";
            this.lblTasksListTitle.Size = new System.Drawing.Size(916, 32);
            this.lblTasksListTitle.TabIndex = 0;
            this.lblTasksListTitle.Text = "All Tasks";
            this.lblTasksListTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTaskCount
            // 
            this.lblTaskCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTaskCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaskCount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTaskCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblTaskCount.Location = new System.Drawing.Point(932, 12);
            this.lblTaskCount.Margin = new System.Windows.Forms.Padding(0);
            this.lblTaskCount.Name = "lblTaskCount";
            this.lblTaskCount.Size = new System.Drawing.Size(140, 32);
            this.lblTaskCount.TabIndex = 1;
            this.lblTaskCount.Text = "24 tasks";
            this.lblTaskCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlTaskActions
            // 
            this.pnlTaskActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlTaskActions.Controls.Add(this.tlpTaskActions);
            this.pnlTaskActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTaskActions.Location = new System.Drawing.Point(0, 358);
            this.pnlTaskActions.Name = "pnlTaskActions";
            this.pnlTaskActions.Size = new System.Drawing.Size(1088, 64);
            this.pnlTaskActions.TabIndex = 1;
            // 
            // tlpTaskActions
            // 
            this.tlpTaskActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpTaskActions.ColumnCount = 4;
            this.tlpTaskActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpTaskActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpTaskActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpTaskActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTaskActions.Controls.Add(this.btnViewDetails, 0, 0);
            this.tlpTaskActions.Controls.Add(this.btnEditTask, 1, 0);
            this.tlpTaskActions.Controls.Add(this.btnDeleteTask, 2, 0);
            this.tlpTaskActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTaskActions.Location = new System.Drawing.Point(0, 0);
            this.tlpTaskActions.Name = "tlpTaskActions";
            this.tlpTaskActions.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this.tlpTaskActions.RowCount = 1;
            this.tlpTaskActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTaskActions.Size = new System.Drawing.Size(1088, 64);
            this.tlpTaskActions.TabIndex = 0;
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnViewDetails.CornerRadius = 8;
            this.btnViewDetails.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnViewDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnViewDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnViewDetails.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnViewDetails.Location = new System.Drawing.Point(16, 14);
            this.btnViewDetails.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnViewDetails.Size = new System.Drawing.Size(140, 36);
            this.btnViewDetails.TabIndex = 0;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnEditTask
            // 
            this.btnEditTask.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnEditTask.CornerRadius = 8;
            this.btnEditTask.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnEditTask.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEditTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditTask.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEditTask.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnEditTask.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnEditTask.Location = new System.Drawing.Point(166, 14);
            this.btnEditTask.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnEditTask.Name = "btnEditTask";
            this.btnEditTask.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnEditTask.Size = new System.Drawing.Size(100, 36);
            this.btnEditTask.TabIndex = 1;
            this.btnEditTask.Text = "Edit";
            this.btnEditTask.UseVisualStyleBackColor = false;
            // 
            // btnDeleteTask
            // 
            this.btnDeleteTask.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnDeleteTask.CornerRadius = 8;
            this.btnDeleteTask.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnDeleteTask.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDeleteTask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteTask.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteTask.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnDeleteTask.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeleteTask.Location = new System.Drawing.Point(276, 14);
            this.btnDeleteTask.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnDeleteTask.Name = "btnDeleteTask";
            this.btnDeleteTask.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnDeleteTask.Size = new System.Drawing.Size(100, 36);
            this.btnDeleteTask.TabIndex = 2;
            this.btnDeleteTask.Text = "Delete";
            this.btnDeleteTask.UseVisualStyleBackColor = false;
            // 
            // FrmTasks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ClientSize = new System.Drawing.Size(1366, 850);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "FrmTasks";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Tasks";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmTasks_Load);
            this.Resize += new System.EventHandler(this.FrmTasks_Resize);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlNav.ResumeLayout(false);
            this.tlpNav.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.tlpTopBar.ResumeLayout(false);
            this.tlpUserInfo.ResumeLayout(false);
            this.pnlPageHeader.ResumeLayout(false);
            this.tlpPageHeader.ResumeLayout(false);
            this.tlpPageHeaderText.ResumeLayout(false);
            this.tlpTaskStatistics.ResumeLayout(false);
            this.pnlAllTasks.ResumeLayout(false);
            this.tlpAllTasks.ResumeLayout(false);
            this.pnlPendingTasks.ResumeLayout(false);
            this.tlpPendingTasks.ResumeLayout(false);
            this.pnlInProgressTasks.ResumeLayout(false);
            this.tlpInProgressTasks.ResumeLayout(false);
            this.pnlCompletedTasks.ResumeLayout(false);
            this.tlpCompletedTasks.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.tlpFilters.ResumeLayout(false);
            this.pnlSearchInput.ResumeLayout(false);
            this.pnlSearchInput.PerformLayout();
            this.pnlTasksList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTasks)).EndInit();
            this.pnlTasksListHeader.ResumeLayout(false);
            this.tlpTasksListHeader.ResumeLayout(false);
            this.pnlTaskActions.ResumeLayout(false);
            this.tlpTaskActions.ResumeLayout(false);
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
        private System.Windows.Forms.Panel pnlPageHeader;
        private System.Windows.Forms.TableLayoutPanel tlpPageHeader;
        private System.Windows.Forms.TableLayoutPanel tlpPageHeaderText;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private StudentTimeManagement.Forms.UI.RoundedButton btnAddTask;
        private System.Windows.Forms.TableLayoutPanel tlpTaskStatistics;
        private System.Windows.Forms.Panel pnlAllTasks;
        private System.Windows.Forms.TableLayoutPanel tlpAllTasks;
        private System.Windows.Forms.Label lblAllTasksIcon;
        private System.Windows.Forms.Label lblAllTasksValue;
        private System.Windows.Forms.Label lblAllTasksTitle;
        private System.Windows.Forms.Panel pnlPendingTasks;
        private System.Windows.Forms.TableLayoutPanel tlpPendingTasks;
        private System.Windows.Forms.Label lblPendingTasksIcon;
        private System.Windows.Forms.Label lblPendingTasksValue;
        private System.Windows.Forms.Label lblPendingTasksTitle;
        private System.Windows.Forms.Panel pnlInProgressTasks;
        private System.Windows.Forms.TableLayoutPanel tlpInProgressTasks;
        private System.Windows.Forms.Label lblInProgressTasksIcon;
        private System.Windows.Forms.Label lblInProgressTasksValue;
        private System.Windows.Forms.Label lblInProgressTasksTitle;
        private System.Windows.Forms.Panel pnlCompletedTasks;
        private System.Windows.Forms.TableLayoutPanel tlpCompletedTasks;
        private System.Windows.Forms.Label lblCompletedTasksIcon;
        private System.Windows.Forms.Label lblCompletedTasksValue;
        private System.Windows.Forms.Label lblCompletedTasksTitle;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.TableLayoutPanel tlpFilters;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Panel pnlSearchInput;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblCategoryFilter;
        private System.Windows.Forms.ComboBox cmbCategoryFilter;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Label lblPriorityFilter;
        private System.Windows.Forms.ComboBox cmbPriorityFilter;
        private StudentTimeManagement.Forms.UI.RoundedButton btnClearFilters;
        private System.Windows.Forms.Panel pnlTasksList;
        private System.Windows.Forms.DataGridView dgvTasks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTaskTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeadline;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriority;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Panel pnlTasksListHeader;
        private System.Windows.Forms.TableLayoutPanel tlpTasksListHeader;
        private System.Windows.Forms.Label lblTasksListTitle;
        private System.Windows.Forms.Label lblTaskCount;
        private System.Windows.Forms.Panel pnlTaskActions;
        private System.Windows.Forms.TableLayoutPanel tlpTaskActions;
        private StudentTimeManagement.Forms.UI.RoundedButton btnViewDetails;
        private StudentTimeManagement.Forms.UI.RoundedButton btnEditTask;
        private StudentTimeManagement.Forms.UI.RoundedButton btnDeleteTask;
    }
}