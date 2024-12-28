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
        public void InsertUser(User user)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Insert the user details
                    string query = @"INSERT INTO [user] (username, email, password)
                             VALUES (@username, @Email, @Password);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Use the properties of the User object to add parameters
                        command.Parameters.AddWithValue("@username", user.GetUsername());
                        command.Parameters.AddWithValue("@Email", user.GetEmail());
                        command.Parameters.AddWithValue("@Password", user.GetPassword());

                        // Execute the query and get the inserted user's ID
                        int userId = (int)command.ExecuteScalar();

                        User user1 = new User(userId, user.GetUsername(), user.GetEmail(), user.GetPassword(), null);
                        InsertInCustomerTable(user1);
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

                                user = new User(id, username1,email, password,null);
                                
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
        public void InsertUserAddress(User user)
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
                        command.Parameters.AddWithValue("@Address", user.GetAddress());
                        command.Parameters.AddWithValue("@UserId", user.getId());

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
        public void UpdateUserDetails(User user)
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
                        command.Parameters.AddWithValue("@NewUsername", user.GetUsername());
                        command.Parameters.AddWithValue("@NewEmail", user.GetEmail());
                        if (user.GetAddress() == null)
                        {
                            command.Parameters.AddWithValue("@NewAddress", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@NewAddress", user.GetAddress());
                        }
                        command.Parameters.AddWithValue("@UserId", user.getId());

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
        public bool IsUserAdmin(User user)
        {
            bool isAdmin = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();
                    string query = @"SELECT user_id FROM [admin] WHERE user_id = @userId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", user.getId());

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            isAdmin = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return isAdmin;
        }
        public void InsertInAdminTable(User user)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Insert the admin details
                    string query = @"INSERT INTO [admin] (user_id)
                             VALUES (@UserId);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Use the properties of the User object to add parameters
                        command.Parameters.AddWithValue("@UserId", user.getId());

                        // Execute the query
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as required
                throw new Exception("An error occurred while inserting the admin.", ex);
            }
        }
        public void RemoveFromAdminTable(User user)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"DELETE FROM [admin] WHERE user_id = @UserId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Use the properties of the User object to add parameters
                        command.Parameters.AddWithValue("@UserId", user.getId());

                        // Execute the query
                        int rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while removing the admin.", ex);
            }
        }
        public void InsertInCustomerTable(User user)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"INSERT INTO [customer] (user_id) VALUES (@UserId);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", user.getId());

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as required
                throw new Exception("An error occurred while inserting the customer.", ex);
            }
        }
        public void RemoveFromCustomerTable(User user)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"DELETE FROM [customer] WHERE user_id = @UserId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", user.getId());

                        int rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as required
                throw new Exception("An error occurred while removing the customer.", ex);
            }
        }
        public void DeleteUser(User user)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Delete the user from the database
                    string query = @"DELETE FROM [user] WHERE user_id = @UserId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameter to prevent SQL injection
                        command.Parameters.AddWithValue("@UserId", user.getId());

                        // Execute the delete query
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("No user found with the specified ID.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as required
                Console.WriteLine($"An error occurred while deleting the user: {ex.Message}");
            }
        }

    }
}
