using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Lab09
{
    public partial class InjectionForm : Form
    {
        public InjectionForm()
        {
            InitializeComponent();
            Ui.Setup(this, "SQL Injection Demo", 500, 330);
            Ui.Place(txtUsername, 120, 20, 300);
            Ui.Place(txtPassword, 120, 60, 300);
            Ui.Place(btnUnsafe, 120, 100, 140, 32);
            Ui.Place(btnSafe, 280, 100, 140, 32);
            txtSql.Multiline = true;
            txtSql.ReadOnly = true;
            Ui.Place(txtSql, 20, 145, 460, 130);
            lblResult.Location = new System.Drawing.Point(20, 290);
            lblResult.Text = "";
            btnUnsafe.Text = "Unsafe login";
            btnSafe.Text = "Safe login";
            txtPassword.UseSystemPasswordChar = true;
            Ui.AddLabel(txtUsername, "Username");
            Ui.AddLabel(txtPassword, "Password");

            btnUnsafe.Click -= btnUnsafe_Click; btnUnsafe.Click += btnUnsafe_Click;
            btnSafe.Click -= btnSafe_Click; btnSafe.Click += btnSafe_Click;
        }

        private void btnUnsafe_Click(object sender, EventArgs e)
        {
            // WRONG on purpose: user text is joined into the SQL
            string sql = "SELECT FullName FROM Users WHERE Username = '" + txtUsername.Text +
                         "' AND PasswordHash = '" + PasswordHasher.Hash(txtPassword.Text) + "'";
            txtSql.Text = sql;
            try
            {
                object name = DbHelper.ExecuteScalar(sql);
                lblResult.Text = name == null ? "Login refused" : "Logged in as " + name;
            }
            catch (SqlException ex) { lblResult.Text = ex.Message; }
        }

        private void btnSafe_Click(object sender, EventArgs e)
        {
            string sql = "SELECT FullName FROM Users WHERE Username = @u AND PasswordHash = @h";
            txtSql.Text = sql;
            try
            {
                object name = DbHelper.ExecuteScalar(sql,
                    new SqlParameter("@u", txtUsername.Text),
                    new SqlParameter("@h", PasswordHasher.Hash(txtPassword.Text)));
                lblResult.Text = name == null ? "Login refused" : "Logged in as " + name;
            }
            catch (SqlException ex) { lblResult.Text = ex.Message; }
        }
    }
}