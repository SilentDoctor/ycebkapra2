using System;
using System.Drawing;
using System.Windows.Forms;
using ArendaApp.Models;
using ArendaApp.Services;

namespace ArendaApp.Forms
{
    /// <summary>
    /// Главная форма приложения с вкладками:
    ///   - «Пользователи» (только Администратор) — Модуль 3
    ///   - «Валидация телефона» — Модуль 4
    /// </summary>
    public class MainForm : Form
    {
        private TabControl tabControl;
        private TabPage    tabUsers;
        private TabPage    tabValidation;
        private ToolStrip  toolStrip;

        // Вкладка «Пользователи»
        private DataGridView dgvUsers   = null!;
        private Button       btnAdd     = null!;
        private Button       btnEdit    = null!;
        private Button       btnRefresh = null!;

        private readonly User        _currentUser;
        private readonly UserService _userSvc = new UserService();

        public MainForm(User user)
        {
            _currentUser = user;
            InitializeComponents();
            if (_currentUser.IsAdmin) LoadUsers();
        }

        private void InitializeComponents()
        {
            Text          = "Управление арендой недвижимости";
            Size          = new Size(980, 660);
            MinimumSize   = new Size(820, 540);
            StartPosition = FormStartPosition.CenterScreen;
            Font          = new Font("Segoe UI", 9.5f);

            // ── ToolStrip ──
            toolStrip = new ToolStrip { Dock = DockStyle.Top };

            var lblUser = new ToolStripLabel(
                "  Пользователь: " + _currentUser.Login +
                "   |   Роль: " + _currentUser.RoleName + "  ")
            {
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            var btnChangePwd = new ToolStripButton("Сменить пароль")
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text
            };
            btnChangePwd.Click += (object? s, EventArgs ev) =>
            {
                using (var f = new ChangePasswordForm(_currentUser.Id, _userSvc))
                    f.ShowDialog(this);
            };

            toolStrip.Items.Add(lblUser);
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(btnChangePwd);

            // ── TabControl ──
            tabControl = new TabControl { Dock = DockStyle.Fill };

            if (_currentUser.IsAdmin)
            {
                tabUsers = new TabPage("Пользователи");
                BuildUsersTab(tabUsers);
                tabControl.TabPages.Add(tabUsers);
            }

            tabValidation = new TabPage("Валидация телефона (Модуль 4)");
            var valTab = new ValidationTabControl { Dock = DockStyle.Fill };
            tabValidation.Controls.Add(valTab);
            tabControl.TabPages.Add(tabValidation);

            Controls.Add(tabControl);
            Controls.Add(toolStrip);
        }

        // ─────────────────────────────────────────────
        // ВКЛАДКА ПОЛЬЗОВАТЕЛЕЙ
        // ─────────────────────────────────────────────

        private void BuildUsersTab(TabPage page)
        {
            dgvUsers = new DataGridView
            {
                Dock                = DockStyle.Fill,
                ReadOnly            = true,
                AllowUserToAddRows  = false,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect         = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible   = false,
                BackgroundColor     = SystemColors.Window
            };

            var btnPanel = new FlowLayoutPanel
            {
                Dock          = DockStyle.Bottom,
                Height        = 52,
                FlowDirection = FlowDirection.RightToLeft,
                Padding       = new Padding(6, 8, 6, 6)
            };

            btnRefresh = new Button { Text = "Обновить",      Size = new Size(108, 34) };
            btnEdit    = new Button { Text = "Редактировать", Size = new Size(158, 34) };
            btnAdd     = new Button { Text = "Добавить",      Size = new Size(130, 34) };

            btnRefresh.Click += (object? s, EventArgs ev) => LoadUsers();
            btnEdit.Click    += BtnEdit_Click;
            btnAdd.Click     += BtnAdd_Click;

            btnPanel.Controls.AddRange(new Control[] { btnRefresh, btnEdit, btnAdd });

            page.Controls.Add(dgvUsers);
            page.Controls.Add(btnPanel);
        }

        private void LoadUsers()
        {
            try
            {
                var users = _userSvc.GetAllUsers();
                dgvUsers.DataSource = null;
                dgvUsers.Columns.Clear();
                dgvUsers.DataSource = users;

                if (dgvUsers.Columns.Count == 0) return;

                dgvUsers.Columns["Id"].HeaderText             = "ID";
                dgvUsers.Columns["Login"].HeaderText          = "Логин";
                dgvUsers.Columns["PasswordHash"].Visible      = false;
                dgvUsers.Columns["RoleId"].Visible            = false;
                dgvUsers.Columns["RoleName"].HeaderText       = "Роль";
                dgvUsers.Columns["IsBlocked"].HeaderText      = "Заблокирован";
                dgvUsers.Columns["FailedAttempts"].HeaderText = "Неудачных попыток";
                dgvUsers.Columns["LastLoginAt"].HeaderText    = "Последний вход";
                dgvUsers.Columns["IsFirstLogin"].HeaderText   = "Первый вход";
                dgvUsers.Columns["CreatedAt"].HeaderText      = "Создан";
                dgvUsers.Columns["IsAdmin"].Visible           = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using (var f = new AddEditUserForm(null, _userSvc))
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadUsers();
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not User sel)
            {
                MessageBox.Show("Выберите пользователя из списка.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var f = new AddEditUserForm(sel, _userSvc))
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadUsers();
        }
    }
}
