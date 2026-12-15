using System;
using System.Drawing;

namespace StudentTimeManagement.Forms
{
    partial class FrmReminders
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.btnAddReminder = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.tlpSummaryCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTotalRemindersCard = new System.Windows.Forms.Panel();
            this.tlpTotalRemindersCard = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotalReminders = new System.Windows.Forms.Label();
            this.lblTotalRemindersCaption = new System.Windows.Forms.Label();
            this.pnlActiveRemindersCard = new System.Windows.Forms.Panel();
            this.tlpActiveRemindersCard = new System.Windows.Forms.TableLayoutPanel();
            this.lblActiveReminders = new System.Windows.Forms.Label();
            this.lblActiveRemindersCaption = new System.Windows.Forms.Label();
            this.pnlUpcomingRemindersCard = new System.Windows.Forms.Panel();
            this.tlpUpcomingRemindersCard = new System.Windows.Forms.TableLayoutPanel();
            this.lblUpcomingReminders = new System.Windows.Forms.Label();
            this.lblUpcomingRemindersCaption = new System.Windows.Forms.Label();
            this.pnlInactiveRemindersCard = new System.Windows.Forms.Panel();
            this.tlpInactiveRemindersCard = new System.Windows.Forms.TableLayoutPanel();
            this.lblInactiveReminders = new System.Windows.Forms.Label();
            this.lblInactiveRemindersCaption = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.tlpFilters = new System.Windows.Forms.TableLayoutPanel();
            this.lblSearchCaption = new System.Windows.Forms.Label();
            this.lblStatusFilterCaption = new System.Windows.Forms.Label();
            this.lblTypeFilterCaption = new System.Windows.Forms.Label();
            this.pnlSearchInput = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.cmbTypeFilter = new System.Windows.Forms.ComboBox();
            this.btnClearFilters = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.pnlRemindersTable = new System.Windows.Forms.Panel();
            this.dgvReminders = new System.Windows.Forms.DataGridView();
            this.colReminderTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRelatedTask = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReminderTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReminderType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReminderStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlEmptyState = new System.Windows.Forms.Panel();
            this.lblEmptyStateTitle = new System.Windows.Forms.Label();
            this.lblEmptyStateSubtitle = new System.Windows.Forms.Label();
            this.pnlReminderInformation = new System.Windows.Forms.Panel();
            this.tlpReminderInformation = new System.Windows.Forms.TableLayoutPanel();
            this.lblReminderInformationTitle = new System.Windows.Forms.Label();
            this.lblReminderInformationDescription = new System.Windows.Forms.Label();
            this.lblReminderInfoBullet1 = new System.Windows.Forms.Label();
            this.lblReminderInfoBullet2 = new System.Windows.Forms.Label();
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
            this.pnlSummary.SuspendLayout();
            this.tlpSummaryCards.SuspendLayout();
            this.pnlTotalRemindersCard.SuspendLayout();
            this.tlpTotalRemindersCard.SuspendLayout();
            this.pnlActiveRemindersCard.SuspendLayout();
            this.tlpActiveRemindersCard.SuspendLayout();
            this.pnlUpcomingRemindersCard.SuspendLayout();
            this.tlpUpcomingRemindersCard.SuspendLayout();
            this.pnlInactiveRemindersCard.SuspendLayout();
            this.tlpInactiveRemindersCard.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.tlpFilters.SuspendLayout();
            this.pnlSearchInput.SuspendLayout();
            this.pnlRemindersTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReminders)).BeginInit();
            this.pnlEmptyState.SuspendLayout();
            this.pnlReminderInformation.SuspendLayout();
            this.tlpReminderInformation.SuspendLayout();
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
            this.btnReminders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnReminders.CornerRadius = 8;
            this.btnReminders.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReminders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReminders.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReminders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnReminders.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnReminders.Location = new System.Drawing.Point(0, 150);
            this.btnReminders.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnReminders.Name = "btnReminders";
            this.btnReminders.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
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
            this.tlpMain.Controls.Add(this.pnlSummary, 0, 2);
            this.tlpMain.Controls.Add(this.pnlFilters, 0, 3);
            this.tlpMain.Controls.Add(this.pnlRemindersTable, 0, 4);
            this.tlpMain.Controls.Add(this.pnlReminderInformation, 0, 5);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.tlpMain.RowCount = 6;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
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
            this.pnlHeader.Size = new System.Drawing.Size(922, 68);
            this.pnlHeader.TabIndex = 1;
            // 
            // tlpHeader
            // 
            this.tlpHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpHeader.ColumnCount = 2;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlpHeader.Controls.Add(this.tlpHeaderText, 0, 0);
            this.tlpHeader.Controls.Add(this.btnAddReminder, 1, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(922, 68);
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
            this.tlpHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderText.Size = new System.Drawing.Size(742, 68);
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
            this.lblPageTitle.Size = new System.Drawing.Size(742, 40);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Reminders";
            this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPageSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblPageSubtitle.Location = new System.Drawing.Point(0, 40);
            this.lblPageSubtitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(742, 28);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "Manage and review reminders for your upcoming tasks.";
            this.lblPageSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnAddReminder
            // 
            this.btnAddReminder.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnAddReminder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAddReminder.CornerRadius = 8;
            this.btnAddReminder.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnAddReminder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddReminder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddReminder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnAddReminder.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAddReminder.Location = new System.Drawing.Point(750, 14);
            this.btnAddReminder.Margin = new System.Windows.Forms.Padding(0);
            this.btnAddReminder.Name = "btnAddReminder";
            this.btnAddReminder.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAddReminder.Size = new System.Drawing.Size(172, 40);
            this.btnAddReminder.TabIndex = 1;
            this.btnAddReminder.Text = "Add Reminder";
            this.btnAddReminder.UseVisualStyleBackColor = false;
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlSummary.Controls.Add(this.tlpSummaryCards);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummary.Location = new System.Drawing.Point(24, 162);
            this.pnlSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(922, 78);
            this.pnlSummary.TabIndex = 2;
            // 
            // tlpSummaryCards
            // 
            this.tlpSummaryCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpSummaryCards.ColumnCount = 4;
            this.tlpSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpSummaryCards.Controls.Add(this.pnlTotalRemindersCard, 0, 0);
            this.tlpSummaryCards.Controls.Add(this.pnlActiveRemindersCard, 1, 0);
            this.tlpSummaryCards.Controls.Add(this.pnlUpcomingRemindersCard, 2, 0);
            this.tlpSummaryCards.Controls.Add(this.pnlInactiveRemindersCard, 3, 0);
            this.tlpSummaryCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSummaryCards.Location = new System.Drawing.Point(0, 0);
            this.tlpSummaryCards.Name = "tlpSummaryCards";
            this.tlpSummaryCards.RowCount = 1;
            this.tlpSummaryCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSummaryCards.Size = new System.Drawing.Size(922, 78);
            this.tlpSummaryCards.TabIndex = 0;
            // 
            // pnlTotalRemindersCard
            // 
            this.pnlTotalRemindersCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlTotalRemindersCard.Controls.Add(this.tlpTotalRemindersCard);
            this.pnlTotalRemindersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalRemindersCard.Location = new System.Drawing.Point(0, 0);
            this.pnlTotalRemindersCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlTotalRemindersCard.Name = "pnlTotalRemindersCard";
            this.pnlTotalRemindersCard.Size = new System.Drawing.Size(218, 78);
            this.pnlTotalRemindersCard.TabIndex = 0;
            this.pnlTotalRemindersCard.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlTotalRemindersCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpTotalRemindersCard
            // 
            this.tlpTotalRemindersCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpTotalRemindersCard.ColumnCount = 1;
            this.tlpTotalRemindersCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTotalRemindersCard.Controls.Add(this.lblTotalReminders, 0, 0);
            this.tlpTotalRemindersCard.Controls.Add(this.lblTotalRemindersCaption, 0, 1);
            this.tlpTotalRemindersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTotalRemindersCard.Location = new System.Drawing.Point(0, 0);
            this.tlpTotalRemindersCard.Name = "tlpTotalRemindersCard";
            this.tlpTotalRemindersCard.Padding = new System.Windows.Forms.Padding(16, 8, 12, 8);
            this.tlpTotalRemindersCard.RowCount = 2;
            this.tlpTotalRemindersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpTotalRemindersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTotalRemindersCard.Size = new System.Drawing.Size(218, 78);
            this.tlpTotalRemindersCard.TabIndex = 0;
            // 
            // lblTotalReminders
            // 
            this.lblTotalReminders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalReminders.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalReminders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTotalReminders.Location = new System.Drawing.Point(16, 8);
            this.lblTotalReminders.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalReminders.Name = "lblTotalReminders";
            this.lblTotalReminders.Size = new System.Drawing.Size(190, 42);
            this.lblTotalReminders.TabIndex = 0;
            this.lblTotalReminders.Text = "8";
            this.lblTotalReminders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalRemindersCaption
            // 
            this.lblTotalRemindersCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTotalRemindersCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalRemindersCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTotalRemindersCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblTotalRemindersCaption.Location = new System.Drawing.Point(16, 50);
            this.lblTotalRemindersCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalRemindersCaption.Name = "lblTotalRemindersCaption";
            this.lblTotalRemindersCaption.Size = new System.Drawing.Size(190, 20);
            this.lblTotalRemindersCaption.TabIndex = 1;
            this.lblTotalRemindersCaption.Text = "Total Reminders";
            this.lblTotalRemindersCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlActiveRemindersCard
            // 
            this.pnlActiveRemindersCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlActiveRemindersCard.Controls.Add(this.tlpActiveRemindersCard);
            this.pnlActiveRemindersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActiveRemindersCard.Location = new System.Drawing.Point(230, 0);
            this.pnlActiveRemindersCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlActiveRemindersCard.Name = "pnlActiveRemindersCard";
            this.pnlActiveRemindersCard.Size = new System.Drawing.Size(218, 78);
            this.pnlActiveRemindersCard.TabIndex = 1;
            this.pnlActiveRemindersCard.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlActiveRemindersCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpActiveRemindersCard
            // 
            this.tlpActiveRemindersCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpActiveRemindersCard.ColumnCount = 1;
            this.tlpActiveRemindersCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpActiveRemindersCard.Controls.Add(this.lblActiveReminders, 0, 0);
            this.tlpActiveRemindersCard.Controls.Add(this.lblActiveRemindersCaption, 0, 1);
            this.tlpActiveRemindersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpActiveRemindersCard.Location = new System.Drawing.Point(0, 0);
            this.tlpActiveRemindersCard.Name = "tlpActiveRemindersCard";
            this.tlpActiveRemindersCard.Padding = new System.Windows.Forms.Padding(16, 8, 12, 8);
            this.tlpActiveRemindersCard.RowCount = 2;
            this.tlpActiveRemindersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpActiveRemindersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpActiveRemindersCard.Size = new System.Drawing.Size(218, 78);
            this.tlpActiveRemindersCard.TabIndex = 0;
            // 
            // lblActiveReminders
            // 
            this.lblActiveReminders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblActiveReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActiveReminders.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblActiveReminders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblActiveReminders.Location = new System.Drawing.Point(16, 8);
            this.lblActiveReminders.Margin = new System.Windows.Forms.Padding(0);
            this.lblActiveReminders.Name = "lblActiveReminders";
            this.lblActiveReminders.Size = new System.Drawing.Size(190, 42);
            this.lblActiveReminders.TabIndex = 0;
            this.lblActiveReminders.Text = "6";
            this.lblActiveReminders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblActiveRemindersCaption
            // 
            this.lblActiveRemindersCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblActiveRemindersCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActiveRemindersCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblActiveRemindersCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblActiveRemindersCaption.Location = new System.Drawing.Point(16, 50);
            this.lblActiveRemindersCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblActiveRemindersCaption.Name = "lblActiveRemindersCaption";
            this.lblActiveRemindersCaption.Size = new System.Drawing.Size(190, 20);
            this.lblActiveRemindersCaption.TabIndex = 1;
            this.lblActiveRemindersCaption.Text = "Active";
            this.lblActiveRemindersCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlUpcomingRemindersCard
            // 
            this.pnlUpcomingRemindersCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlUpcomingRemindersCard.Controls.Add(this.tlpUpcomingRemindersCard);
            this.pnlUpcomingRemindersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUpcomingRemindersCard.Location = new System.Drawing.Point(460, 0);
            this.pnlUpcomingRemindersCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlUpcomingRemindersCard.Name = "pnlUpcomingRemindersCard";
            this.pnlUpcomingRemindersCard.Size = new System.Drawing.Size(218, 78);
            this.pnlUpcomingRemindersCard.TabIndex = 2;
            this.pnlUpcomingRemindersCard.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlUpcomingRemindersCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpUpcomingRemindersCard
            // 
            this.tlpUpcomingRemindersCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpUpcomingRemindersCard.ColumnCount = 1;
            this.tlpUpcomingRemindersCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpUpcomingRemindersCard.Controls.Add(this.lblUpcomingReminders, 0, 0);
            this.tlpUpcomingRemindersCard.Controls.Add(this.lblUpcomingRemindersCaption, 0, 1);
            this.tlpUpcomingRemindersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpUpcomingRemindersCard.Location = new System.Drawing.Point(0, 0);
            this.tlpUpcomingRemindersCard.Name = "tlpUpcomingRemindersCard";
            this.tlpUpcomingRemindersCard.Padding = new System.Windows.Forms.Padding(16, 8, 12, 8);
            this.tlpUpcomingRemindersCard.RowCount = 2;
            this.tlpUpcomingRemindersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpUpcomingRemindersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpUpcomingRemindersCard.Size = new System.Drawing.Size(218, 78);
            this.tlpUpcomingRemindersCard.TabIndex = 0;
            // 
            // lblUpcomingReminders
            // 
            this.lblUpcomingReminders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUpcomingReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUpcomingReminders.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblUpcomingReminders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(191)))), ((int)(((byte)(36)))));
            this.lblUpcomingReminders.Location = new System.Drawing.Point(16, 8);
            this.lblUpcomingReminders.Margin = new System.Windows.Forms.Padding(0);
            this.lblUpcomingReminders.Name = "lblUpcomingReminders";
            this.lblUpcomingReminders.Size = new System.Drawing.Size(190, 42);
            this.lblUpcomingReminders.TabIndex = 0;
            this.lblUpcomingReminders.Text = "4";
            this.lblUpcomingReminders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUpcomingRemindersCaption
            // 
            this.lblUpcomingRemindersCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUpcomingRemindersCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUpcomingRemindersCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUpcomingRemindersCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblUpcomingRemindersCaption.Location = new System.Drawing.Point(16, 50);
            this.lblUpcomingRemindersCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblUpcomingRemindersCaption.Name = "lblUpcomingRemindersCaption";
            this.lblUpcomingRemindersCaption.Size = new System.Drawing.Size(190, 20);
            this.lblUpcomingRemindersCaption.TabIndex = 1;
            this.lblUpcomingRemindersCaption.Text = "Upcoming";
            this.lblUpcomingRemindersCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlInactiveRemindersCard
            // 
            this.pnlInactiveRemindersCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlInactiveRemindersCard.Controls.Add(this.tlpInactiveRemindersCard);
            this.pnlInactiveRemindersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInactiveRemindersCard.Location = new System.Drawing.Point(690, 0);
            this.pnlInactiveRemindersCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlInactiveRemindersCard.Name = "pnlInactiveRemindersCard";
            this.pnlInactiveRemindersCard.Size = new System.Drawing.Size(232, 78);
            this.pnlInactiveRemindersCard.TabIndex = 3;
            this.pnlInactiveRemindersCard.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlInactiveRemindersCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpInactiveRemindersCard
            // 
            this.tlpInactiveRemindersCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpInactiveRemindersCard.ColumnCount = 1;
            this.tlpInactiveRemindersCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInactiveRemindersCard.Controls.Add(this.lblInactiveReminders, 0, 0);
            this.tlpInactiveRemindersCard.Controls.Add(this.lblInactiveRemindersCaption, 0, 1);
            this.tlpInactiveRemindersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpInactiveRemindersCard.Location = new System.Drawing.Point(0, 0);
            this.tlpInactiveRemindersCard.Name = "tlpInactiveRemindersCard";
            this.tlpInactiveRemindersCard.Padding = new System.Windows.Forms.Padding(16, 8, 12, 8);
            this.tlpInactiveRemindersCard.RowCount = 2;
            this.tlpInactiveRemindersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpInactiveRemindersCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInactiveRemindersCard.Size = new System.Drawing.Size(232, 78);
            this.tlpInactiveRemindersCard.TabIndex = 0;
            // 
            // lblInactiveReminders
            // 
            this.lblInactiveReminders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblInactiveReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInactiveReminders.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblInactiveReminders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblInactiveReminders.Location = new System.Drawing.Point(16, 8);
            this.lblInactiveReminders.Margin = new System.Windows.Forms.Padding(0);
            this.lblInactiveReminders.Name = "lblInactiveReminders";
            this.lblInactiveReminders.Size = new System.Drawing.Size(204, 42);
            this.lblInactiveReminders.TabIndex = 0;
            this.lblInactiveReminders.Text = "2";
            this.lblInactiveReminders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInactiveRemindersCaption
            // 
            this.lblInactiveRemindersCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblInactiveRemindersCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInactiveRemindersCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInactiveRemindersCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblInactiveRemindersCaption.Location = new System.Drawing.Point(16, 50);
            this.lblInactiveRemindersCaption.Margin = new System.Windows.Forms.Padding(0);
            this.lblInactiveRemindersCaption.Name = "lblInactiveRemindersCaption";
            this.lblInactiveRemindersCaption.Size = new System.Drawing.Size(204, 20);
            this.lblInactiveRemindersCaption.TabIndex = 1;
            this.lblInactiveRemindersCaption.Text = "Inactive";
            this.lblInactiveRemindersCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFilters
            // 
            this.pnlFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlFilters.Controls.Add(this.tlpFilters);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilters.Location = new System.Drawing.Point(24, 252);
            this.pnlFilters.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Size = new System.Drawing.Size(922, 88);
            this.pnlFilters.TabIndex = 3;
            this.pnlFilters.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlFilters.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpFilters
            // 
            this.tlpFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpFilters.ColumnCount = 4;
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpFilters.Controls.Add(this.lblSearchCaption, 0, 0);
            this.tlpFilters.Controls.Add(this.lblStatusFilterCaption, 1, 0);
            this.tlpFilters.Controls.Add(this.lblTypeFilterCaption, 2, 0);
            this.tlpFilters.Controls.Add(this.pnlSearchInput, 0, 1);
            this.tlpFilters.Controls.Add(this.cmbStatusFilter, 1, 1);
            this.tlpFilters.Controls.Add(this.cmbTypeFilter, 2, 1);
            this.tlpFilters.Controls.Add(this.btnClearFilters, 3, 1);
            this.tlpFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilters.Location = new System.Drawing.Point(0, 0);
            this.tlpFilters.Name = "tlpFilters";
            this.tlpFilters.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.tlpFilters.RowCount = 2;
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFilters.Size = new System.Drawing.Size(922, 88);
            this.tlpFilters.TabIndex = 0;
            // 
            // lblSearchCaption
            // 
            this.lblSearchCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSearchCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSearchCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearchCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblSearchCaption.Location = new System.Drawing.Point(16, 12);
            this.lblSearchCaption.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblSearchCaption.Name = "lblSearchCaption";
            this.lblSearchCaption.Size = new System.Drawing.Size(348, 22);
            this.lblSearchCaption.TabIndex = 0;
            this.lblSearchCaption.Text = "Search Reminders";
            this.lblSearchCaption.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblStatusFilterCaption
            // 
            this.lblStatusFilterCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblStatusFilterCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusFilterCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatusFilterCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblStatusFilterCaption.Location = new System.Drawing.Point(376, 12);
            this.lblStatusFilterCaption.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblStatusFilterCaption.Name = "lblStatusFilterCaption";
            this.lblStatusFilterCaption.Size = new System.Drawing.Size(178, 22);
            this.lblStatusFilterCaption.TabIndex = 1;
            this.lblStatusFilterCaption.Text = "Status";
            this.lblStatusFilterCaption.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblTypeFilterCaption
            // 
            this.lblTypeFilterCaption.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTypeFilterCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTypeFilterCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTypeFilterCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblTypeFilterCaption.Location = new System.Drawing.Point(566, 12);
            this.lblTypeFilterCaption.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblTypeFilterCaption.Name = "lblTypeFilterCaption";
            this.lblTypeFilterCaption.Size = new System.Drawing.Size(178, 22);
            this.lblTypeFilterCaption.TabIndex = 2;
            this.lblTypeFilterCaption.Text = "Reminder Type";
            this.lblTypeFilterCaption.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // pnlSearchInput
            // 
            this.pnlSearchInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlSearchInput.Controls.Add(this.txtSearch);
            this.pnlSearchInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearchInput.Location = new System.Drawing.Point(16, 34);
            this.pnlSearchInput.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSearchInput.Name = "pnlSearchInput";
            this.pnlSearchInput.Size = new System.Drawing.Size(348, 42);
            this.pnlSearchInput.TabIndex = 3;
            this.pnlSearchInput.Paint += new System.Windows.Forms.PaintEventHandler(this.InputPanel_Paint);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.txtSearch.Location = new System.Drawing.Point(12, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(324, 23);
            this.txtSearch.TabIndex = 0;
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.cmbStatusFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Items.AddRange(new object[] {
            "All Statuses",
            "Active",
            "Inactive"});
            this.cmbStatusFilter.Location = new System.Drawing.Point(376, 34);
            this.cmbStatusFilter.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(178, 31);
            this.cmbStatusFilter.TabIndex = 4;
            // 
            // cmbTypeFilter
            // 
            this.cmbTypeFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.cmbTypeFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypeFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTypeFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTypeFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbTypeFilter.FormattingEnabled = true;
            this.cmbTypeFilter.Items.AddRange(new object[] {
            "All Types",
            "Automatic",
            "Custom"});
            this.cmbTypeFilter.Location = new System.Drawing.Point(566, 34);
            this.cmbTypeFilter.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cmbTypeFilter.Name = "cmbTypeFilter";
            this.cmbTypeFilter.Size = new System.Drawing.Size(178, 31);
            this.cmbTypeFilter.TabIndex = 5;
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
            this.btnClearFilters.Location = new System.Drawing.Point(756, 34);
            this.btnClearFilters.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnClearFilters.Size = new System.Drawing.Size(150, 42);
            this.btnClearFilters.TabIndex = 6;
            this.btnClearFilters.Text = "Clear Filters";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            // 
            // pnlRemindersTable
            // 
            this.pnlRemindersTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlRemindersTable.Controls.Add(this.dgvReminders);
            this.pnlRemindersTable.Controls.Add(this.pnlEmptyState);
            this.pnlRemindersTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRemindersTable.Location = new System.Drawing.Point(24, 352);
            this.pnlRemindersTable.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlRemindersTable.Name = "pnlRemindersTable";
            this.pnlRemindersTable.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRemindersTable.Size = new System.Drawing.Size(922, 366);
            this.pnlRemindersTable.TabIndex = 4;
            this.pnlRemindersTable.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlRemindersTable.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // dgvReminders
            // 
            this.dgvReminders.AllowUserToAddRows = false;
            this.dgvReminders.AllowUserToDeleteRows = false;
            this.dgvReminders.AllowUserToResizeColumns = false;
            this.dgvReminders.AllowUserToResizeRows = false;
            this.dgvReminders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReminders.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.dgvReminders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReminders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReminders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReminders.ColumnHeadersHeight = 42;
            this.dgvReminders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReminders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReminderTitle,
            this.colRelatedTask,
            this.colReminderTime,
            this.colReminderType,
            this.colReminderStatus,
            this.colActions});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReminders.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvReminders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReminders.EnableHeadersVisualStyles = false;
            this.dgvReminders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.dgvReminders.Location = new System.Drawing.Point(12, 12);
            this.dgvReminders.MultiSelect = false;
            this.dgvReminders.Name = "dgvReminders";
            this.dgvReminders.ReadOnly = true;
            this.dgvReminders.RowHeadersVisible = false;
            this.dgvReminders.RowHeadersWidth = 51;
            this.dgvReminders.RowTemplate.Height = 44;
            this.dgvReminders.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvReminders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReminders.Size = new System.Drawing.Size(898, 342);
            this.dgvReminders.TabIndex = 0;
            // 
            // colReminderTitle
            // 
            this.colReminderTitle.FillWeight = 26F;
            this.colReminderTitle.HeaderText = "Reminder Title";
            this.colReminderTitle.MinimumWidth = 6;
            this.colReminderTitle.Name = "colReminderTitle";
            this.colReminderTitle.ReadOnly = true;
            // 
            // colRelatedTask
            // 
            this.colRelatedTask.FillWeight = 22F;
            this.colRelatedTask.HeaderText = "Related Task";
            this.colRelatedTask.MinimumWidth = 6;
            this.colRelatedTask.Name = "colRelatedTask";
            this.colRelatedTask.ReadOnly = true;
            // 
            // colReminderTime
            // 
            this.colReminderTime.FillWeight = 20F;
            this.colReminderTime.HeaderText = "Reminder Time";
            this.colReminderTime.MinimumWidth = 6;
            this.colReminderTime.Name = "colReminderTime";
            this.colReminderTime.ReadOnly = true;
            // 
            // colReminderType
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colReminderType.DefaultCellStyle = dataGridViewCellStyle2;
            this.colReminderType.FillWeight = 10F;
            this.colReminderType.HeaderText = "Type";
            this.colReminderType.MinimumWidth = 6;
            this.colReminderType.Name = "colReminderType";
            this.colReminderType.ReadOnly = true;
            // 
            // colReminderStatus
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colReminderStatus.DefaultCellStyle = dataGridViewCellStyle3;
            this.colReminderStatus.FillWeight = 10F;
            this.colReminderStatus.HeaderText = "Status";
            this.colReminderStatus.MinimumWidth = 6;
            this.colReminderStatus.Name = "colReminderStatus";
            this.colReminderStatus.ReadOnly = true;
            // 
            // colActions
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colActions.DefaultCellStyle = dataGridViewCellStyle4;
            this.colActions.FillWeight = 12F;
            this.colActions.HeaderText = "Actions";
            this.colActions.MinimumWidth = 6;
            this.colActions.Name = "colActions";
            this.colActions.ReadOnly = true;
            // 
            // pnlEmptyState
            // 
            this.pnlEmptyState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlEmptyState.Controls.Add(this.lblEmptyStateTitle);
            this.pnlEmptyState.Controls.Add(this.lblEmptyStateSubtitle);
            this.pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyState.Location = new System.Drawing.Point(12, 12);
            this.pnlEmptyState.Name = "pnlEmptyState";
            this.pnlEmptyState.Size = new System.Drawing.Size(898, 342);
            this.pnlEmptyState.TabIndex = 1;
            this.pnlEmptyState.Visible = false;
            // 
            // lblEmptyStateTitle
            // 
            this.lblEmptyStateTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblEmptyStateTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblEmptyStateTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblEmptyStateTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblEmptyStateTitle.Location = new System.Drawing.Point(259, 140);
            this.lblEmptyStateTitle.Name = "lblEmptyStateTitle";
            this.lblEmptyStateTitle.Size = new System.Drawing.Size(380, 34);
            this.lblEmptyStateTitle.TabIndex = 0;
            this.lblEmptyStateTitle.Text = "No reminders found";
            this.lblEmptyStateTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmptyStateSubtitle
            // 
            this.lblEmptyStateSubtitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblEmptyStateSubtitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblEmptyStateSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmptyStateSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblEmptyStateSubtitle.Location = new System.Drawing.Point(209, 178);
            this.lblEmptyStateSubtitle.Name = "lblEmptyStateSubtitle";
            this.lblEmptyStateSubtitle.Size = new System.Drawing.Size(480, 24);
            this.lblEmptyStateSubtitle.TabIndex = 1;
            this.lblEmptyStateSubtitle.Text = "Create a reminder to stay on top of your tasks.";
            this.lblEmptyStateSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlReminderInformation
            // 
            this.pnlReminderInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlReminderInformation.Controls.Add(this.tlpReminderInformation);
            this.pnlReminderInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReminderInformation.Location = new System.Drawing.Point(24, 730);
            this.pnlReminderInformation.Margin = new System.Windows.Forms.Padding(0);
            this.pnlReminderInformation.Name = "pnlReminderInformation";
            this.pnlReminderInformation.Size = new System.Drawing.Size(922, 100);
            this.pnlReminderInformation.TabIndex = 5;
            this.pnlReminderInformation.SizeChanged += new System.EventHandler(this.CardPanel_SizeChanged);
            this.pnlReminderInformation.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpReminderInformation
            // 
            this.tlpReminderInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpReminderInformation.ColumnCount = 1;
            this.tlpReminderInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReminderInformation.Controls.Add(this.lblReminderInformationTitle, 0, 0);
            this.tlpReminderInformation.Controls.Add(this.lblReminderInformationDescription, 0, 1);
            this.tlpReminderInformation.Controls.Add(this.lblReminderInfoBullet1, 0, 2);
            this.tlpReminderInformation.Controls.Add(this.lblReminderInfoBullet2, 0, 3);
            this.tlpReminderInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpReminderInformation.Location = new System.Drawing.Point(0, 0);
            this.tlpReminderInformation.Name = "tlpReminderInformation";
            this.tlpReminderInformation.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.tlpReminderInformation.RowCount = 4;
            this.tlpReminderInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpReminderInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpReminderInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tlpReminderInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tlpReminderInformation.Size = new System.Drawing.Size(922, 100);
            this.tlpReminderInformation.TabIndex = 0;
            // 
            // lblReminderInformationTitle
            // 
            this.lblReminderInformationTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblReminderInformationTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReminderInformationTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReminderInformationTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblReminderInformationTitle.Location = new System.Drawing.Point(16, 10);
            this.lblReminderInformationTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminderInformationTitle.Name = "lblReminderInformationTitle";
            this.lblReminderInformationTitle.Size = new System.Drawing.Size(890, 24);
            this.lblReminderInformationTitle.TabIndex = 0;
            this.lblReminderInformationTitle.Text = "About Reminders";
            this.lblReminderInformationTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReminderInformationDescription
            // 
            this.lblReminderInformationDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblReminderInformationDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReminderInformationDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReminderInformationDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblReminderInformationDescription.Location = new System.Drawing.Point(16, 34);
            this.lblReminderInformationDescription.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminderInformationDescription.Name = "lblReminderInformationDescription";
            this.lblReminderInformationDescription.Size = new System.Drawing.Size(890, 32);
            this.lblReminderInformationDescription.TabIndex = 1;
            this.lblReminderInformationDescription.Text = "Automatic reminders are managed by the system based on task deadlines. Custom rem" +
    "inders are created by you and can be managed independently.";
            this.lblReminderInformationDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReminderInfoBullet1
            // 
            this.lblReminderInfoBullet1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblReminderInfoBullet1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReminderInfoBullet1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblReminderInfoBullet1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblReminderInfoBullet1.Location = new System.Drawing.Point(16, 66);
            this.lblReminderInfoBullet1.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminderInfoBullet1.Name = "lblReminderInfoBullet1";
            this.lblReminderInfoBullet1.Size = new System.Drawing.Size(890, 18);
            this.lblReminderInfoBullet1.TabIndex = 2;
            this.lblReminderInfoBullet1.Text = "•  Automatic reminders follow task deadline changes.";
            this.lblReminderInfoBullet1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReminderInfoBullet2
            // 
            this.lblReminderInfoBullet2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblReminderInfoBullet2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReminderInfoBullet2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblReminderInfoBullet2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblReminderInfoBullet2.Location = new System.Drawing.Point(16, 84);
            this.lblReminderInfoBullet2.Margin = new System.Windows.Forms.Padding(0);
            this.lblReminderInfoBullet2.Name = "lblReminderInfoBullet2";
            this.lblReminderInfoBullet2.Size = new System.Drawing.Size(890, 18);
            this.lblReminderInfoBullet2.TabIndex = 3;
            this.lblReminderInfoBullet2.Text = "•  Custom reminders are preserved independently.";
            this.lblReminderInfoBullet2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmReminders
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
            this.Name = "FrmReminders";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reminders";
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
            this.pnlSummary.ResumeLayout(false);
            this.tlpSummaryCards.ResumeLayout(false);
            this.pnlTotalRemindersCard.ResumeLayout(false);
            this.tlpTotalRemindersCard.ResumeLayout(false);
            this.pnlActiveRemindersCard.ResumeLayout(false);
            this.tlpActiveRemindersCard.ResumeLayout(false);
            this.pnlUpcomingRemindersCard.ResumeLayout(false);
            this.tlpUpcomingRemindersCard.ResumeLayout(false);
            this.pnlInactiveRemindersCard.ResumeLayout(false);
            this.tlpInactiveRemindersCard.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.tlpFilters.ResumeLayout(false);
            this.pnlSearchInput.ResumeLayout(false);
            this.pnlSearchInput.PerformLayout();
            this.pnlRemindersTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReminders)).EndInit();
            this.pnlEmptyState.ResumeLayout(false);
            this.pnlReminderInformation.ResumeLayout(false);
            this.tlpReminderInformation.ResumeLayout(false);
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
        private StudentTimeManagement.Forms.UI.RoundedButton btnAddReminder;

        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.TableLayoutPanel tlpSummaryCards;
        private System.Windows.Forms.Panel pnlTotalRemindersCard;
        private System.Windows.Forms.TableLayoutPanel tlpTotalRemindersCard;
        private System.Windows.Forms.Label lblTotalReminders;
        private System.Windows.Forms.Label lblTotalRemindersCaption;
        private System.Windows.Forms.Panel pnlActiveRemindersCard;
        private System.Windows.Forms.TableLayoutPanel tlpActiveRemindersCard;
        private System.Windows.Forms.Label lblActiveReminders;
        private System.Windows.Forms.Label lblActiveRemindersCaption;
        private System.Windows.Forms.Panel pnlUpcomingRemindersCard;
        private System.Windows.Forms.TableLayoutPanel tlpUpcomingRemindersCard;
        private System.Windows.Forms.Label lblUpcomingReminders;
        private System.Windows.Forms.Label lblUpcomingRemindersCaption;
        private System.Windows.Forms.Panel pnlInactiveRemindersCard;
        private System.Windows.Forms.TableLayoutPanel tlpInactiveRemindersCard;
        private System.Windows.Forms.Label lblInactiveReminders;
        private System.Windows.Forms.Label lblInactiveRemindersCaption;

        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.TableLayoutPanel tlpFilters;
        private System.Windows.Forms.Label lblSearchCaption;
        private System.Windows.Forms.Panel pnlSearchInput;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblStatusFilterCaption;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Label lblTypeFilterCaption;
        private System.Windows.Forms.ComboBox cmbTypeFilter;
        private StudentTimeManagement.Forms.UI.RoundedButton btnClearFilters;

        private System.Windows.Forms.Panel pnlRemindersTable;
        private System.Windows.Forms.DataGridView dgvReminders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReminderTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRelatedTask;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReminderTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReminderType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReminderStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActions;
        private System.Windows.Forms.Panel pnlEmptyState;
        private System.Windows.Forms.Label lblEmptyStateTitle;
        private System.Windows.Forms.Label lblEmptyStateSubtitle;

        private System.Windows.Forms.Panel pnlReminderInformation;
        private System.Windows.Forms.TableLayoutPanel tlpReminderInformation;
        private System.Windows.Forms.Label lblReminderInformationTitle;
        private System.Windows.Forms.Label lblReminderInformationDescription;
        private System.Windows.Forms.Label lblReminderInfoBullet1;
        private System.Windows.Forms.Label lblReminderInfoBullet2;
    }
}