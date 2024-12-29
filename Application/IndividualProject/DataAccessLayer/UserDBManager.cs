using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using EntityClassesLayer.Enums;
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
                    string query = @"INSERT INTO [user] (username, email, password,status)
                             VALUES (@username, @Email, @Password,@status);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Use the properties of the User object to add parameters
                        command.Parameters.AddWithValue("@username", user.GetUsername());
                        command.Parameters.AddWithValue("@Email", user.GetEmail());
                        command.Parameters.AddWithValue("@Password", user.GetPassword());
                        command.Parameters.AddWithValue("@status", user.GetStatus());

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
                    string query = @"SELECT user_id,username, email, password,status FROM [user] WHERE username = @username;";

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
                                string status=reader["status"].ToString();

                                user = new User(id, username1,email, password,null,status);
                                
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
                    string query = @"SELECT user_id, username, email, password, address,status 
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
                                string address = reader["address"].ToString();
                                string status= reader["status"].ToString();

                                user = new User(id, username, email, password, address,status);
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
        public List<User> GetAllActiveUsers()
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"SELECT user_id, username, email, password, address, status 
                             FROM [user]
                             WHERE status = @Status;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Status", Status.Active.ToString());

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = int.Parse(reader["user_id"].ToString());
                                string username = reader["username"].ToString();
                                string email = reader["email"].ToString();
                                string password = reader["password"].ToString();
                                string address = reader["address"].ToString();
                                string status = reader["status"].ToString();

                                users.Add(new User(id, username, email, password, address, status));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching active users: {ex.Message}");
            }

            return users;
        }

        public List<User> GetAllInactiveUsers()
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"SELECT user_id, username, email, password, address, status 
                             FROM [user]
                             WHERE status = @Status;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Status", Status.Inactive.ToString());

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = int.Parse(reader["user_id"].ToString());
                                string username = reader["username"].ToString();
                                string email = reader["email"].ToString();
                                string password = reader["password"].ToString();
                                string address = reader["address"].ToString();
                                string status = reader["status"].ToString();

                                users.Add(new User(id, username, email, password, address, status));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching inactive users: {ex.Message}");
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

                    // Update the user's status to inactive
                    string query = @"UPDATE [user] SET status = @Status WHERE user_id = @UserId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@UserId", user.getId());
                        command.Parameters.AddWithValue("@Status", Status.Inactive.ToString());

                        // Execute the update query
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
                Console.WriteLine($"An error occurred while marking the user as inactive: {ex.Message}");
            }
        }

    }
}
