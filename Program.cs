using System;
using System.Windows.Forms;
using ArendaApp.Forms;
using ArendaApp.Models;
using ArendaApp.Services;

namespace ArendaApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Строку подключения можно переопределить здесь:
            // DatabaseService.ConnectionString =
            //     "Host=localhost;Port=5432;Database=rental_management;Username=postgres;Password=ВАШ_ПАРОЛЬ";

            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                    return;

                User? user = loginForm.AuthenticatedUser;
                if (user == null) return;

                Application.Run(new MainForm(user));
            }
        }
    }
}
