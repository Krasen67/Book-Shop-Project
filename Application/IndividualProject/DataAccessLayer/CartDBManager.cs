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
        public List<int> GetProductsByUserId(int userId)
        {
            List<int> productIds = new List<int>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Query to retrieve product_ids by user_id from the cart table
                    string query = @"SELECT product_id FROM cart WHERE user_id = @UserId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Assuming product_id is an integer
                                productIds.Add(reader.GetInt32(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed (logging, rethrowing, etc.)
                throw new Exception("An error occurred while retrieving products from the cart.", ex);
            }

            return productIds;
        }
        public void RemoveProductFromCart(int userId, int productId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Query to remove the product from the cart for the specific user
                    string query = @"DELETE FROM cart WHERE user_id = @UserId AND product_id = @ProductId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@ProductId", productId);

                        // Execute the delete command
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed (logging, rethrowing, etc.)
                throw new Exception("An error occurred while removing the product from the cart.", ex);
            }
        }
    }
}
