using System;
using System.Windows.Forms;

namespace Lab09
{
    public partial class ShopOwnerForm : Form
    {
        public ShopOwnerForm(ShopOwner owner)
        {
            InitializeComponent();
            Ui.Setup(this, "Shop Owner", 420, 160);
            lblWelcome.Location = new System.Drawing.Point(30, 35);
            lblWelcome.Text = "Welcome " + owner.FullName + " - " + owner.ShopName;
            Ui.Place(btnLogout, 270, 100, 120, 32);
            btnLogout.Text = "Logout";
            btnLogout.Click -= btnLogout_Click;
            btnLogout.Click += btnLogout_Click;
        }

        private void btnLogout_Click(object sender, EventArgs e) { Close(); }
    }
}