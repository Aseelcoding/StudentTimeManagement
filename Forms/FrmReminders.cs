using StudentTimeManagement.Forms.UI;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using System.Collections.Generic;
using System.Linq;

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Reminders screen of the Student Time Management System.
    /// Presentation only: renders the mock reminder table and keeps the layout responsive.
    /// No scheduling logic, no notifications, no navigation, no event wiring for buttons.
    /// Reminder status is kept separate from task status; task priority is never shown here.
    /// </summary>
    public partial class FrmReminders : Form
    {
        private const int CardCornerRadius = 10;

        private const int EmSetCueBanner = 0x1501;
        private const string SearchPlaceholder = "Search reminders...";

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color FocusBorderColor = Color.FromArgb(37, 99, 235);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly StudentTaskService _service;
        private readonly ReminderManager _manager;
        private List<TaskItem> _tasks = new List<TaskItem>();
        private sealed class ReminderEntry { public TaskItem Task; public Reminder Reminder; }
        public FrmReminders() : this(null, null) { }
        public FrmReminders(StudentTaskService service, ReminderManager manager)
        {
            _service = service; _manager = manager; InitializeComponent();
            cmbStatusFilter.SelectedIndex = 0; cmbTypeFilter.SelectedIndex = 0;
            txtSearch.TextChanged += delegate { ApplyFilters(); };
            cmbStatusFilter.SelectedIndexChanged += delegate { ApplyFilters(); };
            cmbTypeFilter.SelectedIndexChanged += delegate { ApplyFilters(); };
            btnClearFilters.Click += delegate { ClearFilters(); };
            btnAddReminder.Click += delegate { AddReminder(); };
            LoadStudentReminders();
        }
        private List<ReminderEntry> Entries() { return _tasks.SelectMany(t => t.Reminders.Select(r => new ReminderEntry { Task=t, Reminder=r })).ToList(); }
        public void LoadStudentReminders()
        {
            if (_service == null) { _tasks = new List<TaskItem>(); ApplyFilters(); return; }
            _tasks = _service.GetAll().ToList();
            if (_manager != null && _tasks.Count > 0) _manager.ScheduleAutomaticReminders(_tasks[0].OwnerId);
            _tasks = _service.GetAll().ToList(); ApplyFilters();
        }
        private string Status(Reminder r) { return r.IsTriggered ? "Triggered" : (r.ReminderTime <= DateTime.Now ? "Due" : "Upcoming"); }
        private void ApplyFilters()
        {
            List<ReminderEntry> all = Entries(); var rows = all.ToList();
            string q = (txtSearch.Text ?? "").Trim(); string s = Convert.ToString(cmbStatusFilter.SelectedItem); string type = Convert.ToString(cmbTypeFilter.SelectedItem);
            if (q.Length > 0) rows = rows.Where(x => x.Task.Title.IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0 || x.Reminder.Note.IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0).ToList();
            if (s == "Active") rows = rows.Where(x => !x.Reminder.IsTriggered).ToList();
            else if (s == "Inactive") rows = rows.Where(x => x.Reminder.IsTriggered).ToList();
            if (!string.IsNullOrEmpty(type) && type != "All Types") rows = rows.Where(x => x.Reminder.Type.ToString() == type).ToList();
            dgvReminders.Rows.Clear();
            foreach (var x in rows.OrderBy(x => x.Reminder.ReminderTime)) dgvReminders.Rows.Add(
                string.IsNullOrWhiteSpace(x.Reminder.Note) ? x.Reminder.GetMessage(x.Task.Title) : x.Reminder.Note,
                x.Task.Title, x.Reminder.ReminderTime.ToString("MMM d, yyyy h:mm tt"), x.Reminder.Type.ToString(), Status(x.Reminder), x.Reminder.IsTriggered ? "Done" : "Pending");
            lblTotalReminders.Text = all.Count.ToString();
            lblActiveReminders.Text = all.Count(x => !x.Reminder.IsTriggered).ToString();
            lblUpcomingReminders.Text = all.Count(x => !x.Reminder.IsTriggered && x.Reminder.ReminderTime > DateTime.Now).ToString();
            lblInactiveReminders.Text = all.Count(x => x.Reminder.IsTriggered).ToString();
            pnlEmptyState.Visible = rows.Count == 0; dgvReminders.Visible = rows.Count > 0;
        }
        private void ClearFilters() { txtSearch.Clear(); cmbStatusFilter.SelectedIndex=0; cmbTypeFilter.SelectedIndex=0; ApplyFilters(); }
        private void AddReminder()
        {
            if (_tasks.Count == 0 || _manager == null) { MessageBox.Show("Create a task before adding a reminder."); return; }
            using (Form dlg = new Form()) {
                dlg.Text="Add Reminder"; dlg.FormBorderStyle=FormBorderStyle.FixedDialog; dlg.StartPosition=FormStartPosition.CenterParent; dlg.ClientSize=new Size(420,180);
                ComboBox tasks = new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList, Location=new Point(16,20), Width=385 };
                foreach (TaskItem t in _tasks) tasks.Items.Add(t.Title); tasks.SelectedIndex=0;
                DateTimePicker when = new DateTimePicker { Location=new Point(16,65), Width=385, Format=DateTimePickerFormat.Custom, CustomFormat="dd MMM yyyy HH:mm", Value=DateTime.Now.AddHours(1) };
                Button ok = new Button { Text="Save", Location=new Point(310,120), DialogResult=DialogResult.OK };
                Button cancel = new Button { Text="Cancel", Location=new Point(220,120), DialogResult=DialogResult.Cancel };
                dlg.Controls.AddRange(new Control[] { tasks, when, ok, cancel }); dlg.AcceptButton=ok; dlg.CancelButton=cancel;
                if (dlg.ShowDialog(this) == DialogResult.OK) { try { TaskItem t=_tasks[tasks.SelectedIndex]; _manager.AddCustomReminder(t.OwnerId,t.TaskId,when.Value,string.Empty); LoadStudentReminders(); } catch(Exception ex) { MessageBox.Show(ex.Message,"Reminder Error",MessageBoxButtons.OK,MessageBoxIcon.Error); } }
            }
        }

        // ---------------------------------------------------------------------
        //  Lifecycle
        // ---------------------------------------------------------------------

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ApplyAllRegions();
            ApplySearchPlaceholder();
            CenterSearchText();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // The layout is fully docked / percent-based; nothing to re-layout here.
        }

        // ---------------------------------------------------------------------
        //  Search placeholder (Win32 cue banner - TextBox.PlaceholderText is .NET 6+)
        // ---------------------------------------------------------------------

        private void ApplySearchPlaceholder()
        {
            if (txtSearch.IsHandleCreated)
            {
                SendMessage(txtSearch.Handle, EmSetCueBanner, new IntPtr(1), SearchPlaceholder);
            }
        }

        private void CenterSearchText()
        {
            if (txtSearch.Parent == null)
            {
                return;
            }

            int y = (txtSearch.Parent.ClientSize.Height - txtSearch.PreferredHeight) / 2;

            if (y < 0)
            {
                y = 0;
            }

            txtSearch.Location = new Point(txtSearch.Left, y);
        }

        // ---------------------------------------------------------------------
        //  Rounded corners
        // ---------------------------------------------------------------------

        private void ApplyAllRegions()
        {
            ApplyRoundedRegion(pnlTotalRemindersCard, CardCornerRadius);
            ApplyRoundedRegion(pnlActiveRemindersCard, CardCornerRadius);
            ApplyRoundedRegion(pnlUpcomingRemindersCard, CardCornerRadius);
            ApplyRoundedRegion(pnlInactiveRemindersCard, CardCornerRadius);
            ApplyRoundedRegion(pnlFilters, CardCornerRadius);
            ApplyRoundedRegion(pnlRemindersTable, CardCornerRadius);
            ApplyRoundedRegion(pnlReminderInformation, CardCornerRadius);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            Rectangle bounds = new Rectangle(0, 0, control.Width, control.Height);

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, radius))
            {
                Region previous = control.Region;
                control.Region = new Region(path);

                if (previous != null)
                {
                    previous.Dispose();
                }
            }
        }

        private void CardPanel_SizeChanged(object sender, EventArgs e)
        {
            ApplyRoundedRegion(sender as Control, CardCornerRadius);
        }

        // ---------------------------------------------------------------------
        //  Painting
        // ---------------------------------------------------------------------

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(1, 1, panel.Width - 3, panel.Height - 3);

            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, CardCornerRadius - 1))
            using (Pen pen = new Pen(BorderColor))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void InputPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null)
            {
                return;
            }

            Color borderColor = panel.ContainsFocus ? FocusBorderColor : BorderColor;

            using (Pen pen = new Pen(borderColor))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }
    }
}