using System.Drawing;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    partial class FrmCalendar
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
            this.btnToday = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.tlpContent = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCalendarArea = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCalendar = new System.Windows.Forms.Panel();
            this.tlpCalendarWrapper = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCalendarHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblMonthYear = new System.Windows.Forms.Label();
            this.btnPreviousMonth = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.btnNextMonth = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.cmbCalendarView = new System.Windows.Forms.ComboBox();
            this.tblCalendar = new System.Windows.Forms.TableLayoutPanel();
            this.lblWeekday0 = new System.Windows.Forms.Label();
            this.lblWeekday1 = new System.Windows.Forms.Label();
            this.lblWeekday2 = new System.Windows.Forms.Label();
            this.lblWeekday3 = new System.Windows.Forms.Label();
            this.lblWeekday4 = new System.Windows.Forms.Label();
            this.lblWeekday5 = new System.Windows.Forms.Label();
            this.lblWeekday6 = new System.Windows.Forms.Label();
            this.pnlCell0 = new System.Windows.Forms.Panel();
            this.pnlCell1 = new System.Windows.Forms.Panel();
            this.pnlCell2 = new System.Windows.Forms.Panel();
            this.pnlCell3 = new System.Windows.Forms.Panel();
            this.pnlCell4 = new System.Windows.Forms.Panel();
            this.pnlCell5 = new System.Windows.Forms.Panel();
            this.pnlCell6 = new System.Windows.Forms.Panel();
            this.pnlCell7 = new System.Windows.Forms.Panel();
            this.pnlCell8 = new System.Windows.Forms.Panel();
            this.pnlCell9 = new System.Windows.Forms.Panel();
            this.pnlCell10 = new System.Windows.Forms.Panel();
            this.pnlCell11 = new System.Windows.Forms.Panel();
            this.pnlCell12 = new System.Windows.Forms.Panel();
            this.pnlCell13 = new System.Windows.Forms.Panel();
            this.pnlCell14 = new System.Windows.Forms.Panel();
            this.pnlCell15 = new System.Windows.Forms.Panel();
            this.pnlCell16 = new System.Windows.Forms.Panel();
            this.pnlCell17 = new System.Windows.Forms.Panel();
            this.pnlCell18 = new System.Windows.Forms.Panel();
            this.pnlCell19 = new System.Windows.Forms.Panel();
            this.pnlCell20 = new System.Windows.Forms.Panel();
            this.pnlCell21 = new System.Windows.Forms.Panel();
            this.pnlCell22 = new System.Windows.Forms.Panel();
            this.pnlCell23 = new System.Windows.Forms.Panel();
            this.pnlCell24 = new System.Windows.Forms.Panel();
            this.pnlCell25 = new System.Windows.Forms.Panel();
            this.pnlCell26 = new System.Windows.Forms.Panel();
            this.pnlCell27 = new System.Windows.Forms.Panel();
            this.pnlCell28 = new System.Windows.Forms.Panel();
            this.pnlCell29 = new System.Windows.Forms.Panel();
            this.pnlCell30 = new System.Windows.Forms.Panel();
            this.pnlCell31 = new System.Windows.Forms.Panel();
            this.pnlCell32 = new System.Windows.Forms.Panel();
            this.pnlCell33 = new System.Windows.Forms.Panel();
            this.pnlCell34 = new System.Windows.Forms.Panel();
            this.flpCalendarLegend = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlLegendAcademic = new System.Windows.Forms.Panel();
            this.lblLegendDotAcademic = new System.Windows.Forms.Label();
            this.lblLegendTextAcademic = new System.Windows.Forms.Label();
            this.pnlLegendWork = new System.Windows.Forms.Panel();
            this.lblLegendDotWork = new System.Windows.Forms.Label();
            this.lblLegendTextWork = new System.Windows.Forms.Label();
            this.pnlLegendPersonal = new System.Windows.Forms.Panel();
            this.lblLegendDotPersonal = new System.Windows.Forms.Label();
            this.lblLegendTextPersonal = new System.Windows.Forms.Label();
            this.pnlLegendEvent = new System.Windows.Forms.Panel();
            this.lblLegendDotEvent = new System.Windows.Forms.Label();
            this.lblLegendTextEvent = new System.Windows.Forms.Label();
            this.pnlLegendOrganisational = new System.Windows.Forms.Panel();
            this.lblLegendDotOrganisational = new System.Windows.Forms.Label();
            this.lblLegendTextOrganisational = new System.Windows.Forms.Label();
            this.pnlSelectedDate = new System.Windows.Forms.Panel();
            this.tlpSelectedDateContent = new System.Windows.Forms.TableLayoutPanel();
            this.lblSelectedDate = new System.Windows.Forms.Label();
            this.lblSelectedDateSubtitle = new System.Windows.Forms.Label();
            this.flpSelectedDateTasks = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTaskItem1 = new System.Windows.Forms.Panel();
            this.lblTask1Title = new System.Windows.Forms.Label();
            this.lblTask1Meta = new System.Windows.Forms.Label();
            this.btnViewDetails1 = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.pnlTaskItem2 = new System.Windows.Forms.Panel();
            this.lblTask2Title = new System.Windows.Forms.Label();
            this.lblTask2Meta = new System.Windows.Forms.Label();
            this.btnViewDetails2 = new StudentTimeManagement.Forms.UI.RoundedButton();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.tlpSummaryCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSummaryTasks = new System.Windows.Forms.Panel();
            this.lblTasksThisMonthValue = new System.Windows.Forms.Label();
            this.lblTasksThisMonth = new System.Windows.Forms.Label();
            this.pnlSummaryCompleted = new System.Windows.Forms.Panel();
            this.lblCompletedTasksValue = new System.Windows.Forms.Label();
            this.lblCompletedTasks = new System.Windows.Forms.Label();
            this.pnlSummaryUpcoming = new System.Windows.Forms.Panel();
            this.lblUpcomingTasksValue = new System.Windows.Forms.Label();
            this.lblUpcomingTasks = new System.Windows.Forms.Label();
            this.lblDay0 = new System.Windows.Forms.Label();
            this.lblDay1 = new System.Windows.Forms.Label();
            this.lblDay2 = new System.Windows.Forms.Label();
            this.lblDay3 = new System.Windows.Forms.Label();
            this.lblDay4 = new System.Windows.Forms.Label();
            this.lblDay5 = new System.Windows.Forms.Label();
            this.lblDay6 = new System.Windows.Forms.Label();
            this.lblDay7 = new System.Windows.Forms.Label();
            this.lblDay8 = new System.Windows.Forms.Label();
            this.lblDay9 = new System.Windows.Forms.Label();
            this.lblDay10 = new System.Windows.Forms.Label();
            this.lblDay11 = new System.Windows.Forms.Label();
            this.lblDay12 = new System.Windows.Forms.Label();
            this.lblDay13 = new System.Windows.Forms.Label();
            this.lblDay14 = new System.Windows.Forms.Label();
            this.lblEvent14 = new System.Windows.Forms.Label();
            this.lblDay15 = new System.Windows.Forms.Label();
            this.lblEvent15 = new System.Windows.Forms.Label();
            this.lblDay16 = new System.Windows.Forms.Label();
            this.lblEvent16 = new System.Windows.Forms.Label();
            this.lblDay17 = new System.Windows.Forms.Label();
            this.lblEvent17 = new System.Windows.Forms.Label();
            this.lblDay18 = new System.Windows.Forms.Label();
            this.lblEvent18 = new System.Windows.Forms.Label();
            this.lblDay19 = new System.Windows.Forms.Label();
            this.lblEvent19 = new System.Windows.Forms.Label();
            this.lblDay20 = new System.Windows.Forms.Label();
            this.lblEvent20 = new System.Windows.Forms.Label();
            this.lblDay21 = new System.Windows.Forms.Label();
            this.lblDay22 = new System.Windows.Forms.Label();
            this.lblDay23 = new System.Windows.Forms.Label();
            this.lblDay24 = new System.Windows.Forms.Label();
            this.lblDay25 = new System.Windows.Forms.Label();
            this.lblDay26 = new System.Windows.Forms.Label();
            this.lblDay27 = new System.Windows.Forms.Label();
            this.lblDay28 = new System.Windows.Forms.Label();
            this.lblDay29 = new System.Windows.Forms.Label();
            this.lblDay30 = new System.Windows.Forms.Label();
            this.lblDay31 = new System.Windows.Forms.Label();
            this.lblDay32 = new System.Windows.Forms.Label();
            this.lblDay33 = new System.Windows.Forms.Label();
            this.lblDay34 = new System.Windows.Forms.Label();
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
            this.tlpCalendarArea.SuspendLayout();
            this.pnlCalendar.SuspendLayout();
            this.tlpCalendarWrapper.SuspendLayout();
            this.tlpCalendarHeader.SuspendLayout();
            this.tblCalendar.SuspendLayout();
            this.flpCalendarLegend.SuspendLayout();
            this.pnlLegendAcademic.SuspendLayout();
            this.pnlLegendWork.SuspendLayout();
            this.pnlLegendPersonal.SuspendLayout();
            this.pnlLegendEvent.SuspendLayout();
            this.pnlLegendOrganisational.SuspendLayout();
            this.pnlSelectedDate.SuspendLayout();
            this.tlpSelectedDateContent.SuspendLayout();
            this.flpSelectedDateTasks.SuspendLayout();
            this.pnlTaskItem1.SuspendLayout();
            this.pnlTaskItem2.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.tlpSummaryCards.SuspendLayout();
            this.pnlSummaryTasks.SuspendLayout();
            this.pnlSummaryCompleted.SuspendLayout();
            this.pnlSummaryUpcoming.SuspendLayout();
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
            this.btnCalendar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCalendar.CornerRadius = 8;
            this.btnCalendar.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCalendar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalendar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCalendar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnCalendar.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnCalendar.Location = new System.Drawing.Point(0, 104);
            this.btnCalendar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnCalendar.Name = "btnCalendar";
            this.btnCalendar.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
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
            this.pnlMain.Size = new System.Drawing.Size(1020, 850);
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
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(1020, 850);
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
            this.pnlTopBar.Size = new System.Drawing.Size(972, 54);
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
            this.tlpTopBar.Size = new System.Drawing.Size(972, 54);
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
            this.tlpUserInfo.Size = new System.Drawing.Size(862, 54);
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
            this.lblUserName.Size = new System.Drawing.Size(862, 27);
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
            this.lblCurrentDate.Size = new System.Drawing.Size(862, 27);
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
            this.btnSettings.Location = new System.Drawing.Point(876, 10);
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
            this.pnlHeader.Size = new System.Drawing.Size(972, 74);
            this.pnlHeader.TabIndex = 1;
            // 
            // tlpHeader
            // 
            this.tlpHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpHeader.ColumnCount = 2;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpHeader.Controls.Add(this.tlpHeaderText, 0, 0);
            this.tlpHeader.Controls.Add(this.btnToday, 1, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(972, 74);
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
            this.tlpHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpHeaderText.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderText.Size = new System.Drawing.Size(832, 74);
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
            this.lblPageTitle.Size = new System.Drawing.Size(832, 42);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Calendar";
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
            this.lblPageSubtitle.Size = new System.Drawing.Size(832, 32);
            this.lblPageSubtitle.TabIndex = 1;
            this.lblPageSubtitle.Text = "View your tasks, deadlines, and scheduled activities.";
            this.lblPageSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnToday
            // 
            this.btnToday.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnToday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnToday.CornerRadius = 8;
            this.btnToday.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToday.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnToday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnToday.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnToday.Location = new System.Drawing.Point(840, 17);
            this.btnToday.Margin = new System.Windows.Forms.Padding(0);
            this.btnToday.Name = "btnToday";
            this.btnToday.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnToday.Size = new System.Drawing.Size(132, 40);
            this.btnToday.TabIndex = 1;
            this.btnToday.Text = "Today";
            this.btnToday.UseVisualStyleBackColor = false;
            // 
            // tlpContent
            // 
            this.tlpContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpContent.ColumnCount = 1;
            this.tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Controls.Add(this.tlpCalendarArea, 0, 0);
            this.tlpContent.Controls.Add(this.pnlSummary, 0, 1);
            this.tlpContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContent.Location = new System.Drawing.Point(24, 168);
            this.tlpContent.Margin = new System.Windows.Forms.Padding(0);
            this.tlpContent.Name = "tlpContent";
            this.tlpContent.RowCount = 2;
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tlpContent.Size = new System.Drawing.Size(972, 662);
            this.tlpContent.TabIndex = 2;
            // 
            // tlpCalendarArea
            // 
            this.tlpCalendarArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpCalendarArea.ColumnCount = 2;
            this.tlpCalendarArea.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.tlpCalendarArea.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpCalendarArea.Controls.Add(this.pnlCalendar, 0, 0);
            this.tlpCalendarArea.Controls.Add(this.pnlSelectedDate, 1, 0);
            this.tlpCalendarArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCalendarArea.Location = new System.Drawing.Point(0, 0);
            this.tlpCalendarArea.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlpCalendarArea.Name = "tlpCalendarArea";
            this.tlpCalendarArea.RowCount = 1;
            this.tlpCalendarArea.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCalendarArea.Size = new System.Drawing.Size(972, 538);
            this.tlpCalendarArea.TabIndex = 0;
            // 
            // pnlCalendar
            // 
            this.pnlCalendar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlCalendar.Controls.Add(this.tlpCalendarWrapper);
            this.pnlCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCalendar.Location = new System.Drawing.Point(0, 0);
            this.pnlCalendar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlCalendar.Name = "pnlCalendar";
            this.pnlCalendar.Size = new System.Drawing.Size(648, 538);
            this.pnlCalendar.TabIndex = 0;
            this.pnlCalendar.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpCalendarWrapper
            // 
            this.tlpCalendarWrapper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpCalendarWrapper.ColumnCount = 1;
            this.tlpCalendarWrapper.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCalendarWrapper.Controls.Add(this.tlpCalendarHeader, 0, 0);
            this.tlpCalendarWrapper.Controls.Add(this.tblCalendar, 0, 1);
            this.tlpCalendarWrapper.Controls.Add(this.flpCalendarLegend, 0, 2);
            this.tlpCalendarWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCalendarWrapper.Location = new System.Drawing.Point(0, 0);
            this.tlpCalendarWrapper.Name = "tlpCalendarWrapper";
            this.tlpCalendarWrapper.Padding = new System.Windows.Forms.Padding(14, 12, 14, 10);
            this.tlpCalendarWrapper.RowCount = 3;
            this.tlpCalendarWrapper.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpCalendarWrapper.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCalendarWrapper.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpCalendarWrapper.Size = new System.Drawing.Size(648, 538);
            this.tlpCalendarWrapper.TabIndex = 0;
            // 
            // tlpCalendarHeader
            // 
            this.tlpCalendarHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpCalendarHeader.ColumnCount = 4;
            this.tlpCalendarHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCalendarHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpCalendarHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpCalendarHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            this.tlpCalendarHeader.Controls.Add(this.lblMonthYear, 0, 0);
            this.tlpCalendarHeader.Controls.Add(this.btnPreviousMonth, 1, 0);
            this.tlpCalendarHeader.Controls.Add(this.btnNextMonth, 2, 0);
            this.tlpCalendarHeader.Controls.Add(this.cmbCalendarView, 3, 0);
            this.tlpCalendarHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCalendarHeader.Location = new System.Drawing.Point(14, 12);
            this.tlpCalendarHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tlpCalendarHeader.Name = "tlpCalendarHeader";
            this.tlpCalendarHeader.RowCount = 1;
            this.tlpCalendarHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCalendarHeader.Size = new System.Drawing.Size(620, 50);
            this.tlpCalendarHeader.TabIndex = 0;
            // 
            // lblMonthYear
            // 
            this.lblMonthYear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblMonthYear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMonthYear.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMonthYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblMonthYear.Location = new System.Drawing.Point(0, 0);
            this.lblMonthYear.Margin = new System.Windows.Forms.Padding(0);
            this.lblMonthYear.Name = "lblMonthYear";
            this.lblMonthYear.Size = new System.Drawing.Size(412, 50);
            this.lblMonthYear.TabIndex = 0;
            this.lblMonthYear.Text = "December 2026";
            this.lblMonthYear.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPreviousMonth
            // 
            this.btnPreviousMonth.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnPreviousMonth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnPreviousMonth.CornerRadius = 8;
            this.btnPreviousMonth.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnPreviousMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreviousMonth.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPreviousMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnPreviousMonth.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnPreviousMonth.Location = new System.Drawing.Point(412, 9);
            this.btnPreviousMonth.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.btnPreviousMonth.Name = "btnPreviousMonth";
            this.btnPreviousMonth.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnPreviousMonth.Size = new System.Drawing.Size(34, 32);
            this.btnPreviousMonth.TabIndex = 1;
            this.btnPreviousMonth.Text = "‹";
            this.btnPreviousMonth.UseVisualStyleBackColor = false;
            // 
            // btnNextMonth
            // 
            this.btnNextMonth.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnNextMonth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnNextMonth.CornerRadius = 8;
            this.btnNextMonth.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnNextMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextMonth.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnNextMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnNextMonth.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnNextMonth.Location = new System.Drawing.Point(450, 9);
            this.btnNextMonth.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnNextMonth.Name = "btnNextMonth";
            this.btnNextMonth.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnNextMonth.Size = new System.Drawing.Size(30, 32);
            this.btnNextMonth.TabIndex = 2;
            this.btnNextMonth.Text = "›";
            this.btnNextMonth.UseVisualStyleBackColor = false;
            // 
            // cmbCalendarView
            // 
            this.cmbCalendarView.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.cmbCalendarView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.cmbCalendarView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalendarView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCalendarView.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCalendarView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.cmbCalendarView.FormattingEnabled = true;
            this.cmbCalendarView.Items.AddRange(new object[] {
            "Month",
            "Week",
            "Day"});
            this.cmbCalendarView.Location = new System.Drawing.Point(497, 10);
            this.cmbCalendarView.Name = "cmbCalendarView";
            this.cmbCalendarView.Size = new System.Drawing.Size(120, 29);
            this.cmbCalendarView.TabIndex = 3;
            // 
            // tblCalendar
            // 
            this.tblCalendar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tblCalendar.ColumnCount = 7;
            this.tblCalendar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857F));
            this.tblCalendar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857F));
            this.tblCalendar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857F));
            this.tblCalendar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857F));
            this.tblCalendar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857F));
            this.tblCalendar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857F));
            this.tblCalendar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.2857F));
            this.tblCalendar.Controls.Add(this.lblWeekday0, 0, 0);
            this.tblCalendar.Controls.Add(this.lblWeekday1, 1, 0);
            this.tblCalendar.Controls.Add(this.lblWeekday2, 2, 0);
            this.tblCalendar.Controls.Add(this.lblWeekday3, 3, 0);
            this.tblCalendar.Controls.Add(this.lblWeekday4, 4, 0);
            this.tblCalendar.Controls.Add(this.lblWeekday5, 5, 0);
            this.tblCalendar.Controls.Add(this.lblWeekday6, 6, 0);
            this.tblCalendar.Controls.Add(this.pnlCell0, 0, 1);
            this.tblCalendar.Controls.Add(this.pnlCell1, 1, 1);
            this.tblCalendar.Controls.Add(this.pnlCell2, 2, 1);
            this.tblCalendar.Controls.Add(this.pnlCell3, 3, 1);
            this.tblCalendar.Controls.Add(this.pnlCell4, 4, 1);
            this.tblCalendar.Controls.Add(this.pnlCell5, 5, 1);
            this.tblCalendar.Controls.Add(this.pnlCell6, 6, 1);
            this.tblCalendar.Controls.Add(this.pnlCell7, 0, 2);
            this.tblCalendar.Controls.Add(this.pnlCell8, 1, 2);
            this.tblCalendar.Controls.Add(this.pnlCell9, 2, 2);
            this.tblCalendar.Controls.Add(this.pnlCell10, 3, 2);
            this.tblCalendar.Controls.Add(this.pnlCell11, 4, 2);
            this.tblCalendar.Controls.Add(this.pnlCell12, 5, 2);
            this.tblCalendar.Controls.Add(this.pnlCell13, 6, 2);
            this.tblCalendar.Controls.Add(this.pnlCell14, 0, 3);
            this.tblCalendar.Controls.Add(this.pnlCell15, 1, 3);
            this.tblCalendar.Controls.Add(this.pnlCell16, 2, 3);
            this.tblCalendar.Controls.Add(this.pnlCell17, 3, 3);
            this.tblCalendar.Controls.Add(this.pnlCell18, 4, 3);
            this.tblCalendar.Controls.Add(this.pnlCell19, 5, 3);
            this.tblCalendar.Controls.Add(this.pnlCell20, 6, 3);
            this.tblCalendar.Controls.Add(this.pnlCell21, 0, 4);
            this.tblCalendar.Controls.Add(this.pnlCell22, 1, 4);
            this.tblCalendar.Controls.Add(this.pnlCell23, 2, 4);
            this.tblCalendar.Controls.Add(this.pnlCell24, 3, 4);
            this.tblCalendar.Controls.Add(this.pnlCell25, 4, 4);
            this.tblCalendar.Controls.Add(this.pnlCell26, 5, 4);
            this.tblCalendar.Controls.Add(this.pnlCell27, 6, 4);
            this.tblCalendar.Controls.Add(this.pnlCell28, 0, 5);
            this.tblCalendar.Controls.Add(this.pnlCell29, 1, 5);
            this.tblCalendar.Controls.Add(this.pnlCell30, 2, 5);
            this.tblCalendar.Controls.Add(this.pnlCell31, 3, 5);
            this.tblCalendar.Controls.Add(this.pnlCell32, 4, 5);
            this.tblCalendar.Controls.Add(this.pnlCell33, 5, 5);
            this.tblCalendar.Controls.Add(this.pnlCell34, 6, 5);
            this.tblCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblCalendar.Location = new System.Drawing.Point(14, 62);
            this.tblCalendar.Margin = new System.Windows.Forms.Padding(0);
            this.tblCalendar.Name = "tblCalendar";
            this.tblCalendar.RowCount = 6;
            this.tblCalendar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tblCalendar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblCalendar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblCalendar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblCalendar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblCalendar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblCalendar.Size = new System.Drawing.Size(620, 424);
            this.tblCalendar.TabIndex = 1;
            // 
            // lblWeekday0
            // 
            this.lblWeekday0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblWeekday0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWeekday0.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblWeekday0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblWeekday0.Location = new System.Drawing.Point(0, 0);
            this.lblWeekday0.Margin = new System.Windows.Forms.Padding(0);
            this.lblWeekday0.Name = "lblWeekday0";
            this.lblWeekday0.Size = new System.Drawing.Size(88, 28);
            this.lblWeekday0.TabIndex = 0;
            this.lblWeekday0.Text = "SUN";
            this.lblWeekday0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWeekday1
            // 
            this.lblWeekday1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblWeekday1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWeekday1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblWeekday1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblWeekday1.Location = new System.Drawing.Point(88, 0);
            this.lblWeekday1.Margin = new System.Windows.Forms.Padding(0);
            this.lblWeekday1.Name = "lblWeekday1";
            this.lblWeekday1.Size = new System.Drawing.Size(88, 28);
            this.lblWeekday1.TabIndex = 1;
            this.lblWeekday1.Text = "MON";
            this.lblWeekday1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWeekday2
            // 
            this.lblWeekday2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblWeekday2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWeekday2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblWeekday2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblWeekday2.Location = new System.Drawing.Point(176, 0);
            this.lblWeekday2.Margin = new System.Windows.Forms.Padding(0);
            this.lblWeekday2.Name = "lblWeekday2";
            this.lblWeekday2.Size = new System.Drawing.Size(88, 28);
            this.lblWeekday2.TabIndex = 2;
            this.lblWeekday2.Text = "TUE";
            this.lblWeekday2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWeekday3
            // 
            this.lblWeekday3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblWeekday3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWeekday3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblWeekday3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblWeekday3.Location = new System.Drawing.Point(264, 0);
            this.lblWeekday3.Margin = new System.Windows.Forms.Padding(0);
            this.lblWeekday3.Name = "lblWeekday3";
            this.lblWeekday3.Size = new System.Drawing.Size(88, 28);
            this.lblWeekday3.TabIndex = 3;
            this.lblWeekday3.Text = "WED";
            this.lblWeekday3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWeekday4
            // 
            this.lblWeekday4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblWeekday4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWeekday4.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblWeekday4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblWeekday4.Location = new System.Drawing.Point(352, 0);
            this.lblWeekday4.Margin = new System.Windows.Forms.Padding(0);
            this.lblWeekday4.Name = "lblWeekday4";
            this.lblWeekday4.Size = new System.Drawing.Size(88, 28);
            this.lblWeekday4.TabIndex = 4;
            this.lblWeekday4.Text = "THU";
            this.lblWeekday4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWeekday5
            // 
            this.lblWeekday5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblWeekday5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWeekday5.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblWeekday5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblWeekday5.Location = new System.Drawing.Point(440, 0);
            this.lblWeekday5.Margin = new System.Windows.Forms.Padding(0);
            this.lblWeekday5.Name = "lblWeekday5";
            this.lblWeekday5.Size = new System.Drawing.Size(88, 28);
            this.lblWeekday5.TabIndex = 5;
            this.lblWeekday5.Text = "FRI";
            this.lblWeekday5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWeekday6
            // 
            this.lblWeekday6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblWeekday6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWeekday6.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblWeekday6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblWeekday6.Location = new System.Drawing.Point(528, 0);
            this.lblWeekday6.Margin = new System.Windows.Forms.Padding(0);
            this.lblWeekday6.Name = "lblWeekday6";
            this.lblWeekday6.Size = new System.Drawing.Size(92, 28);
            this.lblWeekday6.TabIndex = 6;
            this.lblWeekday6.Text = "SAT";
            this.lblWeekday6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCell0
            // 
            this.pnlCell0.Location = new System.Drawing.Point(3, 31);
            this.pnlCell0.Name = "pnlCell0";
            this.pnlCell0.Size = new System.Drawing.Size(82, 73);
            this.pnlCell0.TabIndex = 7;
            // 
            // pnlCell1
            // 
            this.pnlCell1.Location = new System.Drawing.Point(91, 31);
            this.pnlCell1.Name = "pnlCell1";
            this.pnlCell1.Size = new System.Drawing.Size(82, 73);
            this.pnlCell1.TabIndex = 8;
            // 
            // pnlCell2
            // 
            this.pnlCell2.Location = new System.Drawing.Point(179, 31);
            this.pnlCell2.Name = "pnlCell2";
            this.pnlCell2.Size = new System.Drawing.Size(82, 73);
            this.pnlCell2.TabIndex = 9;
            // 
            // pnlCell3
            // 
            this.pnlCell3.Location = new System.Drawing.Point(267, 31);
            this.pnlCell3.Name = "pnlCell3";
            this.pnlCell3.Size = new System.Drawing.Size(82, 73);
            this.pnlCell3.TabIndex = 10;
            // 
            // pnlCell4
            // 
            this.pnlCell4.Location = new System.Drawing.Point(355, 31);
            this.pnlCell4.Name = "pnlCell4";
            this.pnlCell4.Size = new System.Drawing.Size(82, 73);
            this.pnlCell4.TabIndex = 11;
            // 
            // pnlCell5
            // 
            this.pnlCell5.Location = new System.Drawing.Point(443, 31);
            this.pnlCell5.Name = "pnlCell5";
            this.pnlCell5.Size = new System.Drawing.Size(82, 73);
            this.pnlCell5.TabIndex = 12;
            // 
            // pnlCell6
            // 
            this.pnlCell6.Location = new System.Drawing.Point(531, 31);
            this.pnlCell6.Name = "pnlCell6";
            this.pnlCell6.Size = new System.Drawing.Size(86, 73);
            this.pnlCell6.TabIndex = 13;
            // 
            // pnlCell7
            // 
            this.pnlCell7.Location = new System.Drawing.Point(3, 110);
            this.pnlCell7.Name = "pnlCell7";
            this.pnlCell7.Size = new System.Drawing.Size(82, 73);
            this.pnlCell7.TabIndex = 14;
            // 
            // pnlCell8
            // 
            this.pnlCell8.Location = new System.Drawing.Point(91, 110);
            this.pnlCell8.Name = "pnlCell8";
            this.pnlCell8.Size = new System.Drawing.Size(82, 73);
            this.pnlCell8.TabIndex = 15;
            // 
            // pnlCell9
            // 
            this.pnlCell9.Location = new System.Drawing.Point(179, 110);
            this.pnlCell9.Name = "pnlCell9";
            this.pnlCell9.Size = new System.Drawing.Size(82, 73);
            this.pnlCell9.TabIndex = 16;
            // 
            // pnlCell10
            // 
            this.pnlCell10.Location = new System.Drawing.Point(267, 110);
            this.pnlCell10.Name = "pnlCell10";
            this.pnlCell10.Size = new System.Drawing.Size(82, 73);
            this.pnlCell10.TabIndex = 17;
            // 
            // pnlCell11
            // 
            this.pnlCell11.Location = new System.Drawing.Point(355, 110);
            this.pnlCell11.Name = "pnlCell11";
            this.pnlCell11.Size = new System.Drawing.Size(82, 73);
            this.pnlCell11.TabIndex = 18;
            // 
            // pnlCell12
            // 
            this.pnlCell12.Location = new System.Drawing.Point(443, 110);
            this.pnlCell12.Name = "pnlCell12";
            this.pnlCell12.Size = new System.Drawing.Size(82, 73);
            this.pnlCell12.TabIndex = 19;
            // 
            // pnlCell13
            // 
            this.pnlCell13.Location = new System.Drawing.Point(531, 110);
            this.pnlCell13.Name = "pnlCell13";
            this.pnlCell13.Size = new System.Drawing.Size(86, 73);
            this.pnlCell13.TabIndex = 20;
            // 
            // pnlCell14
            // 
            this.pnlCell14.Location = new System.Drawing.Point(3, 189);
            this.pnlCell14.Name = "pnlCell14";
            this.pnlCell14.Size = new System.Drawing.Size(82, 73);
            this.pnlCell14.TabIndex = 21;
            // 
            // pnlCell15
            // 
            this.pnlCell15.Location = new System.Drawing.Point(91, 189);
            this.pnlCell15.Name = "pnlCell15";
            this.pnlCell15.Size = new System.Drawing.Size(82, 73);
            this.pnlCell15.TabIndex = 22;
            // 
            // pnlCell16
            // 
            this.pnlCell16.Location = new System.Drawing.Point(179, 189);
            this.pnlCell16.Name = "pnlCell16";
            this.pnlCell16.Size = new System.Drawing.Size(82, 73);
            this.pnlCell16.TabIndex = 23;
            // 
            // pnlCell17
            // 
            this.pnlCell17.Location = new System.Drawing.Point(267, 189);
            this.pnlCell17.Name = "pnlCell17";
            this.pnlCell17.Size = new System.Drawing.Size(82, 73);
            this.pnlCell17.TabIndex = 24;
            // 
            // pnlCell18
            // 
            this.pnlCell18.Location = new System.Drawing.Point(355, 189);
            this.pnlCell18.Name = "pnlCell18";
            this.pnlCell18.Size = new System.Drawing.Size(82, 73);
            this.pnlCell18.TabIndex = 25;
            // 
            // pnlCell19
            // 
            this.pnlCell19.Location = new System.Drawing.Point(443, 189);
            this.pnlCell19.Name = "pnlCell19";
            this.pnlCell19.Size = new System.Drawing.Size(82, 73);
            this.pnlCell19.TabIndex = 26;
            // 
            // pnlCell20
            // 
            this.pnlCell20.Location = new System.Drawing.Point(531, 189);
            this.pnlCell20.Name = "pnlCell20";
            this.pnlCell20.Size = new System.Drawing.Size(86, 73);
            this.pnlCell20.TabIndex = 27;
            // 
            // pnlCell21
            // 
            this.pnlCell21.Location = new System.Drawing.Point(3, 268);
            this.pnlCell21.Name = "pnlCell21";
            this.pnlCell21.Size = new System.Drawing.Size(82, 73);
            this.pnlCell21.TabIndex = 28;
            // 
            // pnlCell22
            // 
            this.pnlCell22.Location = new System.Drawing.Point(91, 268);
            this.pnlCell22.Name = "pnlCell22";
            this.pnlCell22.Size = new System.Drawing.Size(82, 73);
            this.pnlCell22.TabIndex = 29;
            // 
            // pnlCell23
            // 
            this.pnlCell23.Location = new System.Drawing.Point(179, 268);
            this.pnlCell23.Name = "pnlCell23";
            this.pnlCell23.Size = new System.Drawing.Size(82, 73);
            this.pnlCell23.TabIndex = 30;
            // 
            // pnlCell24
            // 
            this.pnlCell24.Location = new System.Drawing.Point(267, 268);
            this.pnlCell24.Name = "pnlCell24";
            this.pnlCell24.Size = new System.Drawing.Size(82, 73);
            this.pnlCell24.TabIndex = 31;
            // 
            // pnlCell25
            // 
            this.pnlCell25.Location = new System.Drawing.Point(355, 268);
            this.pnlCell25.Name = "pnlCell25";
            this.pnlCell25.Size = new System.Drawing.Size(82, 73);
            this.pnlCell25.TabIndex = 32;
            // 
            // pnlCell26
            // 
            this.pnlCell26.Location = new System.Drawing.Point(443, 268);
            this.pnlCell26.Name = "pnlCell26";
            this.pnlCell26.Size = new System.Drawing.Size(82, 73);
            this.pnlCell26.TabIndex = 33;
            // 
            // pnlCell27
            // 
            this.pnlCell27.Location = new System.Drawing.Point(531, 268);
            this.pnlCell27.Name = "pnlCell27";
            this.pnlCell27.Size = new System.Drawing.Size(86, 73);
            this.pnlCell27.TabIndex = 34;
            // 
            // pnlCell28
            // 
            this.pnlCell28.Location = new System.Drawing.Point(3, 347);
            this.pnlCell28.Name = "pnlCell28";
            this.pnlCell28.Size = new System.Drawing.Size(82, 74);
            this.pnlCell28.TabIndex = 35;
            // 
            // pnlCell29
            // 
            this.pnlCell29.Location = new System.Drawing.Point(91, 347);
            this.pnlCell29.Name = "pnlCell29";
            this.pnlCell29.Size = new System.Drawing.Size(82, 74);
            this.pnlCell29.TabIndex = 36;
            // 
            // pnlCell30
            // 
            this.pnlCell30.Location = new System.Drawing.Point(179, 347);
            this.pnlCell30.Name = "pnlCell30";
            this.pnlCell30.Size = new System.Drawing.Size(82, 74);
            this.pnlCell30.TabIndex = 37;
            // 
            // pnlCell31
            // 
            this.pnlCell31.Location = new System.Drawing.Point(267, 347);
            this.pnlCell31.Name = "pnlCell31";
            this.pnlCell31.Size = new System.Drawing.Size(82, 74);
            this.pnlCell31.TabIndex = 38;
            // 
            // pnlCell32
            // 
            this.pnlCell32.Location = new System.Drawing.Point(355, 347);
            this.pnlCell32.Name = "pnlCell32";
            this.pnlCell32.Size = new System.Drawing.Size(82, 74);
            this.pnlCell32.TabIndex = 39;
            // 
            // pnlCell33
            // 
            this.pnlCell33.Location = new System.Drawing.Point(443, 347);
            this.pnlCell33.Name = "pnlCell33";
            this.pnlCell33.Size = new System.Drawing.Size(82, 74);
            this.pnlCell33.TabIndex = 40;
            // 
            // pnlCell34
            // 
            this.pnlCell34.Location = new System.Drawing.Point(531, 347);
            this.pnlCell34.Name = "pnlCell34";
            this.pnlCell34.Size = new System.Drawing.Size(86, 74);
            this.pnlCell34.TabIndex = 41;
            // 
            // flpCalendarLegend
            // 
            this.flpCalendarLegend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.flpCalendarLegend.Controls.Add(this.pnlLegendAcademic);
            this.flpCalendarLegend.Controls.Add(this.pnlLegendWork);
            this.flpCalendarLegend.Controls.Add(this.pnlLegendPersonal);
            this.flpCalendarLegend.Controls.Add(this.pnlLegendEvent);
            this.flpCalendarLegend.Controls.Add(this.pnlLegendOrganisational);
            this.flpCalendarLegend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpCalendarLegend.Location = new System.Drawing.Point(14, 486);
            this.flpCalendarLegend.Margin = new System.Windows.Forms.Padding(0);
            this.flpCalendarLegend.Name = "flpCalendarLegend";
            this.flpCalendarLegend.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flpCalendarLegend.Size = new System.Drawing.Size(620, 42);
            this.flpCalendarLegend.TabIndex = 2;
            this.flpCalendarLegend.WrapContents = false;
            // 
            // pnlLegendAcademic
            // 
            this.pnlLegendAcademic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlLegendAcademic.Controls.Add(this.lblLegendDotAcademic);
            this.pnlLegendAcademic.Controls.Add(this.lblLegendTextAcademic);
            this.pnlLegendAcademic.Location = new System.Drawing.Point(0, 8);
            this.pnlLegendAcademic.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlLegendAcademic.Name = "pnlLegendAcademic";
            this.pnlLegendAcademic.Size = new System.Drawing.Size(108, 24);
            this.pnlLegendAcademic.TabIndex = 0;
            // 
            // lblLegendDotAcademic
            // 
            this.lblLegendDotAcademic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblLegendDotAcademic.Location = new System.Drawing.Point(0, 7);
            this.lblLegendDotAcademic.Name = "lblLegendDotAcademic";
            this.lblLegendDotAcademic.Size = new System.Drawing.Size(12, 12);
            this.lblLegendDotAcademic.TabIndex = 0;
            // 
            // lblLegendTextAcademic
            // 
            this.lblLegendTextAcademic.AutoSize = true;
            this.lblLegendTextAcademic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblLegendTextAcademic.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLegendTextAcademic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblLegendTextAcademic.Location = new System.Drawing.Point(18, 4);
            this.lblLegendTextAcademic.Name = "lblLegendTextAcademic";
            this.lblLegendTextAcademic.Size = new System.Drawing.Size(75, 20);
            this.lblLegendTextAcademic.TabIndex = 1;
            this.lblLegendTextAcademic.Text = "Academic";
            // 
            // pnlLegendWork
            // 
            this.pnlLegendWork.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlLegendWork.Controls.Add(this.lblLegendDotWork);
            this.pnlLegendWork.Controls.Add(this.lblLegendTextWork);
            this.pnlLegendWork.Location = new System.Drawing.Point(118, 8);
            this.pnlLegendWork.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlLegendWork.Name = "pnlLegendWork";
            this.pnlLegendWork.Size = new System.Drawing.Size(84, 24);
            this.pnlLegendWork.TabIndex = 1;
            // 
            // lblLegendDotWork
            // 
            this.lblLegendDotWork.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(85)))), ((int)(((byte)(247)))));
            this.lblLegendDotWork.Location = new System.Drawing.Point(0, 7);
            this.lblLegendDotWork.Name = "lblLegendDotWork";
            this.lblLegendDotWork.Size = new System.Drawing.Size(12, 12);
            this.lblLegendDotWork.TabIndex = 0;
            // 
            // lblLegendTextWork
            // 
            this.lblLegendTextWork.AutoSize = true;
            this.lblLegendTextWork.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblLegendTextWork.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLegendTextWork.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblLegendTextWork.Location = new System.Drawing.Point(18, 4);
            this.lblLegendTextWork.Name = "lblLegendTextWork";
            this.lblLegendTextWork.Size = new System.Drawing.Size(43, 20);
            this.lblLegendTextWork.TabIndex = 1;
            this.lblLegendTextWork.Text = "Work";
            // 
            // pnlLegendPersonal
            // 
            this.pnlLegendPersonal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlLegendPersonal.Controls.Add(this.lblLegendDotPersonal);
            this.pnlLegendPersonal.Controls.Add(this.lblLegendTextPersonal);
            this.pnlLegendPersonal.Location = new System.Drawing.Point(212, 8);
            this.pnlLegendPersonal.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlLegendPersonal.Name = "pnlLegendPersonal";
            this.pnlLegendPersonal.Size = new System.Drawing.Size(100, 24);
            this.pnlLegendPersonal.TabIndex = 2;
            // 
            // lblLegendDotPersonal
            // 
            this.lblLegendDotPersonal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblLegendDotPersonal.Location = new System.Drawing.Point(0, 7);
            this.lblLegendDotPersonal.Name = "lblLegendDotPersonal";
            this.lblLegendDotPersonal.Size = new System.Drawing.Size(12, 12);
            this.lblLegendDotPersonal.TabIndex = 0;
            // 
            // lblLegendTextPersonal
            // 
            this.lblLegendTextPersonal.AutoSize = true;
            this.lblLegendTextPersonal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblLegendTextPersonal.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLegendTextPersonal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblLegendTextPersonal.Location = new System.Drawing.Point(18, 4);
            this.lblLegendTextPersonal.Name = "lblLegendTextPersonal";
            this.lblLegendTextPersonal.Size = new System.Drawing.Size(64, 20);
            this.lblLegendTextPersonal.TabIndex = 1;
            this.lblLegendTextPersonal.Text = "Personal";
            // 
            // pnlLegendEvent
            // 
            this.pnlLegendEvent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlLegendEvent.Controls.Add(this.lblLegendDotEvent);
            this.pnlLegendEvent.Controls.Add(this.lblLegendTextEvent);
            this.pnlLegendEvent.Location = new System.Drawing.Point(322, 8);
            this.pnlLegendEvent.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlLegendEvent.Name = "pnlLegendEvent";
            this.pnlLegendEvent.Size = new System.Drawing.Size(84, 24);
            this.pnlLegendEvent.TabIndex = 3;
            // 
            // lblLegendDotEvent
            // 
            this.lblLegendDotEvent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(115)))), ((int)(((byte)(22)))));
            this.lblLegendDotEvent.Location = new System.Drawing.Point(0, 7);
            this.lblLegendDotEvent.Name = "lblLegendDotEvent";
            this.lblLegendDotEvent.Size = new System.Drawing.Size(12, 12);
            this.lblLegendDotEvent.TabIndex = 0;
            // 
            // lblLegendTextEvent
            // 
            this.lblLegendTextEvent.AutoSize = true;
            this.lblLegendTextEvent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblLegendTextEvent.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLegendTextEvent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblLegendTextEvent.Location = new System.Drawing.Point(18, 4);
            this.lblLegendTextEvent.Name = "lblLegendTextEvent";
            this.lblLegendTextEvent.Size = new System.Drawing.Size(45, 20);
            this.lblLegendTextEvent.TabIndex = 1;
            this.lblLegendTextEvent.Text = "Event";
            // 
            // pnlLegendOrganisational
            // 
            this.pnlLegendOrganisational.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlLegendOrganisational.Controls.Add(this.lblLegendDotOrganisational);
            this.pnlLegendOrganisational.Controls.Add(this.lblLegendTextOrganisational);
            this.pnlLegendOrganisational.Location = new System.Drawing.Point(416, 8);
            this.pnlLegendOrganisational.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLegendOrganisational.Name = "pnlLegendOrganisational";
            this.pnlLegendOrganisational.Size = new System.Drawing.Size(126, 24);
            this.pnlLegendOrganisational.TabIndex = 4;
            // 
            // lblLegendDotOrganisational
            // 
            this.lblLegendDotOrganisational.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(191)))), ((int)(((byte)(36)))));
            this.lblLegendDotOrganisational.Location = new System.Drawing.Point(0, 7);
            this.lblLegendDotOrganisational.Name = "lblLegendDotOrganisational";
            this.lblLegendDotOrganisational.Size = new System.Drawing.Size(12, 12);
            this.lblLegendDotOrganisational.TabIndex = 0;
            // 
            // lblLegendTextOrganisational
            // 
            this.lblLegendTextOrganisational.AutoSize = true;
            this.lblLegendTextOrganisational.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblLegendTextOrganisational.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLegendTextOrganisational.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblLegendTextOrganisational.Location = new System.Drawing.Point(18, 4);
            this.lblLegendTextOrganisational.Name = "lblLegendTextOrganisational";
            this.lblLegendTextOrganisational.Size = new System.Drawing.Size(106, 20);
            this.lblLegendTextOrganisational.TabIndex = 1;
            this.lblLegendTextOrganisational.Text = "Organisational";
            // 
            // pnlSelectedDate
            // 
            this.pnlSelectedDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlSelectedDate.Controls.Add(this.tlpSelectedDateContent);
            this.pnlSelectedDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSelectedDate.Location = new System.Drawing.Point(660, 0);
            this.pnlSelectedDate.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSelectedDate.Name = "pnlSelectedDate";
            this.pnlSelectedDate.Size = new System.Drawing.Size(312, 538);
            this.pnlSelectedDate.TabIndex = 1;
            this.pnlSelectedDate.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpSelectedDateContent
            // 
            this.tlpSelectedDateContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tlpSelectedDateContent.ColumnCount = 1;
            this.tlpSelectedDateContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSelectedDateContent.Controls.Add(this.lblSelectedDate, 0, 0);
            this.tlpSelectedDateContent.Controls.Add(this.lblSelectedDateSubtitle, 0, 1);
            this.tlpSelectedDateContent.Controls.Add(this.flpSelectedDateTasks, 0, 2);
            this.tlpSelectedDateContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSelectedDateContent.Location = new System.Drawing.Point(0, 0);
            this.tlpSelectedDateContent.Name = "tlpSelectedDateContent";
            this.tlpSelectedDateContent.Padding = new System.Windows.Forms.Padding(16);
            this.tlpSelectedDateContent.RowCount = 3;
            this.tlpSelectedDateContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpSelectedDateContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpSelectedDateContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSelectedDateContent.Size = new System.Drawing.Size(312, 538);
            this.tlpSelectedDateContent.TabIndex = 0;
            // 
            // lblSelectedDate
            // 
            this.lblSelectedDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedDate.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSelectedDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblSelectedDate.Location = new System.Drawing.Point(16, 16);
            this.lblSelectedDate.Margin = new System.Windows.Forms.Padding(0);
            this.lblSelectedDate.Name = "lblSelectedDate";
            this.lblSelectedDate.Size = new System.Drawing.Size(280, 32);
            this.lblSelectedDate.TabIndex = 0;
            this.lblSelectedDate.Text = "December 14, 2026";
            this.lblSelectedDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedDateSubtitle
            // 
            this.lblSelectedDateSubtitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSelectedDateSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedDateSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSelectedDateSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblSelectedDateSubtitle.Location = new System.Drawing.Point(16, 48);
            this.lblSelectedDateSubtitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblSelectedDateSubtitle.Name = "lblSelectedDateSubtitle";
            this.lblSelectedDateSubtitle.Size = new System.Drawing.Size(280, 22);
            this.lblSelectedDateSubtitle.TabIndex = 1;
            this.lblSelectedDateSubtitle.Text = "Tasks scheduled for this day";
            this.lblSelectedDateSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpSelectedDateTasks
            // 
            this.flpSelectedDateTasks.AutoScroll = true;
            this.flpSelectedDateTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.flpSelectedDateTasks.Controls.Add(this.pnlTaskItem1);
            this.flpSelectedDateTasks.Controls.Add(this.pnlTaskItem2);
            this.flpSelectedDateTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSelectedDateTasks.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpSelectedDateTasks.Location = new System.Drawing.Point(16, 70);
            this.flpSelectedDateTasks.Margin = new System.Windows.Forms.Padding(0);
            this.flpSelectedDateTasks.Name = "flpSelectedDateTasks";
            this.flpSelectedDateTasks.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.flpSelectedDateTasks.Size = new System.Drawing.Size(280, 452);
            this.flpSelectedDateTasks.TabIndex = 2;
            this.flpSelectedDateTasks.WrapContents = false;
            this.flpSelectedDateTasks.Resize += new System.EventHandler(this.SelectedTasks_Resize);
            // 
            // pnlTaskItem1
            // 
            this.pnlTaskItem1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlTaskItem1.Controls.Add(this.lblTask1Title);
            this.pnlTaskItem1.Controls.Add(this.lblTask1Meta);
            this.pnlTaskItem1.Controls.Add(this.btnViewDetails1);
            this.pnlTaskItem1.Location = new System.Drawing.Point(0, 8);
            this.pnlTaskItem1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlTaskItem1.Name = "pnlTaskItem1";
            this.pnlTaskItem1.Size = new System.Drawing.Size(260, 128);
            this.pnlTaskItem1.TabIndex = 0;
            this.pnlTaskItem1.SizeChanged += new System.EventHandler(this.SubCardPanel_SizeChanged);
            this.pnlTaskItem1.Paint += new System.Windows.Forms.PaintEventHandler(this.SubCardPanel_Paint);
            // 
            // lblTask1Title
            // 
            this.lblTask1Title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTask1Title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTask1Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblTask1Title.Location = new System.Drawing.Point(12, 10);
            this.lblTask1Title.Name = "lblTask1Title";
            this.lblTask1Title.Size = new System.Drawing.Size(236, 40);
            this.lblTask1Title.TabIndex = 0;
            this.lblTask1Title.Text = "Review Database Assignment";
            // 
            // lblTask1Meta
            // 
            this.lblTask1Meta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTask1Meta.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTask1Meta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblTask1Meta.Location = new System.Drawing.Point(12, 54);
            this.lblTask1Meta.Name = "lblTask1Meta";
            this.lblTask1Meta.Size = new System.Drawing.Size(236, 18);
            this.lblTask1Meta.TabIndex = 1;
            this.lblTask1Meta.Text = "Academic  ·  High  ·  In Progress";
            // 
            // btnViewDetails1
            // 
            this.btnViewDetails1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnViewDetails1.CornerRadius = 6;
            this.btnViewDetails1.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnViewDetails1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnViewDetails1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnViewDetails1.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnViewDetails1.Location = new System.Drawing.Point(12, 84);
            this.btnViewDetails1.Name = "btnViewDetails1";
            this.btnViewDetails1.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnViewDetails1.Size = new System.Drawing.Size(100, 28);
            this.btnViewDetails1.TabIndex = 2;
            this.btnViewDetails1.Text = "View Details";
            this.btnViewDetails1.UseVisualStyleBackColor = false;
            // 
            // pnlTaskItem2
            // 
            this.pnlTaskItem2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlTaskItem2.Controls.Add(this.lblTask2Title);
            this.pnlTaskItem2.Controls.Add(this.lblTask2Meta);
            this.pnlTaskItem2.Controls.Add(this.btnViewDetails2);
            this.pnlTaskItem2.Location = new System.Drawing.Point(0, 146);
            this.pnlTaskItem2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlTaskItem2.Name = "pnlTaskItem2";
            this.pnlTaskItem2.Size = new System.Drawing.Size(260, 128);
            this.pnlTaskItem2.TabIndex = 1;
            this.pnlTaskItem2.SizeChanged += new System.EventHandler(this.SubCardPanel_SizeChanged);
            this.pnlTaskItem2.Paint += new System.Windows.Forms.PaintEventHandler(this.SubCardPanel_Paint);
            // 
            // lblTask2Title
            // 
            this.lblTask2Title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTask2Title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTask2Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblTask2Title.Location = new System.Drawing.Point(12, 10);
            this.lblTask2Title.Name = "lblTask2Title";
            this.lblTask2Title.Size = new System.Drawing.Size(236, 40);
            this.lblTask2Title.TabIndex = 0;
            this.lblTask2Title.Text = "Prepare for Group Discussion";
            // 
            // lblTask2Meta
            // 
            this.lblTask2Meta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTask2Meta.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTask2Meta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblTask2Meta.Location = new System.Drawing.Point(12, 54);
            this.lblTask2Meta.Name = "lblTask2Meta";
            this.lblTask2Meta.Size = new System.Drawing.Size(236, 18);
            this.lblTask2Meta.TabIndex = 1;
            this.lblTask2Meta.Text = "Personal  ·  Medium  ·  Pending";
            // 
            // btnViewDetails2
            // 
            this.btnViewDetails2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnViewDetails2.CornerRadius = 6;
            this.btnViewDetails2.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnViewDetails2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnViewDetails2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnViewDetails2.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnViewDetails2.Location = new System.Drawing.Point(12, 84);
            this.btnViewDetails2.Name = "btnViewDetails2";
            this.btnViewDetails2.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnViewDetails2.Size = new System.Drawing.Size(100, 28);
            this.btnViewDetails2.TabIndex = 2;
            this.btnViewDetails2.Text = "View Details";
            this.btnViewDetails2.UseVisualStyleBackColor = false;
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlSummary.Controls.Add(this.tlpSummaryCards);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummary.Location = new System.Drawing.Point(0, 550);
            this.pnlSummary.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(972, 112);
            this.pnlSummary.TabIndex = 1;
            // 
            // tlpSummaryCards
            // 
            this.tlpSummaryCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlpSummaryCards.ColumnCount = 3;
            this.tlpSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            this.tlpSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            this.tlpSummaryCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3334F));
            this.tlpSummaryCards.Controls.Add(this.pnlSummaryTasks, 0, 0);
            this.tlpSummaryCards.Controls.Add(this.pnlSummaryCompleted, 1, 0);
            this.tlpSummaryCards.Controls.Add(this.pnlSummaryUpcoming, 2, 0);
            this.tlpSummaryCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSummaryCards.Location = new System.Drawing.Point(0, 0);
            this.tlpSummaryCards.Name = "tlpSummaryCards";
            this.tlpSummaryCards.RowCount = 1;
            this.tlpSummaryCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSummaryCards.Size = new System.Drawing.Size(972, 112);
            this.tlpSummaryCards.TabIndex = 0;
            // 
            // pnlSummaryTasks
            // 
            this.pnlSummaryTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlSummaryTasks.Controls.Add(this.lblTasksThisMonthValue);
            this.pnlSummaryTasks.Controls.Add(this.lblTasksThisMonth);
            this.pnlSummaryTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummaryTasks.Location = new System.Drawing.Point(0, 0);
            this.pnlSummaryTasks.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSummaryTasks.Name = "pnlSummaryTasks";
            this.pnlSummaryTasks.Size = new System.Drawing.Size(311, 112);
            this.pnlSummaryTasks.TabIndex = 0;
            this.pnlSummaryTasks.SizeChanged += new System.EventHandler(this.SubCardPanel_SizeChanged);
            this.pnlSummaryTasks.Paint += new System.Windows.Forms.PaintEventHandler(this.SubCardPanel_Paint);
            // 
            // lblTasksThisMonthValue
            // 
            this.lblTasksThisMonthValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTasksThisMonthValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTasksThisMonthValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTasksThisMonthValue.Location = new System.Drawing.Point(16, 12);
            this.lblTasksThisMonthValue.Name = "lblTasksThisMonthValue";
            this.lblTasksThisMonthValue.Size = new System.Drawing.Size(160, 40);
            this.lblTasksThisMonthValue.TabIndex = 0;
            this.lblTasksThisMonthValue.Text = "12";
            // 
            // lblTasksThisMonth
            // 
            this.lblTasksThisMonth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTasksThisMonth.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTasksThisMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblTasksThisMonth.Location = new System.Drawing.Point(16, 58);
            this.lblTasksThisMonth.Name = "lblTasksThisMonth";
            this.lblTasksThisMonth.Size = new System.Drawing.Size(200, 20);
            this.lblTasksThisMonth.TabIndex = 1;
            this.lblTasksThisMonth.Text = "Tasks This Month";
            // 
            // pnlSummaryCompleted
            // 
            this.pnlSummaryCompleted.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlSummaryCompleted.Controls.Add(this.lblCompletedTasksValue);
            this.pnlSummaryCompleted.Controls.Add(this.lblCompletedTasks);
            this.pnlSummaryCompleted.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummaryCompleted.Location = new System.Drawing.Point(323, 0);
            this.pnlSummaryCompleted.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlSummaryCompleted.Name = "pnlSummaryCompleted";
            this.pnlSummaryCompleted.Size = new System.Drawing.Size(311, 112);
            this.pnlSummaryCompleted.TabIndex = 1;
            this.pnlSummaryCompleted.SizeChanged += new System.EventHandler(this.SubCardPanel_SizeChanged);
            this.pnlSummaryCompleted.Paint += new System.Windows.Forms.PaintEventHandler(this.SubCardPanel_Paint);
            // 
            // lblCompletedTasksValue
            // 
            this.lblCompletedTasksValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCompletedTasksValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblCompletedTasksValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblCompletedTasksValue.Location = new System.Drawing.Point(16, 12);
            this.lblCompletedTasksValue.Name = "lblCompletedTasksValue";
            this.lblCompletedTasksValue.Size = new System.Drawing.Size(160, 40);
            this.lblCompletedTasksValue.TabIndex = 0;
            this.lblCompletedTasksValue.Text = "5";
            // 
            // lblCompletedTasks
            // 
            this.lblCompletedTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCompletedTasks.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCompletedTasks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblCompletedTasks.Location = new System.Drawing.Point(16, 58);
            this.lblCompletedTasks.Name = "lblCompletedTasks";
            this.lblCompletedTasks.Size = new System.Drawing.Size(200, 20);
            this.lblCompletedTasks.TabIndex = 1;
            this.lblCompletedTasks.Text = "Completed";
            // 
            // pnlSummaryUpcoming
            // 
            this.pnlSummaryUpcoming.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlSummaryUpcoming.Controls.Add(this.lblUpcomingTasksValue);
            this.pnlSummaryUpcoming.Controls.Add(this.lblUpcomingTasks);
            this.pnlSummaryUpcoming.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummaryUpcoming.Location = new System.Drawing.Point(646, 0);
            this.pnlSummaryUpcoming.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSummaryUpcoming.Name = "pnlSummaryUpcoming";
            this.pnlSummaryUpcoming.Size = new System.Drawing.Size(326, 112);
            this.pnlSummaryUpcoming.TabIndex = 2;
            this.pnlSummaryUpcoming.SizeChanged += new System.EventHandler(this.SubCardPanel_SizeChanged);
            this.pnlSummaryUpcoming.Paint += new System.Windows.Forms.PaintEventHandler(this.SubCardPanel_Paint);
            // 
            // lblUpcomingTasksValue
            // 
            this.lblUpcomingTasksValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUpcomingTasksValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblUpcomingTasksValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(191)))), ((int)(((byte)(36)))));
            this.lblUpcomingTasksValue.Location = new System.Drawing.Point(16, 12);
            this.lblUpcomingTasksValue.Name = "lblUpcomingTasksValue";
            this.lblUpcomingTasksValue.Size = new System.Drawing.Size(160, 40);
            this.lblUpcomingTasksValue.TabIndex = 0;
            this.lblUpcomingTasksValue.Text = "7";
            // 
            // lblUpcomingTasks
            // 
            this.lblUpcomingTasks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUpcomingTasks.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUpcomingTasks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblUpcomingTasks.Location = new System.Drawing.Point(16, 58);
            this.lblUpcomingTasks.Name = "lblUpcomingTasks";
            this.lblUpcomingTasks.Size = new System.Drawing.Size(200, 20);
            this.lblUpcomingTasks.TabIndex = 1;
            this.lblUpcomingTasks.Text = "Upcoming";
            // 
            // lblDay0
            // 
            this.lblDay0.Location = new System.Drawing.Point(0, 0);
            this.lblDay0.Name = "lblDay0";
            this.lblDay0.Size = new System.Drawing.Size(100, 23);
            this.lblDay0.TabIndex = 0;
            // 
            // lblDay1
            // 
            this.lblDay1.Location = new System.Drawing.Point(0, 0);
            this.lblDay1.Name = "lblDay1";
            this.lblDay1.Size = new System.Drawing.Size(100, 23);
            this.lblDay1.TabIndex = 0;
            // 
            // lblDay2
            // 
            this.lblDay2.Location = new System.Drawing.Point(0, 0);
            this.lblDay2.Name = "lblDay2";
            this.lblDay2.Size = new System.Drawing.Size(100, 23);
            this.lblDay2.TabIndex = 0;
            // 
            // lblDay3
            // 
            this.lblDay3.Location = new System.Drawing.Point(0, 0);
            this.lblDay3.Name = "lblDay3";
            this.lblDay3.Size = new System.Drawing.Size(100, 23);
            this.lblDay3.TabIndex = 0;
            // 
            // lblDay4
            // 
            this.lblDay4.Location = new System.Drawing.Point(0, 0);
            this.lblDay4.Name = "lblDay4";
            this.lblDay4.Size = new System.Drawing.Size(100, 23);
            this.lblDay4.TabIndex = 0;
            // 
            // lblDay5
            // 
            this.lblDay5.Location = new System.Drawing.Point(0, 0);
            this.lblDay5.Name = "lblDay5";
            this.lblDay5.Size = new System.Drawing.Size(100, 23);
            this.lblDay5.TabIndex = 0;
            // 
            // lblDay6
            // 
            this.lblDay6.Location = new System.Drawing.Point(0, 0);
            this.lblDay6.Name = "lblDay6";
            this.lblDay6.Size = new System.Drawing.Size(100, 23);
            this.lblDay6.TabIndex = 0;
            // 
            // lblDay7
            // 
            this.lblDay7.Location = new System.Drawing.Point(0, 0);
            this.lblDay7.Name = "lblDay7";
            this.lblDay7.Size = new System.Drawing.Size(100, 23);
            this.lblDay7.TabIndex = 0;
            // 
            // lblDay8
            // 
            this.lblDay8.Location = new System.Drawing.Point(0, 0);
            this.lblDay8.Name = "lblDay8";
            this.lblDay8.Size = new System.Drawing.Size(100, 23);
            this.lblDay8.TabIndex = 0;
            // 
            // lblDay9
            // 
            this.lblDay9.Location = new System.Drawing.Point(0, 0);
            this.lblDay9.Name = "lblDay9";
            this.lblDay9.Size = new System.Drawing.Size(100, 23);
            this.lblDay9.TabIndex = 0;
            // 
            // lblDay10
            // 
            this.lblDay10.Location = new System.Drawing.Point(0, 0);
            this.lblDay10.Name = "lblDay10";
            this.lblDay10.Size = new System.Drawing.Size(100, 23);
            this.lblDay10.TabIndex = 0;
            // 
            // lblDay11
            // 
            this.lblDay11.Location = new System.Drawing.Point(0, 0);
            this.lblDay11.Name = "lblDay11";
            this.lblDay11.Size = new System.Drawing.Size(100, 23);
            this.lblDay11.TabIndex = 0;
            // 
            // lblDay12
            // 
            this.lblDay12.Location = new System.Drawing.Point(0, 0);
            this.lblDay12.Name = "lblDay12";
            this.lblDay12.Size = new System.Drawing.Size(100, 23);
            this.lblDay12.TabIndex = 0;
            // 
            // lblDay13
            // 
            this.lblDay13.Location = new System.Drawing.Point(0, 0);
            this.lblDay13.Name = "lblDay13";
            this.lblDay13.Size = new System.Drawing.Size(100, 23);
            this.lblDay13.TabIndex = 0;
            // 
            // lblDay14
            // 
            this.lblDay14.Location = new System.Drawing.Point(0, 0);
            this.lblDay14.Name = "lblDay14";
            this.lblDay14.Size = new System.Drawing.Size(100, 23);
            this.lblDay14.TabIndex = 0;
            // 
            // lblEvent14
            // 
            this.lblEvent14.Location = new System.Drawing.Point(0, 0);
            this.lblEvent14.Name = "lblEvent14";
            this.lblEvent14.Size = new System.Drawing.Size(100, 23);
            this.lblEvent14.TabIndex = 0;
            // 
            // lblDay15
            // 
            this.lblDay15.Location = new System.Drawing.Point(0, 0);
            this.lblDay15.Name = "lblDay15";
            this.lblDay15.Size = new System.Drawing.Size(100, 23);
            this.lblDay15.TabIndex = 0;
            // 
            // lblEvent15
            // 
            this.lblEvent15.Location = new System.Drawing.Point(0, 0);
            this.lblEvent15.Name = "lblEvent15";
            this.lblEvent15.Size = new System.Drawing.Size(100, 23);
            this.lblEvent15.TabIndex = 0;
            // 
            // lblDay16
            // 
            this.lblDay16.Location = new System.Drawing.Point(0, 0);
            this.lblDay16.Name = "lblDay16";
            this.lblDay16.Size = new System.Drawing.Size(100, 23);
            this.lblDay16.TabIndex = 0;
            // 
            // lblEvent16
            // 
            this.lblEvent16.Location = new System.Drawing.Point(0, 0);
            this.lblEvent16.Name = "lblEvent16";
            this.lblEvent16.Size = new System.Drawing.Size(100, 23);
            this.lblEvent16.TabIndex = 0;
            // 
            // lblDay17
            // 
            this.lblDay17.Location = new System.Drawing.Point(0, 0);
            this.lblDay17.Name = "lblDay17";
            this.lblDay17.Size = new System.Drawing.Size(100, 23);
            this.lblDay17.TabIndex = 0;
            // 
            // lblEvent17
            // 
            this.lblEvent17.Location = new System.Drawing.Point(0, 0);
            this.lblEvent17.Name = "lblEvent17";
            this.lblEvent17.Size = new System.Drawing.Size(100, 23);
            this.lblEvent17.TabIndex = 0;
            // 
            // lblDay18
            // 
            this.lblDay18.Location = new System.Drawing.Point(0, 0);
            this.lblDay18.Name = "lblDay18";
            this.lblDay18.Size = new System.Drawing.Size(100, 23);
            this.lblDay18.TabIndex = 0;
            // 
            // lblEvent18
            // 
            this.lblEvent18.Location = new System.Drawing.Point(0, 0);
            this.lblEvent18.Name = "lblEvent18";
            this.lblEvent18.Size = new System.Drawing.Size(100, 23);
            this.lblEvent18.TabIndex = 0;
            // 
            // lblDay19
            // 
            this.lblDay19.Location = new System.Drawing.Point(0, 0);
            this.lblDay19.Name = "lblDay19";
            this.lblDay19.Size = new System.Drawing.Size(100, 23);
            this.lblDay19.TabIndex = 0;
            // 
            // lblEvent19
            // 
            this.lblEvent19.Location = new System.Drawing.Point(0, 0);
            this.lblEvent19.Name = "lblEvent19";
            this.lblEvent19.Size = new System.Drawing.Size(100, 23);
            this.lblEvent19.TabIndex = 0;
            // 
            // lblDay20
            // 
            this.lblDay20.Location = new System.Drawing.Point(0, 0);
            this.lblDay20.Name = "lblDay20";
            this.lblDay20.Size = new System.Drawing.Size(100, 23);
            this.lblDay20.TabIndex = 0;
            // 
            // lblEvent20
            // 
            this.lblEvent20.Location = new System.Drawing.Point(0, 0);
            this.lblEvent20.Name = "lblEvent20";
            this.lblEvent20.Size = new System.Drawing.Size(100, 23);
            this.lblEvent20.TabIndex = 0;
            // 
            // lblDay21
            // 
            this.lblDay21.Location = new System.Drawing.Point(0, 0);
            this.lblDay21.Name = "lblDay21";
            this.lblDay21.Size = new System.Drawing.Size(100, 23);
            this.lblDay21.TabIndex = 0;
            // 
            // lblDay22
            // 
            this.lblDay22.Location = new System.Drawing.Point(0, 0);
            this.lblDay22.Name = "lblDay22";
            this.lblDay22.Size = new System.Drawing.Size(100, 23);
            this.lblDay22.TabIndex = 0;
            // 
            // lblDay23
            // 
            this.lblDay23.Location = new System.Drawing.Point(0, 0);
            this.lblDay23.Name = "lblDay23";
            this.lblDay23.Size = new System.Drawing.Size(100, 23);
            this.lblDay23.TabIndex = 0;
            // 
            // lblDay24
            // 
            this.lblDay24.Location = new System.Drawing.Point(0, 0);
            this.lblDay24.Name = "lblDay24";
            this.lblDay24.Size = new System.Drawing.Size(100, 23);
            this.lblDay24.TabIndex = 0;
            // 
            // lblDay25
            // 
            this.lblDay25.Location = new System.Drawing.Point(0, 0);
            this.lblDay25.Name = "lblDay25";
            this.lblDay25.Size = new System.Drawing.Size(100, 23);
            this.lblDay25.TabIndex = 0;
            // 
            // lblDay26
            // 
            this.lblDay26.Location = new System.Drawing.Point(0, 0);
            this.lblDay26.Name = "lblDay26";
            this.lblDay26.Size = new System.Drawing.Size(100, 23);
            this.lblDay26.TabIndex = 0;
            // 
            // lblDay27
            // 
            this.lblDay27.Location = new System.Drawing.Point(0, 0);
            this.lblDay27.Name = "lblDay27";
            this.lblDay27.Size = new System.Drawing.Size(100, 23);
            this.lblDay27.TabIndex = 0;
            // 
            // lblDay28
            // 
            this.lblDay28.Location = new System.Drawing.Point(0, 0);
            this.lblDay28.Name = "lblDay28";
            this.lblDay28.Size = new System.Drawing.Size(100, 23);
            this.lblDay28.TabIndex = 0;
            // 
            // lblDay29
            // 
            this.lblDay29.Location = new System.Drawing.Point(0, 0);
            this.lblDay29.Name = "lblDay29";
            this.lblDay29.Size = new System.Drawing.Size(100, 23);
            this.lblDay29.TabIndex = 0;
            // 
            // lblDay30
            // 
            this.lblDay30.Location = new System.Drawing.Point(0, 0);
            this.lblDay30.Name = "lblDay30";
            this.lblDay30.Size = new System.Drawing.Size(100, 23);
            this.lblDay30.TabIndex = 0;
            // 
            // lblDay31
            // 
            this.lblDay31.Location = new System.Drawing.Point(0, 0);
            this.lblDay31.Name = "lblDay31";
            this.lblDay31.Size = new System.Drawing.Size(100, 23);
            this.lblDay31.TabIndex = 0;
            // 
            // lblDay32
            // 
            this.lblDay32.Location = new System.Drawing.Point(0, 0);
            this.lblDay32.Name = "lblDay32";
            this.lblDay32.Size = new System.Drawing.Size(100, 23);
            this.lblDay32.TabIndex = 0;
            // 
            // lblDay33
            // 
            this.lblDay33.Location = new System.Drawing.Point(0, 0);
            this.lblDay33.Name = "lblDay33";
            this.lblDay33.Size = new System.Drawing.Size(100, 23);
            this.lblDay33.TabIndex = 0;
            // 
            // lblDay34
            // 
            this.lblDay34.Location = new System.Drawing.Point(0, 0);
            this.lblDay34.Name = "lblDay34";
            this.lblDay34.Size = new System.Drawing.Size(100, 23);
            this.lblDay34.TabIndex = 0;
            // 
            // FrmCalendar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.ClientSize = new System.Drawing.Size(1250, 850);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1050, 700);
            this.Name = "FrmCalendar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calendar";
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
            this.tlpCalendarArea.ResumeLayout(false);
            this.pnlCalendar.ResumeLayout(false);
            this.tlpCalendarWrapper.ResumeLayout(false);
            this.tlpCalendarHeader.ResumeLayout(false);
            this.tblCalendar.ResumeLayout(false);
            this.flpCalendarLegend.ResumeLayout(false);
            this.pnlLegendAcademic.ResumeLayout(false);
            this.pnlLegendAcademic.PerformLayout();
            this.pnlLegendWork.ResumeLayout(false);
            this.pnlLegendWork.PerformLayout();
            this.pnlLegendPersonal.ResumeLayout(false);
            this.pnlLegendPersonal.PerformLayout();
            this.pnlLegendEvent.ResumeLayout(false);
            this.pnlLegendEvent.PerformLayout();
            this.pnlLegendOrganisational.ResumeLayout(false);
            this.pnlLegendOrganisational.PerformLayout();
            this.pnlSelectedDate.ResumeLayout(false);
            this.tlpSelectedDateContent.ResumeLayout(false);
            this.flpSelectedDateTasks.ResumeLayout(false);
            this.pnlTaskItem1.ResumeLayout(false);
            this.pnlTaskItem2.ResumeLayout(false);
            this.pnlSummary.ResumeLayout(false);
            this.tlpSummaryCards.ResumeLayout(false);
            this.pnlSummaryTasks.ResumeLayout(false);
            this.pnlSummaryCompleted.ResumeLayout(false);
            this.pnlSummaryUpcoming.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        /// <summary>
        /// Builds the 35 calendar cells (5 weeks × 7 days) of the December 2026 grid.
        /// Days 14..20 (Dec 13..19) carry an event chip; the remaining cells contain only a day label.
        /// All text is assigned here, inside InitializeComponent.
        /// </summary>
        private void BuildCalendarCells()
        {
            // Per-cell definitions: day number, text colour, back colour, optional event.
            int[] dayNumbers = new int[] {
                29, 30, 1, 2, 3, 4, 5,
                6, 7, 8, 9, 10, 11, 12,
                13, 14, 15, 16, 17, 18, 19,
                20, 21, 22, 23, 24, 25, 26,
                27, 28, 29, 30, 31, 1, 2
            };
            bool[] isCurrentMonth = new bool[] {
                false, false, true, true, true, true, true,
                true, true, true, true, true, true, true,
                true, true, true, true, true, true, true,
                true, true, true, true, true, true, true,
                true, true, true, true, true, false, false
            };
            string[] events = new string[35];
            events[14] = "Complete Programming Exercises";
            events[15] = "Review Database Assignment";
            events[16] = "Complete Database Assignment";
            events[17] = "Prepare Network Presentation";
            events[18] = "Organise Group Meeting";
            events[19] = "Finish Project Documentation";
            events[20] = "Submit Work Report";
            Color[] eventColors = new Color[35];
            eventColors[14] = Color.FromArgb(37, 99, 235);   // Academic - blue
            eventColors[15] = Color.FromArgb(37, 99, 235);   // Academic - blue
            eventColors[16] = Color.FromArgb(37, 99, 235);   // Academic - blue
            eventColors[17] = Color.FromArgb(37, 99, 235);   // Academic - blue
            eventColors[18] = Color.FromArgb(251, 191, 36);  // Organisational - yellow
            eventColors[19] = Color.FromArgb(34, 197, 94);   // Personal - green
            eventColors[20] = Color.FromArgb(168, 85, 247);  // Work - purple

            Panel[] cells = new Panel[] {
                pnlCell0, pnlCell1, pnlCell2, pnlCell3, pnlCell4, pnlCell5, pnlCell6,
                pnlCell7, pnlCell8, pnlCell9, pnlCell10, pnlCell11, pnlCell12, pnlCell13,
                pnlCell14, pnlCell15, pnlCell16, pnlCell17, pnlCell18, pnlCell19, pnlCell20,
                pnlCell21, pnlCell22, pnlCell23, pnlCell24, pnlCell25, pnlCell26, pnlCell27,
                pnlCell28, pnlCell29, pnlCell30, pnlCell31, pnlCell32, pnlCell33, pnlCell34
            };
            Label[] dayLabels = new Label[] {
                lblDay0, lblDay1, lblDay2, lblDay3, lblDay4, lblDay5, lblDay6,
                lblDay7, lblDay8, lblDay9, lblDay10, lblDay11, lblDay12, lblDay13,
                lblDay14, lblDay15, lblDay16, lblDay17, lblDay18, lblDay19, lblDay20,
                lblDay21, lblDay22, lblDay23, lblDay24, lblDay25, lblDay26, lblDay27,
                lblDay28, lblDay29, lblDay30, lblDay31, lblDay32, lblDay33, lblDay34
            };
            Label[] eventLabels = new Label[35];
            eventLabels[14] = lblEvent14;
            eventLabels[15] = lblEvent15;
            eventLabels[16] = lblEvent16;
            eventLabels[17] = lblEvent17;
            eventLabels[18] = lblEvent18;
            eventLabels[19] = lblEvent19;
            eventLabels[20] = lblEvent20;

            Color cellBack = Color.FromArgb(17, 24, 39);
            Color cellBackSelected = Color.FromArgb(30, 58, 138);
            Color dayCurrent = Color.FromArgb(249, 250, 251);
            Color dayOther = Color.FromArgb(156, 163, 175);

            for (int i = 0; i < cells.Length; i++)
            {
                Panel cell = cells[i];
                Label day = dayLabels[i];
                Label ev = eventLabels[i];
                bool selected = (i == 15);
                bool hasEvent = !string.IsNullOrEmpty(events[i]);

                cell.BackColor = selected ? cellBackSelected : cellBack;
                cell.Dock = System.Windows.Forms.DockStyle.Fill;
                cell.Name = "pnlCell" + i;
                cell.Paint += new System.Windows.Forms.PaintEventHandler(this.CellPanel_Paint);
                cell.TabIndex = i;

                if (hasEvent)
                {
                    cell.Controls.Add(ev);
                }
                cell.Controls.Add(day);

                // Day number label
                day.AutoSize = false;
                day.BackColor = selected ? cellBackSelected : cellBack;
                day.Font = selected
                    ? new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
                    : new System.Drawing.Font("Segoe UI", 9F);
                day.ForeColor = isCurrentMonth[i] ? dayCurrent : dayOther;
                day.Location = new System.Drawing.Point(6, 4);
                day.Name = "lblDay" + i;
                day.Size = new System.Drawing.Size(26, 18);
                day.TabIndex = 0;
                day.Text = dayNumbers[i].ToString();

                // Event chip (only for cells with events)
                if (hasEvent)
                {
                    ev.Anchor = System.Windows.Forms.AnchorStyles.Top
                        | System.Windows.Forms.AnchorStyles.Left
                        | System.Windows.Forms.AnchorStyles.Right;
                    ev.AutoEllipsis = true;
                    ev.AutoSize = false;
                    ev.BackColor = eventColors[i];
                    ev.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                    ev.ForeColor = Color.FromArgb(249, 250, 251);
                    ev.Location = new System.Drawing.Point(6, 24);
                    ev.Name = "lblEvent" + i;
                    ev.Size = new System.Drawing.Size(100, 14);
                    ev.TabIndex = 1;
                    ev.Text = events[i];
                    ev.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                }
            }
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
        private StudentTimeManagement.Forms.UI.RoundedButton btnToday;

        private System.Windows.Forms.TableLayoutPanel tlpContent;
        private System.Windows.Forms.TableLayoutPanel tlpCalendarArea;

        private System.Windows.Forms.Panel pnlCalendar;
        private System.Windows.Forms.TableLayoutPanel tlpCalendarWrapper;
        private System.Windows.Forms.TableLayoutPanel tlpCalendarHeader;
        private System.Windows.Forms.Label lblMonthYear;
        private StudentTimeManagement.Forms.UI.RoundedButton btnPreviousMonth;
        private StudentTimeManagement.Forms.UI.RoundedButton btnNextMonth;
        private System.Windows.Forms.ComboBox cmbCalendarView;
        private System.Windows.Forms.TableLayoutPanel tblCalendar;
        private System.Windows.Forms.FlowLayoutPanel flpCalendarLegend;

        private System.Windows.Forms.Label lblWeekday0;
        private System.Windows.Forms.Label lblWeekday1;
        private System.Windows.Forms.Label lblWeekday2;
        private System.Windows.Forms.Label lblWeekday3;
        private System.Windows.Forms.Label lblWeekday4;
        private System.Windows.Forms.Label lblWeekday5;
        private System.Windows.Forms.Label lblWeekday6;

        private System.Windows.Forms.Panel pnlCell0;
        private System.Windows.Forms.Label lblDay0;
        private System.Windows.Forms.Panel pnlCell1;
        private System.Windows.Forms.Label lblDay1;
        private System.Windows.Forms.Panel pnlCell2;
        private System.Windows.Forms.Label lblDay2;
        private System.Windows.Forms.Panel pnlCell3;
        private System.Windows.Forms.Label lblDay3;
        private System.Windows.Forms.Panel pnlCell4;
        private System.Windows.Forms.Label lblDay4;
        private System.Windows.Forms.Panel pnlCell5;
        private System.Windows.Forms.Label lblDay5;
        private System.Windows.Forms.Panel pnlCell6;
        private System.Windows.Forms.Label lblDay6;
        private System.Windows.Forms.Panel pnlCell7;
        private System.Windows.Forms.Label lblDay7;
        private System.Windows.Forms.Panel pnlCell8;
        private System.Windows.Forms.Label lblDay8;
        private System.Windows.Forms.Panel pnlCell9;
        private System.Windows.Forms.Label lblDay9;
        private System.Windows.Forms.Panel pnlCell10;
        private System.Windows.Forms.Label lblDay10;
        private System.Windows.Forms.Panel pnlCell11;
        private System.Windows.Forms.Label lblDay11;
        private System.Windows.Forms.Panel pnlCell12;
        private System.Windows.Forms.Label lblDay12;
        private System.Windows.Forms.Panel pnlCell13;
        private System.Windows.Forms.Label lblDay13;
        private System.Windows.Forms.Panel pnlCell14;
        private System.Windows.Forms.Label lblDay14;
        private System.Windows.Forms.Label lblEvent14;
        private System.Windows.Forms.Panel pnlCell15;
        private System.Windows.Forms.Label lblDay15;
        private System.Windows.Forms.Label lblEvent15;
        private System.Windows.Forms.Panel pnlCell16;
        private System.Windows.Forms.Label lblDay16;
        private System.Windows.Forms.Label lblEvent16;
        private System.Windows.Forms.Panel pnlCell17;
        private System.Windows.Forms.Label lblDay17;
        private System.Windows.Forms.Label lblEvent17;
        private System.Windows.Forms.Panel pnlCell18;
        private System.Windows.Forms.Label lblDay18;
        private System.Windows.Forms.Label lblEvent18;
        private System.Windows.Forms.Panel pnlCell19;
        private System.Windows.Forms.Label lblDay19;
        private System.Windows.Forms.Label lblEvent19;
        private System.Windows.Forms.Panel pnlCell20;
        private System.Windows.Forms.Label lblDay20;
        private System.Windows.Forms.Label lblEvent20;
        private System.Windows.Forms.Panel pnlCell21;
        private System.Windows.Forms.Label lblDay21;
        private System.Windows.Forms.Panel pnlCell22;
        private System.Windows.Forms.Label lblDay22;
        private System.Windows.Forms.Panel pnlCell23;
        private System.Windows.Forms.Label lblDay23;
        private System.Windows.Forms.Panel pnlCell24;
        private System.Windows.Forms.Label lblDay24;
        private System.Windows.Forms.Panel pnlCell25;
        private System.Windows.Forms.Label lblDay25;
        private System.Windows.Forms.Panel pnlCell26;
        private System.Windows.Forms.Label lblDay26;
        private System.Windows.Forms.Panel pnlCell27;
        private System.Windows.Forms.Label lblDay27;
        private System.Windows.Forms.Panel pnlCell28;
        private System.Windows.Forms.Label lblDay28;
        private System.Windows.Forms.Panel pnlCell29;
        private System.Windows.Forms.Label lblDay29;
        private System.Windows.Forms.Panel pnlCell30;
        private System.Windows.Forms.Label lblDay30;
        private System.Windows.Forms.Panel pnlCell31;
        private System.Windows.Forms.Label lblDay31;
        private System.Windows.Forms.Panel pnlCell32;
        private System.Windows.Forms.Label lblDay32;
        private System.Windows.Forms.Panel pnlCell33;
        private System.Windows.Forms.Label lblDay33;
        private System.Windows.Forms.Panel pnlCell34;
        private System.Windows.Forms.Label lblDay34;

        private System.Windows.Forms.Panel pnlLegendAcademic;
        private System.Windows.Forms.Label lblLegendDotAcademic;
        private System.Windows.Forms.Label lblLegendTextAcademic;
        private System.Windows.Forms.Panel pnlLegendWork;
        private System.Windows.Forms.Label lblLegendDotWork;
        private System.Windows.Forms.Label lblLegendTextWork;
        private System.Windows.Forms.Panel pnlLegendPersonal;
        private System.Windows.Forms.Label lblLegendDotPersonal;
        private System.Windows.Forms.Label lblLegendTextPersonal;
        private System.Windows.Forms.Panel pnlLegendEvent;
        private System.Windows.Forms.Label lblLegendDotEvent;
        private System.Windows.Forms.Label lblLegendTextEvent;
        private System.Windows.Forms.Panel pnlLegendOrganisational;
        private System.Windows.Forms.Label lblLegendDotOrganisational;
        private System.Windows.Forms.Label lblLegendTextOrganisational;

        private System.Windows.Forms.Panel pnlSelectedDate;
        private System.Windows.Forms.TableLayoutPanel tlpSelectedDateContent;
        private System.Windows.Forms.Label lblSelectedDate;
        private System.Windows.Forms.Label lblSelectedDateSubtitle;
        private System.Windows.Forms.FlowLayoutPanel flpSelectedDateTasks;
        private System.Windows.Forms.Panel pnlTaskItem1;
        private System.Windows.Forms.Label lblTask1Title;
        private System.Windows.Forms.Label lblTask1Meta;
        private StudentTimeManagement.Forms.UI.RoundedButton btnViewDetails1;
        private System.Windows.Forms.Panel pnlTaskItem2;
        private System.Windows.Forms.Label lblTask2Title;
        private System.Windows.Forms.Label lblTask2Meta;
        private StudentTimeManagement.Forms.UI.RoundedButton btnViewDetails2;

        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.TableLayoutPanel tlpSummaryCards;
        private System.Windows.Forms.Panel pnlSummaryTasks;
        private System.Windows.Forms.Label lblTasksThisMonthValue;
        private System.Windows.Forms.Label lblTasksThisMonth;
        private System.Windows.Forms.Panel pnlSummaryCompleted;
        private System.Windows.Forms.Label lblCompletedTasksValue;
        private System.Windows.Forms.Label lblCompletedTasks;
        private System.Windows.Forms.Panel pnlSummaryUpcoming;
        private System.Windows.Forms.Label lblUpcomingTasksValue;
        private System.Windows.Forms.Label lblUpcomingTasks;
    }
}