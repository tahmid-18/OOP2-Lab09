using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Lab09
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository repo = new UserRepository();
        private int failed = 0;

        public LoginForm()
        {
            InitializeComponent();
            Ui.Setup(this, "Login", 400, 270);
            Ui.Place(txtUsername, 120, 25, 220);
            Ui.Place(txtPassword, 120, 65, 220);
            Ui.Place(btnLogin, 120, 110, 105, 32);
            Ui.Place(btnRegister, 235, 110, 105, 32);
            Ui.Place(btnDemo, 120, 215, 220, 32);
            lblMessage.Location = new System.Drawing.Point(20, 165);
            lblMessage.Text = "";
            btnLogin.Text = "Login";
            btnRegister.Text = "Register";
            btnDemo.Text = "Injection demo";
            txtPassword.UseSystemPasswordChar = true;
            AcceptButton = btnLogin;
            Ui.AddLabel(txtUsername, "Username");
            Ui.AddLabel(txtPassword, "Password");

            // -= then += makes sure each event is connected exactly once
            btnLogin.Click -= btnLogin_Click; btnLogin.Click += btnLogin_Click;
            btnRegister.Click -= btnRegister_Click; btnRegister.Click += btnRegister_Click;
            btnDemo.Click -= btnDemo_Click; btnDemo.Click += btnDemo_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || txtPassword.Text == "")
            {
                lblMessage.Text = "Enter username and password.";
                return;
            }
            try
            {
                string error;
                User user = repo.Login(txtUsername.Text.Trim(), txtPassword.Text, out error);
                if (user == null)
                {
                    failed++;
                    lblMessage.Text = error + " (attempt " + failed + " of 3)";
                    txtPassword.Clear();
                    if (failed >= 3) btnLogin.Enabled = false;
                    return;
                }
                failed = 0;
                Session.CurrentUser = user;
                Form dashboard = user.CreateDashboard();
                dashboard.FormClosed += (s, args) =>
                {
                    Session.Logout();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    lblMessage.Text = "";
                    Show();
                };
                dashboard.Show();
                Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (RegisterForm f = new RegisterForm()) f.ShowDialog(this);
        }

        private void btnDemo_Click(object sender, EventArgs e)
        {
            using (InjectionForm f = new InjectionForm()) f.ShowDialog(this);
        }
    }
}