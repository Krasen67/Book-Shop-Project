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
    public class CredentialServiceDBManager : ICredentialServiceDBManager
    {
        public bool CheckNameExistance(string name)
        {
            bool userExists=false;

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

                            userExists=true;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return userExists;
        }
        public bool CheckEmailExistance(string email)
        {
            bool emailExists = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();
                    string query = @"SELECT user_id FROM [user] WHERE email = @Email;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            emailExists = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return emailExists;
        }

        public string GetPasswordByUsername(string name)
        {
            string password = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();
                    string query = @"SELECT password FROM [user] WHERE username = @username;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", name);

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            password = reader.GetString(reader.GetOrdinal("password"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return password;
        }

    }
}
