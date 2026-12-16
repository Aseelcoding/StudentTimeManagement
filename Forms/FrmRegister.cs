using StudentTimeManagement.Forms.UI;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Registration screen. Account creation is delegated to the application layer.
    /// </summary>
    public partial class FrmRegister : Form
    {
        private const int CardCornerRadius = 14;
        private static readonly Color CardBorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color InputBorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color FocusBorderColor = Color.FromArgb(37, 99, 235);
        private bool _isBusy;

        public event EventHandler<RegistrationRequestedEventArgs> RegistrationRequested;
        public event EventHandler BackToLoginRequested;
        public event EventHandler RegistrationCompleted;

        public FrmRegister()
        {
            InitializeComponent();
            InitializeUi();
        }

        public void SetBusy(bool isBusy)
        {
            _isBusy = isBusy;
            btnRegister.Enabled = !isBusy;
            txtStudentId.Enabled = !isBusy;
            txtFullName.Enabled = !isBusy;
            txtUsername.Enabled = !isBusy;
            txtPassword.Enabled = !isBusy;
            txtConfirmPassword.Enabled = !isBusy;
            chkShowPassword.Enabled = !isBusy;
            lnkBackToLogin.Enabled = !isBusy;
            UseWaitCursor = isBusy;
        }

        public void CompleteRegistration(bool success, string message)
        {
            SetBusy(false);

            if (!success)
            {
                ClearSuccess();
                ShowError(string.IsNullOrWhiteSpace(message)
                    ? "Registration failed. Please try again."
                    : message);
                return;
            }

            ClearError();
            ShowSuccess(string.IsNullOrWhiteSpace(message)
                ? "Registration completed. Returning to login..."
                : message);

            EventHandler handler = RegistrationCompleted;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        public void ShowError(string message)
        {
            lblSuccess.Visible = false;
            lblError.Text = message ?? string.Empty;
            lblError.Visible = lblError.Text.Length > 0;
        }

        public void ClearError()
        {
            lblError.Text = string.Empty;
            lblError.Visible = false;
        }

        public void ShowSuccess(string message)
        {
            lblError.Visible = false;
            lblSuccess.Text = message ?? string.Empty;
            lblSuccess.Visible = lblSuccess.Text.Length > 0;
        }

        public void ClearSuccess()
        {
            lblSuccess.Text = string.Empty;
            lblSuccess.Visible = false;
        }

        private void InitializeUi()
        {
            ApplyCardShape();
            CenterCard();
            CenterInputText(txtStudentId);
            CenterInputText(txtUsername);
            CenterInputText(txtFullName);
            CenterInputText(txtPassword);
            CenterInputText(txtConfirmPassword);
            ClearError();
            ClearSuccess();
        }

        private void ApplyCardShape()
        {
            if (pnlCard.Width <= 0 || pnlCard.Height <= 0) return;
            Rectangle bounds = new Rectangle(0, 0, pnlCard.Width, pnlCard.Height);
            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, CardCornerRadius))
            {
                Region previous = pnlCard.Region;
                pnlCard.Region = new Region(path);
                if (previous != null) previous.Dispose();
            }
        }

        private void CenterCard()
        {
            if (pnlCard == null) return;
            int x = Math.Max(0, (ClientSize.Width - pnlCard.Width) / 2);
            int y = Math.Max(0, (ClientSize.Height - pnlCard.Height) / 2);
            pnlCard.Location = new Point(x, y);
        }

        private static void CenterInputText(TextBox textBox)
        {
            if (textBox == null || textBox.Parent == null) return;
            int y = Math.Max(0, (textBox.Parent.ClientSize.Height - textBox.PreferredHeight) / 2);
            textBox.Location = new Point(textBox.Left, y);
        }

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(1, 1, pnlCard.Width - 3, pnlCard.Height - 3);
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, CardCornerRadius - 1))
            using (Pen pen = new Pen(CardBorderColor))
                e.Graphics.DrawPath(pen, path);
        }

        private void InputContainer_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            using (Pen pen = new Pen(panel.ContainsFocus ? FocusBorderColor : InputBorderColor))
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
        }

        private void FrmRegister_Resize(object sender, EventArgs e) { CenterCard(); }

        private void FrmRegister_Shown(object sender, EventArgs e)
        {
            CenterCard();
            CenterInputText(txtStudentId);
            CenterInputText(txtUsername);
            CenterInputText(txtFullName);
            CenterInputText(txtPassword);
            CenterInputText(txtConfirmPassword);
            txtStudentId.Focus();
        }

        private void pnlCard_SizeChanged(object sender, EventArgs e) { ApplyCardShape(); }

        private void InputTextBox_EnterLeave(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control != null && control.Parent != null) control.Parent.Invalidate();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            SetPasswordVisibility(txtPassword, chkShowPassword.Checked);
            SetPasswordVisibility(txtConfirmPassword, chkShowPassword.Checked);
        }

        private static void SetPasswordVisibility(TextBox textBox, bool showPassword)
        {
            if (textBox == null) return;
            int selectionStart = textBox.SelectionStart;
            int selectionLength = textBox.SelectionLength;
            textBox.UseSystemPasswordChar = !showPassword;
            textBox.SelectionStart = selectionStart;
            textBox.SelectionLength = selectionLength;
        }

        private void btnRegister_Click(object sender, EventArgs e) { AttemptRegistration(); }

        private void lnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            EventHandler handler = BackToLoginRequested;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void AttemptRegistration()
        {
            if (_isBusy) return;

            string studentId = txtStudentId.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            ClearError();
            ClearSuccess();

            if (studentId.Length == 0)
            {
                ShowError("Please enter the student ID.");
                txtStudentId.Focus();
                return;
            }
            if (fullName.Length == 0)
            {
                ShowError("Please enter the full name.");
                txtFullName.Focus();
                return;
            }
            if (username.Length == 0)
            {
                ShowError("Please enter the username.");
                txtUsername.Focus();
                return;
            }
            if (password.Length < 8)
            {
                ShowError("Password must contain at least 8 characters.");
                txtPassword.Focus();
                return;
            }
            if (confirmPassword.Length == 0)
            {
                ShowError("Please confirm the password.");
                txtConfirmPassword.Focus();
                return;
            }
            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                ShowError("The passwords do not match.");
                txtConfirmPassword.Focus();
                txtConfirmPassword.SelectAll();
                return;
            }

            EventHandler<RegistrationRequestedEventArgs> handler = RegistrationRequested;
            if (handler == null)
            {
                ShowError("Registration is currently unavailable.");
                return;
            }

            SetBusy(true);
            handler(this, new RegistrationRequestedEventArgs(studentId, fullName, username, password));
        }
    }

    public sealed class RegistrationRequestedEventArgs : EventArgs
    {
        public RegistrationRequestedEventArgs(string studentId, string fullName, string username, string password)
        {
            StudentId = studentId;
            FullName = fullName;
            Username = username;
            Password = password;
        }

        public string StudentId { get; private set; }
        public string FullName { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }
    }
}