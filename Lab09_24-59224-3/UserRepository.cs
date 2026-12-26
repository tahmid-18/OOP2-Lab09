using System;
using System.Data;
using System.Data.SqlClient;

namespace Lab09
{
    public class UserRepository
    {
        public User Login(string username, string password, out string error)
        {
            error = "";
            DataTable t = DbHelper.GetDataTable(
                @"SELECT u.UserId, u.FullName, u.Role, u.Status, s.ShopName
                  FROM Users u LEFT JOIN Shops s ON s.OwnerId = u.UserId
                  WHERE u.Username = @u AND u.PasswordHash = @h",
                new SqlParameter("@u", username),
                new SqlParameter("@h", PasswordHasher.Hash(password)));

            if (t.Rows.Count == 0) { error = "Wrong username or password."; return null; }

            DataRow r = t.Rows[0];
            string status = r["Status"].ToString();
            if (status == "Pending") { error = "Waiting for Super Admin approval."; return null; }
            if (status == "Suspended") { error = "Your account is suspended."; return null; }

            int id = (int)r["UserId"];
            string name = r["FullName"].ToString();
            string role = r["Role"].ToString();

            if (role == "SuperAdmin") return new SuperAdmin(id, name);
            if (role == "ShopOwner") return new ShopOwner(id, name, r["ShopName"].ToString());
            return new Customer(id, name);
        }

        public bool UsernameExists(string username)
        {
            return (int)DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Users WHERE Username = @u",
                new SqlParameter("@u", username)) > 0;
        }

        public bool EmailExists(string email)
        {
            return (int)DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Users WHERE Email = @e",
                new SqlParameter("@e", email)) > 0;
        }

        public void Register(string name, string username, string password, string email,
                             string phone, string role, string shop, string location)
        {
            string sql = @"SET XACT_ABORT ON;
                BEGIN TRANSACTION;
                INSERT INTO Users (FullName, Username, PasswordHash, Email, Phone, Role, Status)
                VALUES (@name, @u, @h, @e, @p, @role, @status);
                IF @role = 'ShopOwner'
                    INSERT INTO Shops (OwnerId, ShopName, Location)
                    VALUES (SCOPE_IDENTITY(), @shop, @loc);
                COMMIT;";

            DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@name", name),
                new SqlParameter("@u", username),
                new SqlParameter("@h", PasswordHasher.Hash(password)),
                new SqlParameter("@e", email),
                new SqlParameter("@p", phone),
                new SqlParameter("@role", role),
                new SqlParameter("@status", role == "ShopOwner" ? "Pending" : "Active"),
                new SqlParameter("@shop", (object)shop ?? DBNull.Value),
                new SqlParameter("@loc", (object)location ?? DBNull.Value));
        }

        public DataTable Search(string keyword, string role)
        {
            return DbHelper.GetDataTable(
                @"SELECT UserId, FullName, Username, Email, Role, Status FROM Users
                  WHERE (FullName LIKE @kw OR Username LIKE @kw)
                    AND (@role = 'All' OR Role = @role)",
                new SqlParameter("@kw", "%" + keyword + "%"),
                new SqlParameter("@role", role));
        }

        public bool ChangeStatus(int userId, string status)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE Users SET Status = @s WHERE UserId = @id AND Role <> 'SuperAdmin'",
                new SqlParameter("@s", status),
                new SqlParameter("@id", userId)) == 1;
        }
    }
}