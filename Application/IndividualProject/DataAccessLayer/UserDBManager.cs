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
        public User GetUserById(int userId)
        {
            User user = null; // Initialize user to null

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Select the user details based on the user_id
                    string query = @"SELECT user_id, username, email, password, address 
                             FROM [user] WHERE user_id = @userId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int id = int.Parse(reader["user_id"].ToString());
                                string username = reader["username"].ToString();
                                string email = reader["email"].ToString();
                                string password = reader["password"].ToString();
                                string address = reader["address"].ToString(); // Retrieve the address

                                user = new User(id, username, email, password, address);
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
        public void InsertUserAddress(int userId, string address)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Update the user's address
                    string query = @"UPDATE [user] 
                             SET address = @Address 
                             WHERE user_id = @UserId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@Address", address);
                        command.Parameters.AddWithValue("@UserId", userId);

                        // Execute the update query
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void UpdateUserDetails(int userId, string newUsername, string newEmail, string newAddress)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Update the user's username, email, and address
                    string query = @"UPDATE [user]
                                     SET username = @NewUsername,
                                         email = @NewEmail,
                                         address = @NewAddress
                                     WHERE user_id = @UserId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@NewUsername", newUsername);
                        command.Parameters.AddWithValue("@NewEmail", newEmail);
                        command.Parameters.AddWithValue("@NewAddress", newAddress);
                        command.Parameters.AddWithValue("@UserId", userId);

                        // Execute the update query
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"SELECT user_id, username, email, password, address FROM [user];";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = int.Parse(reader["user_id"].ToString());
                                string username = reader["username"].ToString();
                                string email = reader["email"].ToString();
                                string password = reader["password"].ToString();
                                string address = reader["address"].ToString();

                                users.Add(new User(id, username, email, password, address));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return users;
        }
    }
}
