using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using StudentTimeManagement.Forms.UI;

namespace StudentTimeManagement.Forms
{
    partial class FrmMain
    {
        private IContainer components = null;
        private TableLayoutPanel rootLayout;
        private Panel pnlSidebar;
        private TableLayoutPanel sidebarLayout;
        private Panel pnlBrand;
        private Label lblBrandTitle;
        private Label lblBrandSubtitle;
        private FlowLayoutPanel flpNavigation;
        private RoundedButton btnDashboard;
        private RoundedButton btnTasks;
        private RoundedButton btnCalendar;
        private RoundedButton btnReminders;
        private RoundedButton btnProfile;
        private RoundedButton btnLogout;
        private Panel pnlWorkspace;
        private Panel pnlTopBar;
        private TableLayoutPanel topBarLayout;
        private Panel pnlUserInfo;
        private Label lblUserName;
        private Label lblDate;
        private RoundedButton btnSettings;
        private Panel pnlContent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new Container();
            this.rootLayout = new TableLayoutPanel();
            this.pnlSidebar = new Panel();
            this.sidebarLayout = new TableLayoutPanel();
            this.pnlBrand = new Panel();
            this.lblBrandTitle = new Label();
            this.lblBrandSubtitle = new Label();
            this.flpNavigation = new FlowLayoutPanel();
            this.btnDashboard = new RoundedButton();
            this.btnTasks = new RoundedButton();
            this.btnCalendar = new RoundedButton();
            this.btnReminders = new RoundedButton();
            this.btnProfile = new RoundedButton();
            this.btnLogout = new RoundedButton();
            this.pnlWorkspace = new Panel();
            this.pnlTopBar = new Panel();
            this.topBarLayout = new TableLayoutPanel();
            this.pnlUserInfo = new Panel();
            this.lblUserName = new Label();
            this.lblDate = new Label();
            this.btnSettings = new RoundedButton();
            this.pnlContent = new Panel();
            this.rootLayout.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.sidebarLayout.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.flpNavigation.SuspendLayout();
            this.pnlWorkspace.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.topBarLayout.SuspendLayout();
            this.pnlUserInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.ColumnCount = 2;
            this.rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            this.rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.pnlSidebar, 0, 0);
            this.rootLayout.Controls.Add(this.pnlWorkspace, 1, 0);
            this.rootLayout.Dock = DockStyle.Fill;
            this.rootLayout.Margin = Padding.Empty;
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 1;
            this.rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = Color.FromArgb(31, 41, 55);
            this.pnlSidebar.Controls.Add(this.sidebarLayout);
            this.pnlSidebar.Dock = DockStyle.Fill;
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new Padding(12, 16, 12, 14);
            // 
            // sidebarLayout
            // 
            this.sidebarLayout.ColumnCount = 1;
            this.sidebarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.sidebarLayout.Controls.Add(this.pnlBrand, 0, 0);
            this.sidebarLayout.Controls.Add(this.flpNavigation, 0, 1);
            this.sidebarLayout.Controls.Add(this.btnLogout, 0, 2);
            this.sidebarLayout.Dock = DockStyle.Fill;
            this.sidebarLayout.Name = "sidebarLayout";
            this.sidebarLayout.RowCount = 3;
            this.sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            this.sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            // 
            // pnlBrand
            // 
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Controls.Add(this.lblBrandSubtitle);
            this.pnlBrand.Dock = DockStyle.Fill;
            this.pnlBrand.Name = "pnlBrand";
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.Dock = DockStyle.Top;
            this.lblBrandTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblBrandTitle.ForeColor = Color.FromArgb(249, 250, 251);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Text = "Student Time";
            this.lblBrandTitle.Height = 30;
            // 
            // lblBrandSubtitle
            // 
            this.lblBrandSubtitle.Dock = DockStyle.Bottom;
            this.lblBrandSubtitle.Font = new Font("Segoe UI", 8F);
            this.lblBrandSubtitle.ForeColor = Color.FromArgb(156, 163, 175);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Text = "TASK & PRIORITY MANAGEMENT";
            this.lblBrandSubtitle.Height = 24;
            // 
            // flpNavigation
            // 
            this.flpNavigation.AutoScroll = true;
            this.flpNavigation.BackColor = Color.FromArgb(31, 41, 55);
            this.flpNavigation.Dock = DockStyle.Fill;
            this.flpNavigation.FlowDirection = FlowDirection.TopDown;
            this.flpNavigation.Name = "flpNavigation";
            this.flpNavigation.Padding = new Padding(0, 12, 0, 0);
            this.flpNavigation.WrapContents = false;
            this.flpNavigation.Controls.Add(this.btnDashboard);
            this.flpNavigation.Controls.Add(this.btnTasks);
            this.flpNavigation.Controls.Add(this.btnCalendar);
            this.flpNavigation.Controls.Add(this.btnReminders);
            this.flpNavigation.Controls.Add(this.btnProfile);
            // 
            // Navigation buttons
            // 
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Text = "Dashboard";
            this.btnTasks.Name = "btnTasks";
            this.btnTasks.Text = "My Tasks";
            this.btnCalendar.Name = "btnCalendar";
            this.btnCalendar.Text = "Calendar";
            this.btnReminders.Name = "btnReminders";
            this.btnReminders.Text = "Reminders";
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Text = "My Profile";
            ConfigureNavigationButton(this.btnDashboard);
            ConfigureNavigationButton(this.btnTasks);
            ConfigureNavigationButton(this.btnCalendar);
            ConfigureNavigationButton(this.btnReminders);
            ConfigureNavigationButton(this.btnProfile);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = Color.FromArgb(31, 41, 55);
            this.btnLogout.CornerRadius = 8;
            this.btnLogout.Dock = DockStyle.Fill;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new Font("Segoe UI", 10F);
            this.btnLogout.ForeColor = Color.FromArgb(248, 113, 113);
            this.btnLogout.HoverBackColor = Color.FromArgb(55, 41, 55);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.PressedBackColor = Color.FromArgb(29, 78, 216);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // pnlWorkspace
            // 
            this.pnlWorkspace.BackColor = Color.FromArgb(17, 24, 39);
            this.pnlWorkspace.Controls.Add(this.pnlContent);
            this.pnlWorkspace.Controls.Add(this.pnlTopBar);
            this.pnlWorkspace.Dock = DockStyle.Fill;
            this.pnlWorkspace.Name = "pnlWorkspace";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = Color.FromArgb(17, 24, 39);
            this.pnlTopBar.Controls.Add(this.topBarLayout);
            this.pnlTopBar.Dock = DockStyle.Top;
            this.pnlTopBar.Height = 70;
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Padding = new Padding(24, 8, 24, 8);
            // 
            // topBarLayout
            // 
            this.topBarLayout.ColumnCount = 2;
            this.topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            this.topBarLayout.Controls.Add(this.pnlUserInfo, 0, 0);
            this.topBarLayout.Controls.Add(this.btnSettings, 1, 0);
            this.topBarLayout.Dock = DockStyle.Fill;
            this.topBarLayout.Name = "topBarLayout";
            this.topBarLayout.RowCount = 1;
            this.topBarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // 
            // pnlUserInfo
            // 
            this.pnlUserInfo.Controls.Add(this.lblUserName);
            this.pnlUserInfo.Controls.Add(this.lblDate);
            this.pnlUserInfo.Dock = DockStyle.Fill;
            this.pnlUserInfo.Name = "pnlUserInfo";
            // 
            // lblUserName
            // 
            this.lblUserName.Dock = DockStyle.Top;
            this.lblUserName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblUserName.ForeColor = Color.FromArgb(249, 250, 251);
            this.lblUserName.Height = 26;
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Text = "Welcome back, Student";
            // 
            // lblDate
            // 
            this.lblDate.Dock = DockStyle.Bottom;
            this.lblDate.Font = new Font("Segoe UI", 8.5F);
            this.lblDate.ForeColor = Color.FromArgb(156, 163, 175);
            this.lblDate.Height = 22;
            this.lblDate.Name = "lblDate";
            this.lblDate.Text = "Date";
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = Color.FromArgb(31, 41, 55);
            this.btnSettings.CornerRadius = 8;
            this.btnSettings.Dock = DockStyle.Fill;
            this.btnSettings.FlatStyle = FlatStyle.Flat;
            this.btnSettings.Font = new Font("Segoe UI", 10F);
            this.btnSettings.ForeColor = Color.FromArgb(249, 250, 251);
            this.btnSettings.HoverBackColor = Color.FromArgb(55, 65, 81);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.PressedBackColor = Color.FromArgb(29, 78, 216);
            this.btnSettings.Text = "Settings";
            this.btnSettings.UseVisualStyleBackColor = false;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = Color.FromArgb(17, 24, 39);
            this.pnlContent.Dock = DockStyle.Fill;
            this.pnlContent.Name = "pnlContent";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(17, 24, 39);
            this.ClientSize = new Size(1366, 850);
            this.Controls.Add(this.rootLayout);
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(1100, 700);
            this.Name = "FrmMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Student Time and Priority Management System";
            this.rootLayout.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.sidebarLayout.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.flpNavigation.ResumeLayout(false);
            this.pnlWorkspace.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.topBarLayout.ResumeLayout(false);
            this.pnlUserInfo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private static void ConfigureNavigationButton(RoundedButton button)
        {
            button.BackColor = Color.FromArgb(31, 41, 55);
            button.CornerRadius = 8;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 10F);
            button.ForeColor = Color.FromArgb(249, 250, 251);
            button.Height = 42;
            button.HoverBackColor = Color.FromArgb(55, 65, 81);
            button.Margin = new Padding(0, 0, 0, 8);
            button.PressedBackColor = Color.FromArgb(29, 78, 216);
            button.UseVisualStyleBackColor = false;
            button.Width = 202;
        }
    }
}
