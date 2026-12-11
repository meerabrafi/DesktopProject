
#nullable disable
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace projectfinal1.Admin
{
    internal class adminrepo
    {
        private string connectionString =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=AdminDB;Integrated Security=True";

        public void SaveInFile(AdminModel admin)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Admin (Username, Password) VALUES (@username, @password)";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@username", admin.GetUsername());
                cmd.Parameters.AddWithValue("@password", admin.GetPassword());

                cmd.ExecuteNonQuery();
            }
        }

        public void SaveAllDataIntoFile(List<AdminModel> admins)
        {
            // Is method ko abhi use nahi karna.
        }

        public List<AdminModel> GetAdminsFromFile()
        {
            List<AdminModel> adminModels = new List<AdminModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Admin";

                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int adminId = Convert.ToInt32(reader["AdminId"]);
                    string username = Convert.ToString(reader["Username"]);
                    string password = Convert.ToString(reader["Password"]);

                    AdminModel admin = new AdminModel(
                        adminId,
                        username,
                        password
                    );

                    adminModels.Add(admin);
                }
            }

            return adminModels;
        }
    }
}
