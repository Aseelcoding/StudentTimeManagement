using StudentTimeManagement.Forms.UI;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Calendar screen of the Student Time Management System.
    /// Presentation only: renders the December 2026 mock grid and keeps the layout responsive.
    /// No business logic, no data loading, no navigation, no event wiring for buttons.
    /// </summary>
    public partial class FrmCalendar : Form
    {
        private const int CardCornerRadius = 10;
        private const int SubCardCornerRadius = 8;

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color SelectedBorderColor = Color.FromArgb(37, 99, 235);

        private bool _isLayingOut;
        private readonly StudentTaskService _service;
        private List<TaskItem> _tasks = new List<TaskItem>();
        private DateTime _month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        private DateTime _selected = DateTime.Today;
        private Panel[] _cells;
        private Label[] _days;

        public FrmCalendar() : this(null) { }
        public FrmCalendar(StudentTaskService service)
        {
            _service = service; InitializeComponent();
            _cells = new Panel[] { pnlCell0, pnlCell1, pnlCell2, pnlCell3, pnlCell4, pnlCell5, pnlCell6, pnlCell7, pnlCell8, pnlCell9, pnlCell10, pnlCell11, pnlCell12, pnlCell13, pnlCell14, pnlCell15, pnlCell16, pnlCell17, pnlCell18, pnlCell19, pnlCell20, pnlCell21, pnlCell22, pnlCell23, pnlCell24, pnlCell25, pnlCell26, pnlCell27, pnlCell28, pnlCell29, pnlCell30, pnlCell31, pnlCell32, pnlCell33, pnlCell34 };
            _days = new Label[] { lblDay0, lblDay1, lblDay2, lblDay3, lblDay4, lblDay5, lblDay6, lblDay7, lblDay8, lblDay9, lblDay10, lblDay11, lblDay12, lblDay13, lblDay14, lblDay15, lblDay16, lblDay17, lblDay18, lblDay19, lblDay20, lblDay21, lblDay22, lblDay23, lblDay24, lblDay25, lblDay26, lblDay27, lblDay28, lblDay29, lblDay30, lblDay31, lblDay32, lblDay33, lblDay34 };
            if (_service != null) _tasks = _service.GetAll().ToList();
            btnToday.Click += delegate { _month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); SelectDate(DateTime.Today); };
            btnPreviousMonth.Click += delegate { _month = _month.AddMonths(-1); RenderCalendar(); };
            btnNextMonth.Click += delegate { _month = _month.AddMonths(1); RenderCalendar(); };
            for (int i = 0; i < _cells.Length; i++) { int n = i; _cells[i].Click += delegate { DateTime d = _month.AddDays(n - (int)_month.DayOfWeek); if (d.Month == _month.Month) SelectDate(d); }; }
            RenderCalendar(); SelectDate(DateTime.Today);
        }

        private void SelectDate(DateTime date)
        {
            _selected = date.Date; lblSelectedDate.Text = date.ToString("dddd, MMMM d, yyyy");
            var matches = _tasks.Where(t => t.Deadline.HasValue && t.Deadline.Value.Date == _selected).OrderBy(t => t.Deadline.Value).ToList();
            lblSelectedDateSubtitle.Text = matches.Count == 0 ? "No tasks scheduled for this date." : matches.Count + " task(s) scheduled";
            flpSelectedDateTasks.Controls.Clear();
            foreach (TaskItem task in matches) {
                Panel card = new Panel { Width = Math.Max(200, flpSelectedDateTasks.ClientSize.Width - 25), Height = 54, BackColor = Color.FromArgb(31,41,55), Margin = new Padding(0,0,0,6) };
                Label title = new Label { Text = task.Title, ForeColor = Color.White, Location = new Point(10,6), Size = new Size(card.Width-20,20), AutoEllipsis = true };
                Label meta = new Label { Text = task.Deadline.Value.ToString("h:mm tt") + " | " + task.Category + " | " + task.Status, ForeColor = Color.Silver, Location = new Point(10,28), Size = new Size(card.Width-20,18) };
                card.Controls.Add(title); card.Controls.Add(meta); flpSelectedDateTasks.Controls.Add(card);
            } RenderCalendar();
        }

        private void RenderCalendar()
        {
            lblMonthYear.Text = _month.ToString("MMMM yyyy"); DateTime start = _month.AddDays(-(int)_month.DayOfWeek);
            for (int i = 0; i < _cells.Length; i++) {
                DateTime date = start.AddDays(i); Panel cell = _cells[i]; Label day = _days[i];
                cell.Controls.Clear(); cell.BackColor = date.Date == _selected ? Color.FromArgb(30,58,138) : Color.FromArgb(17,24,39);
                day.Text = date.Day.ToString(); day.BackColor = cell.BackColor; day.ForeColor = date.Month == _month.Month ? Color.White : Color.Gray; cell.Controls.Add(day);
                var due = _tasks.Where(t => t.Deadline.HasValue && t.Deadline.Value.Date == date.Date).ToList();
                if (due.Count > 0 && date.Month == _month.Month) {
                    Label chip = new Label { Text = due.Count == 1 ? due[0].Title : due.Count + " tasks", AutoEllipsis = true, BackColor = Color.FromArgb(37,99,235), ForeColor = Color.White, Location = new Point(5,25), Size = new Size(Math.Max(40,cell.Width-10),16), Font = new Font("Segoe UI",7F) };
                    chip.Click += delegate { SelectDate(date); }; cell.Controls.Add(chip);
                }
            }
            lblTasksThisMonthValue.Text = _tasks.Count(t => t.Deadline.HasValue && t.Deadline.Value.Year == _month.Year && t.Deadline.Value.Month == _month.Month).ToString();
            lblCompletedTasksValue.Text = _tasks.Count(t => t.Status == TaskStatus.Completed && t.Deadline.HasValue && t.Deadline.Value.Year == _month.Year && t.Deadline.Value.Month == _month.Month).ToString();
            lblUpcomingTasksValue.Text = _tasks.Count(t => t.Status != TaskStatus.Completed && t.Deadline.HasValue && t.Deadline.Value.Date >= DateTime.Today && t.Deadline.Value.Year == _month.Year && t.Deadline.Value.Month == _month.Month).ToString();
        }

        // ---------------------------------------------------------------------
        //  Lifecycle
        // ---------------------------------------------------------------------

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ApplyAllRegions();
            LayoutSelectedTasks();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (_isLayingOut)
            {
                return;
            }

            _isLayingOut = true;

            try
            {
                ApplyAllRegions();
                LayoutSelectedTasks();
            }
            finally
            {
                _isLayingOut = false;
            }
        }

        // ---------------------------------------------------------------------
        //  Rounded corners
        // ---------------------------------------------------------------------

        private void ApplyAllRegions()
        {
            ApplyRoundedRegion(pnlCalendar, CardCornerRadius);
            ApplyRoundedRegion(pnlSelectedDate, CardCornerRadius);
            ApplyRoundedRegion(pnlTaskItem1, SubCardCornerRadius);
            ApplyRoundedRegion(pnlTaskItem2, SubCardCornerRadius);
            ApplyRoundedRegion(pnlSummaryTasks, SubCardCornerRadius);
            ApplyRoundedRegion(pnlSummaryCompleted, SubCardCornerRadius);
            ApplyRoundedRegion(pnlSummaryUpcoming, SubCardCornerRadius);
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

        private void SubCardPanel_SizeChanged(object sender, EventArgs e)
        {
            ApplyRoundedRegion(sender as Control, SubCardCornerRadius);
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

        private void SubCardPanel_Paint(object sender, PaintEventArgs e)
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

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, SubCardCornerRadius - 1))
            using (Pen pen = new Pen(BorderColor))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void CellPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null)
            {
                return;
            }

            bool isSelected = (panel == pnlCell15);

            Color borderColor = isSelected ? SelectedBorderColor : BorderColor;
            int borderWidth = isSelected ? 2 : 1;

            int half = borderWidth / 2;

            using (Pen pen = new Pen(borderColor, borderWidth))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    half,
                    half,
                    panel.Width - borderWidth,
                    panel.Height - borderWidth);
            }
        }

        // ---------------------------------------------------------------------
        //  Responsive list layout
        // ---------------------------------------------------------------------

        private void SelectedTasks_Resize(object sender, EventArgs e)
        {
            if (_isLayingOut)
            {
                return;
            }

            _isLayingOut = true;

            try
            {
                LayoutSelectedTasks();
            }
            finally
            {
                _isLayingOut = false;
            }
        }

        private void LayoutSelectedTasks()
        {
            if (flpSelectedDateTasks == null || flpSelectedDateTasks.IsDisposed)
            {
                return;
            }

            int available = flpSelectedDateTasks.ClientSize.Width - flpSelectedDateTasks.Padding.Horizontal;

            int contentHeight = flpSelectedDateTasks.Padding.Vertical;

            for (int i = 0; i < flpSelectedDateTasks.Controls.Count; i++)
            {
                Control child = flpSelectedDateTasks.Controls[i];
                contentHeight += child.Height + child.Margin.Vertical;
            }

            if (contentHeight > flpSelectedDateTasks.ClientSize.Height)
            {
                available -= SystemInformation.VerticalScrollBarWidth;
            }

            available -= 1;

            if (available < 180)
            {
                available = 180;
            }

            for (int i = 0; i < flpSelectedDateTasks.Controls.Count; i++)
            {
                Control child = flpSelectedDateTasks.Controls[i];

                if (child.Width != available)
                {
                    child.Width = available;
                }
            }
        }
    }
}