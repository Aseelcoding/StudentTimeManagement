using StudentTimeManagement.Forms.UI;
using StudentTimeManagement.Domain.Entities;

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Profile screen of the Student Time Management System.
    /// Displays the authenticated student account while keeping the layout responsive.
    /// </summary>
    public partial class FrmProfile : Form
    {
        private const int CardCornerRadius = 10;

        private static readonly Color BorderColor = Color.FromArgb(55, 65, 81);

        public FrmProfile()
        {
            InitializeComponent();
        }

        public void LoadStudent(StudentAccount student)
        {
            if (student == null)
                throw new ArgumentNullException("student");

            lblFullName.Text = student.FullName;
            lblUsernameProfile.Text = "Username: " + student.Username;
            lblStudentId.Text = "Student ID: " + student.StudentId;
            txtFullName.Text = student.FullName;
            txtUsername.Text = student.Username;
            txtStudentId.Text = student.StudentId;

            string[] nameParts = student.FullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string initials = nameParts.Length == 0
                ? "?"
                : nameParts[0].Substring(0, 1).ToUpperInvariant();
            if (nameParts.Length > 1)
                initials += nameParts[nameParts.Length - 1].Substring(0, 1).ToUpperInvariant();
            lblAvatarInitials.Text = initials;

            lblAccountStatus.Text = "Active";
            lblAccountStatusInfo.Text = "Active";
            // StudentAccount currently does not persist a registration timestamp.
            lblAccountCreated.Text = "Not recorded";
        }

        // ---------------------------------------------------------------------
        //  Lifecycle
        // ---------------------------------------------------------------------

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ApplyAllRegions();
            ApplyAvatarRegion();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Rounded corners are re-computed when cards resize.
            ApplyAllRegions();
            ApplyAvatarRegion();
        }

        // ---------------------------------------------------------------------
        //  Rounded corners
        // ---------------------------------------------------------------------

        private void ApplyAllRegions()
        {
            ApplyRoundedRegion(pnlProfileOverview, CardCornerRadius);
            ApplyRoundedRegion(pnlPersonalInformation, CardCornerRadius);
            ApplyRoundedRegion(pnlAccountInformation, CardCornerRadius);
            ApplyRoundedRegion(pnlSecurity, CardCornerRadius);
        }

        private void ApplyAvatarRegion()
        {
            if (lblAvatarInitials == null)
            {
                return;
            }

            int size = Math.Min(lblAvatarInitials.Width, lblAvatarInitials.Height);

            if (size <= 0)
            {
                return;
            }

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, size, size);

                Region previous = lblAvatarInitials.Region;
                lblAvatarInitials.Region = new Region(path);

                if (previous != null)
                {
                    previous.Dispose();
                }
            }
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

            using (Pen pen = new Pen(BorderColor))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }
    }
}