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

    }
}
