using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ArendaApp.Models;
using ArendaApp.Services;

namespace ArendaApp.Forms
{
    /// <summary>
    /// Форма добавления или редактирования пользователя.
    /// В режиме добавления показывает поле «Пароль».
    /// В режиме редактирования показывает чекбокс «Заблокирован».
    /// </summary>
    public class AddEditUserForm : Form
    {
        private Label    lblLogin, lblPassword, lblRole, lblBlocked;
        private TextBox  txtLogin, txtPassword;
        private ComboBox cmbRole;
        private CheckBox chkBlocked;
        private Button   btnSave, btnCancel;

        private readonly User?       _editUser;
        private readonly UserService _userSvc;
        private readonly bool        _isEdit;

        public AddEditUserForm(User? editUser, UserService userSvc)
        {
            _editUser = editUser;
            _userSvc  = userSvc;
            _isEdit   = editUser != null;
            InitializeComponents();
            PopulateFields();
        }

        private void InitializeComponents()
        {
            Text            = _isEdit ? "Управление арендой — Редактирование пользователя"
                                       : "Управление арендой — Добавление пользователя";
            Size            = new Size(440, _isEdit ? 280 : 315);
            MinimumSize     = new Size(420, _isEdit ? 260 : 295);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterParent;
            Font            = new Font("Segoe UI", 9.5f);

            int y = 25;

            // ── Логин ──
            lblLogin = new Label  { Text="Логин:", Location=new Point(20,y), Size=new Size(120,26), TextAlign=ContentAlignment.MiddleLeft };
            txtLogin = new TextBox{ Location=new Point(150,y), Size=new Size(255,24), TabIndex=0 };
            y += 44;

            // ── Пароль (только добавление) ──
            lblPassword = new Label  { Text="Пароль:", Location=new Point(20,y), Size=new Size(120,26), TextAlign=ContentAlignment.MiddleLeft, Visible=!_isEdit };
            txtPassword = new TextBox{ Location=new Point(150,y), Size=new Size(255,24), UseSystemPasswordChar=true, TabIndex=1, Visible=!_isEdit };
            if (!_isEdit) y += 44;

            // ── Роль ──
            lblRole = new Label  { Text="Роль:", Location=new Point(20,y), Size=new Size(120,26), TextAlign=ContentAlignment.MiddleLeft };
            cmbRole = new ComboBox{ Location=new Point(150,y), Size=new Size(255,24), DropDownStyle=ComboBoxStyle.DropDownList, TabIndex=2 };
            y += 44;

            // Загрузить роли
            try
            {
                List<(int Id, string Name)> roles = _userSvc.GetRoles();
                foreach (var role in roles)
                    cmbRole.Items.Add(new RoleItem(role.Id, role.Name));
            }
            catch
            {
                cmbRole.Items.Add(new RoleItem(1, "Администратор"));
                cmbRole.Items.Add(new RoleItem(2, "Пользователь"));
            }
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;

            // ── Заблокирован (только редактирование) ──
            lblBlocked = new Label  { Text="Заблокирован:", Location=new Point(20,y), Size=new Size(120,26), TextAlign=ContentAlignment.MiddleLeft, Visible=_isEdit };
            chkBlocked = new CheckBox{ Location=new Point(150,y+2), Size=new Size(80,22), Text="Да", TabIndex=3, Visible=_isEdit };
            if (_isEdit) y += 44;

            y += 8;
            btnSave = new Button{ Text=_isEdit?"Сохранить":"Добавить", Location=new Point(150,y), Size=new Size(140,36), TabIndex=4 };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button{ Text="Отмена", Location=new Point(300,y), Size=new Size(105,36), TabIndex=5 };
            btnCancel.Click += (object? s, EventArgs ev) => Close();

            Controls.AddRange(new Control[]
            {
                lblLogin,    txtLogin,
                lblPassword, txtPassword,
                lblRole,     cmbRole,
                lblBlocked,  chkBlocked,
                btnSave,     btnCancel
            });
            AcceptButton = btnSave;
        }

        private void PopulateFields()
        {
            if (_editUser == null) return;
            txtLogin.Text = _editUser.Login;

            for (int i = 0; i < cmbRole.Items.Count; i++)
            {
                if (cmbRole.Items[i] is RoleItem ri && ri.Id == _editUser.RoleId)
                {
                    cmbRole.SelectedIndex = i;
                    break;
                }
            }
            chkBlocked.Checked = _editUser.IsBlocked;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Логин не может быть пустым.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRole.SelectedItem is not RoleItem role)
            {
                MessageBox.Show("Выберите роль.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool ok;
                string err;

                if (_isEdit && _editUser != null)
                {
                    ok = _userSvc.UpdateUser(_editUser.Id, login, role.Id,
                                             chkBlocked.Checked, out err);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        MessageBox.Show("Пароль не может быть пустым.",
                            "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ok = _userSvc.AddUser(login, txtPassword.Text, role.Id, out err);
                }

                if (!ok)
                {
                    MessageBox.Show(err, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Непредвиденная ошибка:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class RoleItem
        {
            public int    Id   { get; }
            public string Name { get; }
            public RoleItem(int id, string name) { Id = id; Name = name; }
            public override string ToString() => Name;
        }
    }
}
