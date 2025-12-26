using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using SimpleBankApp.Services.Interfaces;

namespace SimpleBankApp.UI
{
    public class LoginForm : Form
    {
        private readonly IAuthenticationService _authService;
        private readonly IServiceProvider _serviceProvider;

        private TextBox _txtUsername = null!;
        private TextBox _txtPassword = null!;
        private Button _btnLogin = null!;
        private Button _btnExit = null!;

        public LoginForm(IAuthenticationService authService, IServiceProvider serviceProvider)
        {
            _authService = authService;
            _serviceProvider = serviceProvider;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "SimpleBankApp - Login";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(360, 200);
            this.MaximizeBox = false;

            var lblTitle = new Label
            {
                Text = "Welcome",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 10)
            };

            var lblUser = new Label { Text = "Username", Location = new Point(20, 50), AutoSize = true };
            _txtUsername = new TextBox { Location = new Point(120, 46), Width = 200 };

            var lblPass = new Label { Text = "Password", Location = new Point(20, 90), AutoSize = true };
            _txtPassword = new TextBox { Location = new Point(120, 86), Width = 200, UseSystemPasswordChar = true };

            _btnLogin = new Button { Text = "Login", Location = new Point(120, 130), Width = 95 };
            _btnLogin.Click += async (s, e) => await OnLoginClicked();

            _btnExit = new Button { Text = "Exit", Location = new Point(225, 130), Width = 95 };
            _btnExit.Click += (s, e) => Application.Exit();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(_txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(_txtPassword);
            this.Controls.Add(_btnLogin);
            this.Controls.Add(_btnExit);

            this.AcceptButton = _btnLogin;
        }

        private async Task OnLoginClicked()
        {
            var username = _txtUsername.Text.Trim();
            var password = _txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = await _authService.AuthenticateAsync(username, password);
                if (user == null)
                {
                    MessageBox.Show("Invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Success: open MainForm
                this.Hide();
                var main = _serviceProvider.GetRequiredService<MainForm>();
                main.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
