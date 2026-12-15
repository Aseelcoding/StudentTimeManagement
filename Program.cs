using System;
using System.IO;
using System.Windows.Forms;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Forms;
using StudentTimeManagement.Infrastructure.Persistence.Json;
using StudentTimeManagement.Infrastructure.Storage;

namespace StudentTimeManagement
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            string dataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "StudentTimeManagement");
            string usersFile = Path.Combine(dataDirectory, "users.json");

            RegistrationManager registrationManager = new RegistrationManager(
                new JsonUserRepository(usersFile),
                new Pbkdf2PasswordHasher());

            FrmLogin login = new FrmLogin();

            login.CreateAccountRequested += delegate
            {
                FrmRegister register = new FrmRegister();
                login.Hide();

                register.RegistrationRequested += delegate(object sender, RegistrationRequestedEventArgs args)
                {
                    try
                    {
                        registrationManager.Register(
                            args.StudentId, args.FullName, args.Username, args.Password);
                        register.CompleteRegistration(true, "Account created successfully.");
                    }
                    catch (InvalidOperationException ex)
                    {
                        register.CompleteRegistration(false, ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        register.CompleteRegistration(false, ex.Message);
                    }
                    catch (IOException)
                    {
                        register.CompleteRegistration(false,
                            "Your account could not be saved. Please check storage access and try again.");
                    }
                    catch (Exception)
                    {
                        register.CompleteRegistration(false,
                            "An unexpected error occurred while creating your account.");
                    }
                };

                register.BackToLoginRequested += delegate
                {
                    register.Close();
                };

                register.RegistrationCompleted += delegate
                {
                    register.Close();
                };

                register.FormClosed += delegate
                {
                    if (!login.IsDisposed) login.Show();
                };

                register.Show();
            };

            login.LoginSucceeded += delegate
            {
                FrmMain main = new FrmMain();
                main.LogoutRequested += delegate { main.Close(); };
                main.FormClosed += delegate
                {
                    if (!login.IsDisposed) login.Show();
                };
                login.Hide();
                main.Show();
            };

            System.Windows.Forms.Application.Run(login);
        }
    }
}