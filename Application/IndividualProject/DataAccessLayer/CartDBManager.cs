using DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class CartDBManager : ICartDBManager
    {
        public void InsertToCart(int userId, int productId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Insert the user_id and product_id into the cart table
                    string query = @"INSERT INTO cart (user_id, product_id) VALUES (@UserId, @ProductId);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@ProductId", productId);

                        // Execute the command
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed (logging, rethrowing, etc.)
                throw new Exception("An error occurred while inserting to the cart.", ex);
            }
        }
    }
}
