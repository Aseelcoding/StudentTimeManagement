using StudentTimeManagement.Forms.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    /// <summary>
    /// Registration screen of the Student Time and Priority Management System.
    /// Contains presentation logic only. The registration itself is delegated to the
    /// application layer through <see cref="RegistrationRequested"/>.
    /// </summary>
    public partial class FrmRegister : Form
    {
        private const int CardCornerRadius = 14;

        private static readonly Color CardBorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color InputBorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color FocusBorderColor = Color.FromArgb(37, 99, 235);

        private bool _isBusy;

        /// <summary>
        /// Raised when the user submitted a form that passed local UI validation.
        /// The application layer registers the student and calls <see cref="CompleteRegistration"/>.
        /// </summary>
        public event EventHandler<RegistrationRequestedEventArgs> RegistrationRequested;

        /// <summary>
        /// Raised when the user asks to return to the login screen (FrmLogin).
        /// </summary>
        public event EventHandler BackToLoginRequested;

        public FrmRegister()
        {
            InitializeComponent();
            InitializeUi();
        }

        // ---------------------------------------------------------------------
        //  Public integration surface for the application layer
        // ---------------------------------------------------------------------

        /// <summary>
        /// Puts the screen in (or out of) the "registration in progress" state.
        /// While busy the inputs and the Register button are disabled.
        /// </summary>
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

        /// <summary>
        /// Called by the application layer when the registration attempt has finished.
        /// </summary>
        /// <param name="success">True when the account was created.</param>
        /// <param name="message">Feedback shown to the user.</param>
        public void CompleteRegistration(bool success, string message)
        {
            SetBusy(false);

            if (success)
            {
                ClearError();
                ShowSuccess(string.IsNullOrWhiteSpace(message)
                    ? "Registration completed."
                    : message);
                return;
            }

            ClearSuccess();
            ShowError(string.IsNullOrWhiteSpace(message)
                ? "Registration failed. Please try again."
                : message);
        }

        /// <summary>Displays an error message inside the card.</summary>
        public void ShowError(string message)
        {
            lblSuccess.Visible = false;
            lblError.Text = message ?? string.Empty;
            lblError.Visible = lblError.Text.Length > 0;
        }

        /// <summary>Hides the error message.</summary>
        public void ClearError()
        {
            lblError.Text = string.Empty;
            lblError.Visible = false;
        }

        /// <summary>Displays a success message inside the card.</summary>
        public void ShowSuccess(string message)
        {
            lblError.Visible = false;
            lblSuccess.Text = message ?? string.Empty;
            lblSuccess.Visible = lblSuccess.Text.Length > 0;
        }

        /// <summary>Hides the success message.</summary>
        public void ClearSuccess()
        {
            lblSuccess.Text = string.Empty;
            lblSuccess.Visible = false;
        }

        // ---------------------------------------------------------------------
        //  Initialisation
        // ---------------------------------------------------------------------

        private void InitializeUi()
        {
            ApplyCardShape();
            CenterCard();

            CenterInputText(txtStudentId);
            CenterInputText(txtUsername);
            CenterInputText(txtFullName);
            CenterInputText(txtPassword);
            CenterInputText(txtConfirmPassword);

            ClearFeedback();
        }

        private void ClearFeedback()
        {
            ClearError();
            ClearSuccess();
        }

        // ---------------------------------------------------------------------
        //  Layout helpers
        // ---------------------------------------------------------------------

        private void ApplyCardShape()
        {
            if (pnlCard.Width <= 0 || pnlCard.Height <= 0)
            {
                return;
            }

            Rectangle bounds = new Rectangle(0, 0, pnlCard.Width, pnlCard.Height);

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, CardCornerRadius))
            {
                Region previous = pnlCard.Region;
                pnlCard.Region = new Region(path);

                if (previous != null)
                {
                    previous.Dispose();
                }
            }
        }

        private void CenterCard()
        {
            if (pnlCard == null)
            {
                return;
            }

            int x = (ClientSize.Width - pnlCard.Width) / 2;
            int y = (ClientSize.Height - pnlCard.Height) / 2;

            if (x < 0)
            {
                x = 0;
            }

            if (y < 0)
            {
                y = 0;
            }

            pnlCard.Location = new Point(x, y);
        }

        /// <summary>
        /// Vertically centres a single line text box inside its container panel.
        /// </summary>
        private static void CenterInputText(TextBox textBox)
        {
            if (textBox == null || textBox.Parent == null)
            {
                return;
            }

            int y = (textBox.Parent.ClientSize.Height - textBox.PreferredHeight) / 2;

            if (y < 0)
            {
                y = 0;
            }

            textBox.Location = new Point(textBox.Left, y);
        }

        // ---------------------------------------------------------------------
        //  Painting
        // ---------------------------------------------------------------------

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bounds = new Rectangle(1, 1, pnlCard.Width - 3, pnlCard.Height - 3);

            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            using (GraphicsPath path = UiDrawing.RoundedRectangle(bounds, CardCornerRadius - 1))
            using (Pen pen = new Pen(CardBorderColor))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void InputContainer_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null)
            {
                return;
            }

            Color borderColor = panel.ContainsFocus ? FocusBorderColor : InputBorderColor;

            using (Pen pen = new Pen(borderColor))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }

        // ---------------------------------------------------------------------
        //  Event handlers
        // ---------------------------------------------------------------------

        private void FrmRegister_Resize(object sender, EventArgs e)
        {
            CenterCard();
        }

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

        private void pnlCard_SizeChanged(object sender, EventArgs e)
        {
            ApplyCardShape();
        }

        private void InputTextBox_EnterLeave(object sender, EventArgs e)
        {
            Control control = sender as Control;

            if (control != null && control.Parent != null)
            {
                control.Parent.Invalidate();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool showPassword = chkShowPassword.Checked;

            SetPasswordVisibility(txtPassword, showPassword);
            SetPasswordVisibility(txtConfirmPassword, showPassword);
        }

        private static void SetPasswordVisibility(TextBox textBox, bool showPassword)
        {
            if (textBox == null)
            {
                return;
            }

            int selectionStart = textBox.SelectionStart;
            int selectionLength = textBox.SelectionLength;

            textBox.UseSystemPasswordChar = !showPassword;

            textBox.SelectionStart = selectionStart;
            textBox.SelectionLength = selectionLength;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            AttemptRegistration();
        }

        private void lnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            EventHandler handler = BackToLoginRequested;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        // ---------------------------------------------------------------------
        //  Registration flow (UI validation only)
        // ---------------------------------------------------------------------

        private void AttemptRegistration()
        {
            if (_isBusy)
            {
                return;
            }

            string studentId = txtStudentId.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            ClearFeedback();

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

            if (password.Length == 0)
            {
                ShowError("Please enter the password.");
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
                // -----------------------------------------------------------------
                // INTEGRATION POINT
                // No registration service is connected to this screen yet.
                // Subscribe to RegistrationRequested from the application layer and
                // call CompleteRegistration(...) when the attempt finishes.
                // No account is created and no success is simulated here.
                // -----------------------------------------------------------------
                ShowError("Registration is not available yet. The application service has not been connected.");
                return;
            }

            SetBusy(true);
            handler(this, new RegistrationRequestedEventArgs(studentId, fullName, username, password));
        }
    }

    /// <summary>
    /// Event data passed to the application layer when the user submits the registration form.
    /// </summary>
    public class RegistrationRequestedEventArgs : EventArgs
    {
        public RegistrationRequestedEventArgs(string studentId, string fullName, string username, string password)
        {
            StudentId = studentId;
            FullName = fullName;
            Username = username;
            Password = password;
        }

        /// <summary>Gets the trimmed student ID entered by the user.</summary>
        public string StudentId { get; private set; }

        /// <summary>Gets the trimmed full name entered by the user.</summary>
        public string FullName { get; private set; }

        /// <summary>Gets the trimmed username entered by the user.</summary>
        public string Username { get; private set; }

        /// <summary>Gets the password entered by the user.</summary>
        public string Password { get; private set; }
    }
}
