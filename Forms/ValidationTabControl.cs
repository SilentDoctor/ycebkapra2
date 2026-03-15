using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ArendaApp.Services;

namespace ArendaApp.Forms
{
    public class ValidationTabControl : UserControl
    {
        private Label lblPhoneTitle;
        private TextBox txtPhone;
        private Button btnGet;
        private Button btnSend;
        private Label lblResult;

        private readonly TransferSimulatorService _simSvc = new TransferSimulatorService();
        private readonly PhoneValidationService _valSvc = new PhoneValidationService();
        private TestCaseDocService _docSvc;

        private string _currentPhone = string.Empty;

        public ValidationTabControl()
        {
            InitializeComponents();
            TryAutoLoadDocx();
        }

        private void InitializeComponents()
        {
            Font = new Font("Segoe UI", 10f);

            lblPhoneTitle = new Label
            {
                Text = "Номер телефона:",
                Location = new Point(20, 22),
                Size = new Size(160, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };

            txtPhone = new TextBox
            {
                Location = new Point(190, 22),
                Size = new Size(300, 28),
                ReadOnly = true,
                BackColor = SystemColors.Window,
                Font = new Font("Segoe UI", 11f),
                TabIndex = 0
            };

            btnGet = new Button
            {
                Text = "Получить данные",
                Location = new Point(20, 72),
                Size = new Size(190, 40),
                TabIndex = 1
            };
            btnGet.Click += BtnGet_Click;

            btnSend = new Button
            {
                Text = "Отправить результат теста",
                Location = new Point(225, 72),
                Size = new Size(240, 40),
                TabIndex = 2,
                Enabled = false
            };
            btnSend.Click += BtnSend_Click;

            lblResult = new Label
            {
                Text = "",
                Location = new Point(20, 135),
                Size = new Size(600, 40),
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Controls.AddRange(new Control[]
            {
                lblPhoneTitle, txtPhone,
                btnGet, btnSend,
                lblResult
            });
        }

        private void TryAutoLoadDocx()
        {
            string[] candidates = new[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestKeis-3.docx"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ТестКейс.docx"),
                "TestKeis-3.docx",
                "ТестКейс.docx"
            };
            foreach (var p in candidates)
            {
                if (File.Exists(p))
                {
                    _docSvc = new TestCaseDocService(p);
                    return;
                }
            }
        }

        private async void BtnGet_Click(object sender, EventArgs e)
        {
            btnGet.Enabled = false;
            btnSend.Enabled = false;
            _currentPhone = string.Empty;
            txtPhone.Text = string.Empty;
            lblResult.Text = "Загрузка...";
            lblResult.ForeColor = Color.DarkBlue;

            try
            {
                string phone = await _simSvc.GetMobilePhoneAsync();
                _currentPhone = phone;
                txtPhone.Text = phone;
                lblResult.Text = "Данные получены. Нажмите «Отправить результат теста».";
                lblResult.ForeColor = Color.Gray;
                btnSend.Enabled = true;
            }
            catch (Exception ex)
            {
                lblResult.Text = "Ошибка: " + ex.Message;
                lblResult.ForeColor = Color.DarkRed;
            }
            finally
            {
                btnGet.Enabled = true;
            }
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentPhone))
            {
                lblResult.Text = "Сначала получите данные.";
                lblResult.ForeColor = Color.DarkRed;
                return;
            }

            var result = _valSvc.Validate(_currentPhone);

            if (result.IsValid)
            {
                lblResult.Text = "Номер прошёл проверку — Успешно";
                lblResult.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblResult.Text = "Номер не прошёл проверку — Не успешно";
                lblResult.ForeColor = Color.DarkRed;
            }

            // Записать в docx если найден рядом с exe
            if (_docSvc != null)
            {
                try
                {
                    int row = result.IsValid ? 0 : 1;
                    _docSvc.WriteRow(row, "", "", result.ResultText);
                }
                catch { }
            }
        }
    }
}