using StudentTimeManagement.Forms.UI;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using TaskStatus = StudentTimeManagement.Domain.Enums.TaskStatus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Tasks screen of the Student Time Management System.
    /// Displays and filters tasks belonging to the authenticated student.
    /// </summary>
    public partial class FrmTasks : Form
    {
        private const int CardCornerRadius = 10;
        private const int SectionCornerRadius = 12;

        private const int EmSetCueBanner = 0x1501;
        private const string SearchPlaceholder = "Search by task title...";

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color FocusBorderColor = Color.FromArgb(37, 99, 235);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly StudentTaskService _taskService;
        private IList<TaskItem> _tasks = new List<TaskItem>();

        public FrmTasks() : this(null)
        {
        }

        public FrmTasks(StudentTaskService taskService)
        {
            _taskService = taskService;
            InitializeComponent();

            cmbCategoryFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;
            cmbPriorityFilter.SelectedIndex = 0;

            txtSearch.TextChanged += delegate { ApplyFilters(); };
            cmbCategoryFilter.SelectedIndexChanged += delegate { ApplyFilters(); };
            cmbStatusFilter.SelectedIndexChanged += delegate { ApplyFilters(); };
            cmbPriorityFilter.SelectedIndexChanged += delegate { ApplyFilters(); };
            btnClearFilters.Click += delegate { ClearFilters(); };
            btnDeleteTask.Click += delegate { DeleteSelectedTask(); };
            dgvTasks.SelectionChanged += delegate { UpdateActionButtons(); };

            LoadStudentTasks();
        }

        public void LoadStudentTasks()
        {
            _tasks = _taskService == null
                ? new List<TaskItem>()
                : _taskService.GetAll();

            lblAllTasksValue.Text = _tasks.Count.ToString();
            lblPendingTasksValue.Text = _tasks.Count(t => t.Status == TaskStatus.Pending).ToString();
            lblInProgressTasksValue.Text = _tasks.Count(t => t.Status == TaskStatus.InProgress).ToString();
            lblCompletedTasksValue.Text = _tasks.Count(t => t.Status == TaskStatus.Completed).ToString();

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (dgvTasks == null) return;

            string search = (txtSearch.Text ?? string.Empty).Trim();
            string category = Convert.ToString(cmbCategoryFilter.SelectedItem);
            string status = Convert.ToString(cmbStatusFilter.SelectedItem);
            string priority = Convert.ToString(cmbPriorityFilter.SelectedItem);

            IEnumerable<TaskItem> filtered = _tasks;

            if (search.Length > 0)
                filtered = filtered.Where(t => t.Title.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!string.IsNullOrEmpty(category) && category != "All Categories")
                filtered = filtered.Where(t => string.Equals(t.Category.ToString(), category, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(status) && status != "All Statuses")
                filtered = filtered.Where(t => string.Equals(t.Status.ToString(), status.Replace(" ", string.Empty), StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(priority) && priority != "All Priorities")
                filtered = filtered.Where(t => string.Equals(t.EffectivePriority.ToString(), priority, StringComparison.OrdinalIgnoreCase));

            List<TaskItem> visible = filtered
                .OrderBy(t => t.Deadline.HasValue ? t.Deadline.Value : DateTime.MaxValue)
                .ToList();

            dgvTasks.Rows.Clear();
            foreach (TaskItem task in visible)
            {
                int row = dgvTasks.Rows.Add(
                    task.Title,
                    task.Category.ToString(),
                    task.Deadline.HasValue ? task.Deadline.Value.ToString("MMM d, yyyy h:mm tt") : "No deadline",
                    task.EffectivePriority.ToString(),
                    task.Status == TaskStatus.InProgress ? "In Progress" : task.Status.ToString());
                dgvTasks.Rows[row].Tag = task.TaskId;
            }

            lblTaskCount.Text = visible.Count + (visible.Count == 1 ? " task" : " tasks");
            lblTasksListTitle.Text = search.Length == 0 &&
                (string.IsNullOrEmpty(category) || category == "All Categories") &&
                (string.IsNullOrEmpty(status) || status == "All Statuses") &&
                (string.IsNullOrEmpty(priority) || priority == "All Priorities")
                    ? "All Tasks" : "Filtered Tasks";

            UpdateActionButtons();
        }

        private string SelectedTaskId
        {
            get { return dgvTasks.CurrentRow == null ? null : dgvTasks.CurrentRow.Tag as string; }
        }

        /// <summary>Returns the currently selected task, scoped to the signed-in student.</summary>
        public TaskItem SelectedTask
        {
            get
            {
                string taskId = SelectedTaskId;
                return string.IsNullOrEmpty(taskId) || _taskService == null
                    ? null
                    : _taskService.GetById(taskId);
            }
        }

        private void UpdateActionButtons()
        {
            bool selected = SelectedTaskId != null;
            btnViewDetails.Enabled = selected;
            btnEditTask.Enabled = selected;
            btnDeleteTask.Enabled = selected;
        }

        private void ClearFilters()
        {
            txtSearch.Clear();
            cmbCategoryFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;
            cmbPriorityFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        private void DeleteSelectedTask()
        {
            string taskId = SelectedTaskId;
            if (string.IsNullOrEmpty(taskId) || _taskService == null) return;

            TaskItem selected = _taskService.GetById(taskId);
            if (selected == null) return;

            DialogResult answer = MessageBox.Show(
                "Delete \"" + selected.Title + "\"? This action cannot be undone.",
                "Delete Task", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer == DialogResult.Yes && _taskService.Delete(taskId))
                LoadStudentTasks();
        }

        // ---------------------------------------------------------------------
        //  Lifecycle
        // ---------------------------------------------------------------------

        private void FrmTasks_Load(object sender, EventArgs e)
        {
            ApplyAllRegions();
            ApplySearchPlaceholder();
            CenterSearchText();
        }

        private void FrmTasks_Resize(object sender, EventArgs e)
        {
            // Nothing to re-layout: all sections are docked/percent based.
            // Kept as a hook so the form can rebuild regions if the design changes.
        }

        /// <summary>
        /// Sets the placeholder of the search box using the Win32 cue banner,
        /// the only supported way on .NET Framework 4.8 (TextBox.PlaceholderText is .NET 6+).
        /// </summary>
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
            Panel[] cards = new Panel[]
            {
                pnlAllTasks,
                pnlPendingTasks,
                pnlInProgressTasks,
                pnlCompletedTasks
            };

            for (int i = 0; i < cards.Length; i++)
            {
                ApplyRoundedRegion(cards[i], CardCornerRadius);
            }

            ApplyRoundedRegion(pnlFilters, SectionCornerRadius);
            ApplyRoundedRegion(pnlTasksList, SectionCornerRadius);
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

        private void SectionPanel_SizeChanged(object sender, EventArgs e)
        {
            ApplyRoundedRegion(sender as Control, SectionCornerRadius);
        }

        // ---------------------------------------------------------------------
        //  Painting (subtle #374151 borders around rounded surfaces)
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

        private void SectionPanel_Paint(object sender, PaintEventArgs e)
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

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, SectionCornerRadius - 1))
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
