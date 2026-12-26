using System.Windows.Forms;

namespace Lab09
{
    public abstract class User
    {
        public int UserId { get; private set; }
        public string FullName { get; private set; }

        protected User(int id, string fullName)
        {
            UserId = id;
            FullName = fullName;
        }

        public abstract Form CreateDashboard();
    }

    public class SuperAdmin : User
    {
        public SuperAdmin(int id, string name) : base(id, name) { }
        public override Form CreateDashboard() { return new SuperAdminForm(this); }
    }

    public class ShopOwner : User
    {
        public string ShopName { get; private set; }
        public ShopOwner(int id, string name, string shop) : base(id, name) { ShopName = shop; }
        public override Form CreateDashboard() { return new ShopOwnerForm(this); }
    }

    public class Customer : User
    {
        public Customer(int id, string name) : base(id, name) { }
        public override Form CreateDashboard() { return new CustomerForm(this); }
    }
}