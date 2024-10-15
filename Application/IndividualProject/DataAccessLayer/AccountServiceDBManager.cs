using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class AccountServiceDBManager : IAccountServiceDBManager
    {
        public User CheckNameExistance(string name)
        {
            User user = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();
                    string query = @"SELECT user_id, username, password FROM [user] WHERE username = @username;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", name);

                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            int userId = reader.GetInt32(reader.GetOrdinal("user_id"));
                            string userName = reader.GetString(reader.GetOrdinal("username"));
                            string userPassword = reader.GetString(reader.GetOrdinal("password"));

                            user = new User(userId, userName, userPassword);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return user;
        }
    }
}
