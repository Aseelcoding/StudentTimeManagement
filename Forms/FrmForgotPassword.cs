using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentTimeManagement.Forms
{
    public sealed class FrmForgotPassword : Form
    {
        private readonly TextBox txtUsername;
        private readonly TextBox txtRecoveryCode;
        private readonly TextBox txtNewPassword;
        private readonly TextBox txtConfirmPassword;
        private readonly Label lblError;
        private readonly Button btnReset;
        private readonly Button btnCancel;
        private bool _isBusy;

        public event EventHandler<PasswordResetRequestedEventArgs> PasswordResetRequested;

        public FrmForgotPassword()
        {
            Text = "Reset Password";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 620);
            BackColor = Color.FromArgb(17, 24, 39);
            ForeColor = Color.FromArgb(249, 250, 251);
            Font = new Font("Segoe UI", 9F);

            Panel card = new Panel
            {
                BackColor = Color.FromArgb(31, 41, 55),
                Location = new Point(20, 20),
                Size = new Size(480, 580)
            };
            Controls.Add(card);

            card.Controls.Add(CreateLabel("Reset your password", 28, 24, 420, 38, 20F, true));
            Label subtitle = CreateLabel(
                "Enter your username and recovery code to create a new password.",
                28, 68, 420, 42, 9.5F, false);
            subtitle.ForeColor = Color.FromArgb(156, 163, 175);
            card.Controls.Add(subtitle);

            card.Controls.Add(CreateLabel("Username", 28, 126, 420, 22, 9.5F, false));
            txtUsername = CreateTextBox(28, 151, 420, false, 254);
            card.Controls.Add(txtUsername);

            card.Controls.Add(CreateLabel("Recovery Code", 28, 204, 420, 22, 9.5F, false));
            txtRecoveryCode = CreateTextBox(28, 229, 420, false, 32);
            card.Controls.Add(txtRecoveryCode);

            card.Controls.Add(CreateLabel("New Password", 28, 282, 420, 22, 9.5F, false));
            txtNewPassword = CreateTextBox(28, 307, 420, true, 128);
            card.Controls.Add(txtNewPassword);

            card.Controls.Add(CreateLabel("Confirm New Password", 28, 360, 420, 22, 9.5F, false));
            txtConfirmPassword = CreateTextBox(28, 385, 420, true, 128);
            card.Controls.Add(txtConfirmPassword);

            lblError = CreateLabel(string.Empty, 28, 438, 420, 48, 9F, false);
            lblError.ForeColor = Color.FromArgb(239, 68, 68);
            lblError.Visible = false;
            card.Controls.Add(lblError);

            btnReset = new Button
            {
                Text = "Reset Password",
                Location = new Point(28, 500),
                Size = new Size(420, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.Click += btnReset_Click;
            card.Controls.Add(btnReset);

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(28, 548),
                Size = new Size(420, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(31, 41, 55),
                ForeColor = Color.FromArgb(156, 163, 175),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += delegate { Close(); };
            card.Controls.Add(btnCancel);

            AcceptButton = btnReset;
            CancelButton = btnCancel;
        }

        public void CompleteReset(bool success, string message, string replacementRecoveryCode)
        {
            SetBusy(false);

            if (!success)
            {
                lblError.Text = message ?? "Password reset failed.";
                lblError.Visible = true;
                return;
            }

            MessageBox.Show(this,
                "Your password has been changed. Your previous recovery code has been invalidated. " +
                "Save this new recovery code securely:\r\n\r\n" + replacementRecoveryCode,
                "Password Reset Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            string username = txtUsername.Text.Trim();
            string recoveryCode = txtRecoveryCode.Text.Trim();
            string newPassword = txtNewPassword.Text;

            if (username.Length == 0 || recoveryCode.Length == 0)
            {
                ShowError("Enter your username and recovery code.");
                return;
            }
            if (newPassword.Length < 8)
            {
                ShowError("The new password must contain at least 8 characters.");
                txtNewPassword.Focus();
                return;
            }
            if (!string.Equals(newPassword, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                ShowError("The passwords do not match.");
                txtConfirmPassword.Focus();
                txtConfirmPassword.SelectAll();
                return;
            }

            EventHandler<PasswordResetRequestedEventArgs> handler = PasswordResetRequested;
            if (handler == null)
            {
                ShowError("Password recovery is not connected.");
                return;
            }

            lblError.Visible = false;
            SetBusy(true);
            handler(this, new PasswordResetRequestedEventArgs(username, recoveryCode, newPassword));
        }

        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            txtUsername.Enabled = !busy;
            txtRecoveryCode.Enabled = !busy;
            txtNewPassword.Enabled = !busy;
            txtConfirmPassword.Enabled = !busy;
            btnReset.Enabled = !busy;
            btnCancel.Enabled = !busy;
            btnReset.Text = busy ? "Resetting..." : "Reset Password";
            UseWaitCursor = busy;
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private static Label CreateLabel(string text, int x, int y, int width, int height,
            float fontSize, bool bold)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Segoe UI", fontSize, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.FromArgb(249, 250, 251),
                BackColor = Color.Transparent
            };
        }

        private static TextBox CreateTextBox(int x, int y, int width, bool password, int maxLength)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 30),
                Font = new Font("Segoe UI", 11F),
                MaxLength = maxLength,
                UseSystemPasswordChar = password
            };
        }
    }

    public sealed class PasswordResetRequestedEventArgs : EventArgs
    {
        public PasswordResetRequestedEventArgs(string username, string recoveryCode, string newPassword)
        {
            Username = username;
            RecoveryCode = recoveryCode;
            NewPassword = newPassword;
        }

        public string Username { get; private set; }
        public string RecoveryCode { get; private set; }
        public string NewPassword { get; private set; }
    }
}
