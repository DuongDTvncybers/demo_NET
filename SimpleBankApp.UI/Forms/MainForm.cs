using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleBankApp.UI
{
    public class MainForm : Form
    {
        private Button _btnLogout = null!;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "SimpleBankApp - Main";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(640, 360);

            var lbl = new Label
            {
                Text = "Welcome to SimpleBankApp!",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                Location = new Point(20, 20),
                AutoSize = true
            };

            _btnLogout = new Button { Text = "Logout", Location = new Point(20, 60) };
            _btnLogout.Click += (s, e) => this.Close();

            this.Controls.Add(lbl);
            this.Controls.Add(_btnLogout);
        }
    }
}
