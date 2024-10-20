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
    public class UserDBManager : IUserDBManager
    {
        public void InsertUser(string username,string email, string hashedPassword)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Insert the user details
                    string query = @"INSERT INTO [user] (username, email, password)
                             VALUES (@username, @Email, @Password);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Use the properties of the User object to add parameters
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Password", hashedPassword);

                        // Execute the query and get the inserted user's ID
                       command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        public User GetUserByUsername(string username)
        {
            User user = null; // Initialize user to null

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Select the user details based on the username
                    string query = @"SELECT user_id,username, email, password FROM [user] WHERE username = @username;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read()) 
                            {
                                int id=int.Parse(reader["user_id"].ToString());
                                string username1 = reader["username"].ToString();
                                string email = reader["email"].ToString();
                                string password = reader["password"].ToString();

                                user = new User(id, username1,email, password);
                                
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return user; 
        }

    }
}
