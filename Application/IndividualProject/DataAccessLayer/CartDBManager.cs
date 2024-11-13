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
        public void InsertToCart(int userId, OrderedProducts orderedProducts)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"INSERT INTO cartProduct (user_id, product_id,quantity) VALUES (@UserId, @ProductId,@Quantity);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@ProductId", orderedProducts.GetProduct().GetId());
                        command.Parameters.AddWithValue("@Quantity", orderedProducts.GetQuantity());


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
        public List<OrderedProducts> GetProductsByUserId(int userId)
        {
            List<OrderedProducts> orderedProducts = new List<OrderedProducts>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"
                    SELECT p.id, 
                           p.title, 
                           p.author, 
                           p.description, 
                           p.availability, 
                           p.price, 
                           p.genre, 
                           p.quantity AS product_quantity, 
                           c.quantity AS cart_quantity
                    FROM [dbi529535_soloprj2].[dbo].[product] p
                    INNER JOIN [dbi529535_soloprj2].[dbo].[cartProduct] c 
                        ON p.id = c.product_id
                    WHERE c.user_id = @UserId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Product product = new Product
                                (
                                    reader.GetInt32(0),      // product_id
                                    reader.GetString(1),    // title
                                    reader.GetString(2),         // author
                                    reader.GetString(3),    // description
                                    reader.GetString(4),  // availability
                                    reader.GetDecimal(5),         // price
                                    reader.GetString(6),          // genre
                                    reader.GetInt32(7)         // product_quantity
                                );

                                int cartQuantity = reader.GetInt32(8); // cart_quantity

                                OrderedProducts orderedProduct = new OrderedProducts(product, cartQuantity);
                                orderedProducts.Add(orderedProduct);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving products from the cart.", ex);
            }

            return orderedProducts;
        }
        public void RemoveProductFromCart(int userId, int productId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Query to remove the product from the cart for the specific user
                    string query = @"DELETE FROM cartProduct WHERE user_id = @UserId AND product_id = @ProductId;";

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
        public int GetProductQuantityById(int userId, int productId)
        {
            int quantity = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Query to retrieve the quantity of a specific product for a user
                    string query = @"SELECT quantity FROM cartProduct WHERE user_id = @UserId AND product_id = @ProductId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@ProductId", productId);

                        // Execute the command and read the result
                        var result = command.ExecuteScalar();
                        if (result != null)
                        {
                            quantity = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving the product quantity.", ex);
            }

            return quantity;
        }
        public void AddQuantityToProduct(int userId, OrderedProducts orderedProducts)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Check if the product is already in the cart
                    int currentQuantity = GetProductQuantityById(userId,(int)orderedProducts.GetProduct().GetId());

                    if (currentQuantity > 0)
                    {
                        // If it exists, update the quantity
                        string updateQuery = @"UPDATE cartProduct SET quantity = quantity + @QuantityToAdd WHERE user_id = @UserId AND product_id = @ProductId;";

                        using (SqlCommand command = new SqlCommand(updateQuery, connection))
                        {
                            command.Parameters.AddWithValue("@UserId", userId);
                            command.Parameters.AddWithValue("@ProductId", orderedProducts.GetProduct().GetId());
                            command.Parameters.AddWithValue("@QuantityToAdd", orderedProducts.GetQuantity());

                            // Execute the update command
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // If it doesn't exist, insert it
                        InsertToCart(userId, orderedProducts);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed (logging, rethrowing, etc.)
                throw new Exception("An error occurred while adding quantity to the product.", ex);
            }
        }
        public void DeleteProductFromCart(int userId, int productId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Query to delete the row with the specified user_id and product_id
                    string query = @"DELETE FROM cartProduct WHERE user_id = @UserId AND product_id = @ProductId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@ProductId", productId);

                        // Execute the delete command
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("No product found with the specified user_id and product_id.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (log, rethrow, etc.)
                throw new Exception("An error occurred while deleting the product from the cart.", ex);
            }
        }

    }
}
