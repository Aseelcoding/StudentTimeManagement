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

namespace StudentTimeManagement
{
    public partial class FrmLogin : Form
    {
        private const int CardCornerRadius = 14;

        private static readonly Color CardBorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color InputBorderColor = Color.FromArgb(55, 65, 81);
        private static readonly Color FocusBorderColor = Color.FromArgb(37, 99, 235);

        private bool _isBusy;

        /// <summary>
        /// Raised when the user submits credentials that passed local validation.
        /// The application layer authenticates the user and calls <see cref="CompleteLogin"/>
        /// when the operation finishes.
        /// </summary>
        public event EventHandler<LoginRequestedEventArgs> LoginRequested;

        /// <summary>
        /// Raised when the user asks to open the registration screen (FrmRegister).
        /// </summary>
        public event EventHandler CreateAccountRequested;

        /// <summary>Raised after the authentication layer reports a successful login.</summary>
        public event EventHandler LoginSucceeded;

        public FrmLogin()
        {
            InitializeComponent();
            InitializeUi();
        }

        // ---------------------------------------------------------------------
        //  Public integration surface for the application layer
        // ---------------------------------------------------------------------

        /// <summary>
        /// Puts the screen in (or out of) the "login in progress" state.
        /// While busy the Sign In button and the inputs are disabled.
        /// </summary>
        public void SetBusy(bool isBusy)
        {
            _isBusy = isBusy;

            btnLogin.Enabled = !isBusy;
            btnLogin.Text = isBusy ? "Signing In..." : "Sign In";

            txtUsername.Enabled = !isBusy;
            txtPassword.Enabled = !isBusy;
            chkShowPassword.Enabled = !isBusy;
            lnkForgotPassword.Enabled = !isBusy;
            lnkCreateAccount.Enabled = !isBusy;

            UseWaitCursor = isBusy;
        }

        /// <summary>
        /// Called by the application layer when the authentication attempt has finished.
        /// </summary>
        /// <param name="success">True when the credentials were accepted.</param>
        /// <param name="errorMessage">Message shown when <paramref name="success"/> is false.</param>
        public void CompleteLogin(bool success, string errorMessage)
        {
            SetBusy(false);

            if (success)
            {
                ClearError();
                EventHandler handler = LoginSucceeded;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
                return;
            }

            ShowError(string.IsNullOrWhiteSpace(errorMessage)
                ? "Sign in failed. Please check your details and try again."
                : errorMessage);
        }

        /// <summary>Displays a message inside the card.</summary>
        public void ShowError(string message)
        {
            lblError.Text = message ?? string.Empty;
            lblError.Visible = lblError.Text.Length > 0;
        }

        /// <summary>Hides the message area.</summary>
        public void ClearError()
        {
            lblError.Text = string.Empty;
            lblError.Visible = false;
        }

        // ---------------------------------------------------------------------
        //  Initialisation
        // ---------------------------------------------------------------------

        private void InitializeUi()
        {
            ApplyCardShape();
            CenterCard();

            CenterInputText(txtUsername);
            CenterInputText(txtPassword);

            ClearError();

            // Only the "Create Account" part of the link label is clickable.
            const string linkText = "Create Account";
            int linkStart = lnkCreateAccount.Text.IndexOf(linkText, StringComparison.Ordinal);
            if (linkStart >= 0)
            {
                lnkCreateAccount.LinkArea = new LinkArea(linkStart, linkText.Length);
            }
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

        private void FrmLogin_Resize(object sender, EventArgs e)
        {
            CenterCard();
        }

        private void FrmLogin_Shown(object sender, EventArgs e)
        {
            CenterCard();
            CenterInputText(txtUsername);
            CenterInputText(txtPassword);
            txtUsername.Focus();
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

            int selectionStart = txtPassword.SelectionStart;
            int selectionLength = txtPassword.SelectionLength;

            txtPassword.UseSystemPasswordChar = !showPassword;

            txtPassword.SelectionStart = selectionStart;
            txtPassword.SelectionLength = selectionLength;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            AttemptLogin();
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Forgot Password link clicked. This is a placeholder for the password recovery logic.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lnkCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            EventHandler handler = CreateAccountRequested;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
                return;
            }

            // -----------------------------------------------------------------
            // INTEGRATION POINT
            // The application layer has not subscribed to CreateAccountRequested yet.
            // FrmRegister is intentionally not created by this UI task.
            // -----------------------------------------------------------------
            ShowError("Registration is not available yet.");
        }

        // ---------------------------------------------------------------------
        //  Login flow
        // ---------------------------------------------------------------------

        private void AttemptLogin()
        {
            if (_isBusy)
            {
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0)
            {
                ShowError("Please enter your username address.");
                txtUsername.Focus();
                return;
            }

            if (password.Length == 0)
            {
                ShowError("Please enter your password.");
                txtPassword.Focus();
                return;
            }

            ClearError();
            SetBusy(true);

            EventHandler<LoginRequestedEventArgs> handler = LoginRequested;

            if (handler == null)
            {
                // -----------------------------------------------------------------
                // INTEGRATION POINT
                // No authentication service is connected to this screen yet.
                // Subscribe to LoginRequested from the application layer and call
                // CompleteLogin(...) when the authentication attempt finishes.
                // No login result is simulated here.
                // -----------------------------------------------------------------
                SetBusy(false);
                ShowError("Sign in is not available yet. The authentication service has not been connected.");
                return;
            }

            handler(this, new LoginRequestedEventArgs(username, password));
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Login button clicked. This is a placeholder for the login logic.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>
    /// Event data passed to the application layer when the user submits the login form.
    /// </summary>
    public class LoginRequestedEventArgs : EventArgs
    {
        public LoginRequestedEventArgs(string username, string password)
        {
            Username = username;
            Password = password;
        }

        /// <summary>Gets the trimmed username address entered by the user.</summary>
        public string Username { get; private set; }

        /// <summary>Gets the password entered by the user.</summary>
        public string Password { get; private set; }
    }
}
