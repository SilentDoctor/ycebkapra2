using System;
using System.Drawing;
using System.Windows.Forms;
using ArendaApp.Services;

namespace ArendaApp.Forms
{
    /// <summary>
    /// Форма смены пароля (вызывается при первом входе или вручную).
    /// Все три поля обязательны.
    /// </summary>
    public class ChangePasswordForm : Form
    {
        private Label   lblCurrent, lblNew, lblConfirm;
        private TextBox txtCurrent, txtNew, txtConfirm;
        private Button  btnChange, btnCancel;

        private readonly int         _userId;
        private readonly UserService _userSvc;

        public ChangePasswordForm(int userId, UserService userSvc)
        {
            _userId  = userId;
            _userSvc = userSvc;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text            = "Управление арендой — Смена пароля";
            Size            = new Size(440, 260);
            MinimumSize     = new Size(420, 240);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterParent;
            Font            = new Font("Segoe UI", 9.5f);

            lblCurrent = MakeLabel("Текущий пароль:", 25);
            txtCurrent = MakePassBox(25, 0);

            lblNew     = MakeLabel("Новый пароль:",   65);
            txtNew     = MakePassBox(65, 1);

            lblConfirm = MakeLabel("Подтверждение:",  105);
            txtConfirm = MakePassBox(105, 2);

            btnChange = new Button
            {
                Text     = "Изменить пароль",
                Location = new Point(150, 152),
                Size     = new Size(160, 36),
                TabIndex = 3
            };
            btnChange.Click += BtnChange_Click;

            btnCancel = new Button
            {
                Text     = "Отмена",
                Location = new Point(320, 152),
                Size     = new Size(90, 36),
                TabIndex = 4
            };
            btnCancel.Click += (object? s, EventArgs ev) => Close();

            Controls.AddRange(new Control[]
            {
                lblCurrent, txtCurrent,
                lblNew,     txtNew,
                lblConfirm, txtConfirm,
                btnChange,  btnCancel
            });
            AcceptButton = btnChange;
        }

        private static Label MakeLabel(string text, int y) => new Label
        {
            Text      = text,
            Location  = new Point(20, y),
            Size      = new Size(125, 28),
            TextAlign = ContentAlignment.MiddleLeft
        };

        private static TextBox MakePassBox(int y, int tabIdx) => new TextBox
        {
            Location              = new Point(155, y),
            Size                  = new Size(250, 24),
            UseSystemPasswordChar = true,
            TabIndex              = tabIdx
        };

        private void BtnChange_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrent.Text) ||
                string.IsNullOrWhiteSpace(txtNew.Text)     ||
                string.IsNullOrWhiteSpace(txtConfirm.Text))
            {
                MessageBox.Show("Все поля обязательны для заполнения.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string err;
                bool ok = _userSvc.ChangePassword(
                    _userId, txtCurrent.Text, txtNew.Text, txtConfirm.Text, out err);

                if (!ok)
                {
                    MessageBox.Show(err, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Пароль успешно изменён.",
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при смене пароля:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
