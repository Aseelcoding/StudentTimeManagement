using System;
using System.IO;
using System.Windows.Forms;
using StudentTimeManagement.Application.Services;
using StudentTimeManagement.Domain.Entities;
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

            string directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "StudentTimeManagement");
            Directory.CreateDirectory(directory);

            JsonUserRepository users = new JsonUserRepository(Path.Combine(directory, "users.json"));
            Pbkdf2PasswordHasher hasher = new Pbkdf2PasswordHasher();
            RegistrationManager registration = new RegistrationManager(users, hasher);
            AuthenticationManager authentication = new AuthenticationManager(users, hasher);
            StudentAccount currentStudent = null;

            FrmLogin login = new FrmLogin();
            login.LoginRequested += delegate(object sender, LoginRequestedEventArgs args)
            {
                try
                {
                    currentStudent = authentication.Authenticate(args.Username, args.Password);
                    login.CompleteLogin(currentStudent != null,
                        currentStudent == null ? "Incorrect username or password." : null);
                }
                catch (IOException)
                {
                    login.CompleteLogin(false, "Unable to access account storage.");
                }
                catch (Exception)
                {
                    login.CompleteLogin(false, "An unexpected error occurred while signing in.");
                }
            };

            login.CreateAccountRequested += delegate
            {
                FrmRegister register = new FrmRegister();
                login.Hide();
                register.RegistrationRequested += delegate(object sender, RegistrationRequestedEventArgs args)
                {
                    try
                    {
                        registration.Register(args.StudentId, args.FullName, args.Username, args.Password);
                        register.CompleteRegistration(true, "Account created successfully. You can now sign in.");
                    }
                    catch (InvalidOperationException ex) { register.CompleteRegistration(false, ex.Message); }
                    catch (ArgumentException ex) { register.CompleteRegistration(false, ex.Message); }
                    catch (IOException) { register.CompleteRegistration(false, "Unable to save the account."); }
                    catch (Exception) { register.CompleteRegistration(false, "An unexpected error occurred."); }
                };
                register.BackToLoginRequested += delegate { register.Close(); };
                register.RegistrationCompleted += delegate { register.Close(); };
                register.FormClosed += delegate { if (!login.IsDisposed) login.Show(); };
                register.Show();
            };

            login.LoginSucceeded += delegate
            {
                if (currentStudent == null) return;
                JsonTaskStorage taskStorage = new JsonTaskStorage(Path.Combine(directory, "tasks.json"));
                TaskManager taskManager = new TaskManager(taskStorage, new DeadlinePriorityCalculator());
                StudentTaskService studentTasks = new StudentTaskService(currentStudent.StudentId, taskManager);
                ReminderManager reminderManager = new ReminderManager(taskStorage);
                FrmMain main = new FrmMain(currentStudent, studentTasks, reminderManager);
                main.LogoutRequested += delegate { currentStudent = null; main.Close(); };
                main.FormClosed += delegate { if (!login.IsDisposed) login.Show(); };
                login.Hide();
                main.Show();
            };

            System.Windows.Forms.Application.Run(login);
        }
    }
}