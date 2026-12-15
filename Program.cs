using System;
using System.Windows.Forms;
using StudentTimeManagement.Forms;

namespace StudentTimeManagement
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            FrmLogin login = new FrmLogin();

            // FrmMain is opened only after the authentication layer reports success.
            // This startup code does not simulate or bypass credential validation.
            login.LoginSucceeded += delegate
            {
                FrmMain main = new FrmMain();

                main.LogoutRequested += delegate
                {
                    main.Close();
                };

                main.FormClosed += delegate
                {
                    if (!login.IsDisposed)
                    {
                        login.Show();
                    }
                };

                login.Hide();
                main.Show();
            };

            System.Windows.Forms.Application.Run(login);
        }
    }
}
