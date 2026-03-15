using System;
using System.Drawing;
using System.Windows.Forms;
using ArendaApp.Models;
using ArendaApp.Services;

namespace ArendaApp.Forms
{
    /// <summary>
    /// Форма авторизации. Логин + Пароль, оба поля обязательны.
    /// Блокировка после 3 неверных попыток и при неактивности 30 дней.
    /// </summary>
    public class LoginForm : Form
    {
        private Label   lblLogin;
        private Label   lblPassword;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button  btnLogin;

        private readonly UserService _userSvc = new UserService();
        public User? AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text            = "Управление арендой — Вход в систему";
            Size            = new Size(420, 220);
            MinimumSize     = new Size(400, 200);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterScreen;
            Font            = new Font("Segoe UI", 9.5f);

            lblLogin = new Label
            {
                Text      = "Логин:",
                Location  = new Point(30, 30),
                Size      = new Size(110, 24),
                TextAlign = ContentAlignment.MiddleLeft
            };
            txtLogin = new TextBox
            {
                Location = new Point(150, 30),
                Size     = new Size(220, 24),
                TabIndex = 0
            };

            lblPassword = new Label
            {
                Text      = "Пароль:",
                Location  = new Point(30, 68),
                Size      = new Size(110, 24),
                TextAlign = ContentAlignment.MiddleLeft
            };
            txtPassword = new TextBox
            {
                Location              = new Point(150, 68),
                Size                  = new Size(220, 24),
                UseSystemPasswordChar = true,
                TabIndex              = 1
            };

            btnLogin = new Button
            {
                Text     = "Войти",
                Location = new Point(150, 110),
                Size     = new Size(220, 36),
                TabIndex = 2
            };
            btnLogin.Click += BtnLogin_Click;

            Controls.AddRange(new Control[]
                { lblLogin, txtLogin, lblPassword, txtPassword, btnLogin });

            AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pwd   = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pwd))
            {
                MessageBox.Show("Поля «Логин» и «Пароль» обязательны для заполнения.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string err;
                var user = _userSvc.Authenticate(login, pwd, out err);

                if (user == null)
                {
                    MessageBox.Show(err, "Ошибка авторизации",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                MessageBox.Show("Вы успешно авторизовались",
                    "Добро пожаловать", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Первый вход — принудительная смена пароля
                if (user.IsFirstLogin)
                {
                    using (var chgForm = new ChangePasswordForm(user.Id, _userSvc))
                    {
                        chgForm.ShowDialog(this);
                    }
                }

                AuthenticatedUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных:\n" + ex.Message +
                    "\n\nПроверьте строку подключения в Services/DatabaseService.cs",
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
