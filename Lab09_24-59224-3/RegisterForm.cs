using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab09
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository repo = new UserRepository();

        public RegisterForm()
        {
            InitializeComponent();
            Ui.Setup(this, "Register", 420, 440);
            Ui.Place(txtFullName, 140, 20, 220);
            Ui.Place(txtUsername, 140, 60, 220);
            Ui.Place(txtPassword, 140, 100, 220);
            Ui.Place(txtEmail, 140, 140, 220);
            Ui.Place(txtPhone, 140, 180, 220);
            Ui.Place(cmbRole, 140, 220, 220);
            Ui.Place(grpShop, 20, 265, 380, 105);
            txtShopName.Parent = grpShop;
            cmbLocation.Parent = grpShop;
            Ui.Place(txtShopName, 120, 28, 220);
            Ui.Place(cmbLocation, 120, 65, 220);
            Ui.Place(btnRegister, 140, 390, 220, 32);

            grpShop.Text = "Shop details";
            grpShop.Enabled = false;
            btnRegister.Text = "Register";
            txtPassword.UseSystemPasswordChar = true;

            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new object[] { "Customer", "ShopOwner" });
            cmbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocation.Items.Clear();
            cmbLocation.Items.AddRange(new object[] { "Dhaka", "Chattogram", "Sylhet" });

            Ui.AddLabel(txtFullName, "Full name");
            Ui.AddLabel(txtUsername, "Username");
            Ui.AddLabel(txtPassword, "Password");
            Ui.AddLabel(txtEmail, "Email");
            Ui.AddLabel(txtPhone, "Phone");
            Ui.AddLabel(cmbRole, "Role");
            Ui.AddLabel(txtShopName, "Shop name");
            Ui.AddLabel(cmbLocation, "Location");

            btnRegister.Click -= btnRegister_Click;
            btnRegister.Click += btnRegister_Click;
            cmbRole.SelectedIndexChanged -= cmbRole_SelectedIndexChanged;
            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            grpShop.Enabled = cmbRole.Text == "ShopOwner";
        }

        private bool Check(Control c, bool valid, string message)
        {
            errorProvider.SetError(c, valid ? "" : message);
            return valid;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            bool owner = cmbRole.Text == "ShopOwner";
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();

            // single & runs every check, so all errors show at once
            bool ok =
                Check(txtFullName, Regex.IsMatch(txtFullName.Text.Trim(), @"^[A-Za-z. ]{3,50}$"), "3-50 letters")
              & Check(txtUsername, Regex.IsMatch(username, @"^[A-Za-z0-9_]{4,20}$"), "4-20 letters, digits or _")
              & Check(txtPassword, txtPassword.Text.Length >= 4, "At least 4 characters")
              & Check(txtEmail, Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$"), "Invalid email")
              & Check(txtPhone, Regex.IsMatch(txtPhone.Text, @"^01[3-9]\d{8}$"), "11 digits, starts with 01")
              & Check(cmbRole, cmbRole.SelectedIndex >= 0, "Choose a role")
              & Check(txtShopName, !owner || txtShopName.Text.Trim() != "", "Enter shop name")
              & Check(cmbLocation, !owner || cmbLocation.SelectedIndex >= 0, "Choose location");
            if (!ok) return;

            try
            {
                if (!Check(txtUsername, !repo.UsernameExists(username), "Username taken")) return;
                if (!Check(txtEmail, !repo.EmailExists(email), "Email already registered")) return;

                repo.Register(txtFullName.Text.Trim(), username, txtPassword.Text, email,
                    txtPhone.Text, cmbRole.Text,
                    owner ? txtShopName.Text.Trim() : null,
                    owner ? cmbLocation.Text : null);

                MessageBox.Show(owner ? "Registered. Wait for admin approval." : "Registered. You can log in.");
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}