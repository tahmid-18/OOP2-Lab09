using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Lab09
{
    public partial class SuperAdminForm : Form
    {
        private readonly UserRepository repo = new UserRepository();

        public SuperAdminForm(User user)
        {
            InitializeComponent();
            Ui.Setup(this, "Super Admin - " + user.FullName, 700, 420);
            Ui.Place(txtSearch, 80, 20, 220);
            Ui.Place(cmbRoleFilter, 380, 20, 180);
            Ui.Place(dgvUsers, 20, 65, 660, 290);
            Ui.Place(btnApprove, 20, 370, 120, 32);
            Ui.Place(btnSuspend, 150, 370, 120, 32);
            Ui.Place(btnLogout, 560, 370, 120, 32);

            btnApprove.Text = "Approve";
            btnSuspend.Text = "Suspend";
            btnLogout.Text = "Logout";

            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cmbRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoleFilter.Items.Clear();
            cmbRoleFilter.Items.AddRange(new object[] { "All", "SuperAdmin", "ShopOwner", "Customer" });

            Ui.AddLabel(txtSearch, "Search");
            Ui.AddLabel(cmbRoleFilter, "Role");

            Load -= SuperAdminForm_Load; Load += SuperAdminForm_Load;
            txtSearch.TextChanged -= txtSearch_TextChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbRoleFilter.SelectedIndexChanged -= cmbRoleFilter_SelectedIndexChanged;
            cmbRoleFilter.SelectedIndexChanged += cmbRoleFilter_SelectedIndexChanged;
            btnApprove.Click -= btnApprove_Click; btnApprove.Click += btnApprove_Click;
            btnSuspend.Click -= btnSuspend_Click; btnSuspend.Click += btnSuspend_Click;
            btnLogout.Click -= btnLogout_Click; btnLogout.Click += btnLogout_Click;
        }

        private void SuperAdminForm_Load(object sender, EventArgs e)
        {
            cmbRoleFilter.SelectedIndex = 0;   // this also loads the grid
        }

        private void LoadUsers()
        {
            try { dgvUsers.DataSource = repo.Search(txtSearch.Text.Trim(), cmbRoleFilter.Text); }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { LoadUsers(); }
        private void cmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e) { LoadUsers(); }
        private void btnApprove_Click(object sender, EventArgs e) { ChangeStatus("Active"); }
        private void btnSuspend_Click(object sender, EventArgs e) { ChangeStatus("Suspended"); }
        private void btnLogout_Click(object sender, EventArgs e) { Close(); }

        private void ChangeStatus(string status)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = (int)dgvUsers.CurrentRow.Cells["UserId"].Value;

            if (MessageBox.Show("Set this user to " + status + "?", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                if (repo.ChangeStatus(id, status)) LoadUsers();
                else MessageBox.Show("The Super Admin cannot be changed.");
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
        }
    }
}