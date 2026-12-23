using System;
using System.Drawing;
using System.Windows.Forms;
using PixelApp.Data;
using PixelApp.Models;

namespace PixelApp.UI
{
    public class AuthForm : Form
    {
        private TextBox _loginTextBox;
        private TextBox _passwordTextBox;
        private Button _loginButton;
        private Button _guestButton;
        private Label _messageLabel;

        public AuthForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            this.Text = "Авторизация — ООО «Пиксель»";
            this.Width = 520;
            this.Height = 420;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            StyleHelper.ApplyFormStyle(this);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 7;
            layout.Padding = new Padding(30);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(layout);

            PictureBox logoBox = new PictureBox();
            logoBox.Image = Properties.Resources.logo;
            logoBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoBox.Dock = DockStyle.Fill;
            layout.Controls.Add(logoBox, 0, 0);

            Label titleLabel = new Label();
            titleLabel.Text = "Вход в систему";
            titleLabel.Font = StyleHelper.TitleFont;
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            layout.Controls.Add(titleLabel, 0, 1);

            Label loginLabel = new Label();
            loginLabel.Text = "Логин";
            loginLabel.Dock = DockStyle.Fill;
            loginLabel.TextAlign = ContentAlignment.BottomLeft;
            layout.Controls.Add(loginLabel, 0, 2);

            _loginTextBox = new TextBox();
            _loginTextBox.Dock = DockStyle.Fill;
            _loginTextBox.Font = StyleHelper.DefaultFont;
            layout.Controls.Add(_loginTextBox, 0, 3);

            Label passwordLabel = new Label();
            passwordLabel.Text = "Пароль";
            passwordLabel.Dock = DockStyle.Fill;
            passwordLabel.TextAlign = ContentAlignment.BottomLeft;
            layout.Controls.Add(passwordLabel, 0, 4);

            _passwordTextBox = new TextBox();
            _passwordTextBox.Dock = DockStyle.Fill;
            _passwordTextBox.Font = StyleHelper.DefaultFont;
            _passwordTextBox.UseSystemPasswordChar = true;
            layout.Controls.Add(_passwordTextBox, 0, 5);

            FlowLayoutPanel buttonsPanel = new FlowLayoutPanel();
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.FlowDirection = FlowDirection.LeftToRight;
            buttonsPanel.Padding = new Padding(0, 15, 0, 0);

            _loginButton = new Button();
            _loginButton.Text = "Войти";
            _loginButton.Width = 140;
            StyleHelper.StyleButton(_loginButton, true);
            _loginButton.Click += LoginButton_Click;
            buttonsPanel.Controls.Add(_loginButton);

            _guestButton = new Button();
            _guestButton.Text = "Войти как гость";
            _guestButton.Width = 180;
            _guestButton.Margin = new Padding(10, 0, 0, 0);
            StyleHelper.StyleButton(_guestButton, false);
            _guestButton.Click += GuestButton_Click;
            buttonsPanel.Controls.Add(_guestButton);

            _messageLabel = new Label();
            _messageLabel.AutoSize = true;
            _messageLabel.ForeColor = Color.DarkRed;
            _messageLabel.Padding = new Padding(10, 10, 0, 0);
            buttonsPanel.Controls.Add(_messageLabel);

            layout.Controls.Add(buttonsPanel, 0, 6);
            this.AcceptButton = _loginButton;
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string login = _loginTextBox.Text.Trim();
            string password = _passwordTextBox.Text.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                _messageLabel.Text = "Введите логин и пароль.";
                return;
            }
            try
            {
                User user = Repository.Authenticate(login, password);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                OpenProducts(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выполнить вход.\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuestButton_Click(object sender, EventArgs e)
        {
            User guest = new User();
            guest.UserId = 0;
            guest.FullName = "Гость";
            guest.RoleName = "Гость";
            OpenProducts(guest);
        }

        private void OpenProducts(User user)
        {
            this.Hide();
            ProductListForm form = new ProductListForm(user);
            form.FormClosed += (s, args) =>
            {
                _passwordTextBox.Text = string.Empty;
                _messageLabel.Text = string.Empty;
                this.Show();
                this.Activate();
            };
            form.Show();
        }
    }
}
