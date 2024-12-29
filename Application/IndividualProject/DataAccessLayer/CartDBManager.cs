using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using EntityClassesLayer.Enums;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class CartDBManager : ICartDBManager
    {
        public void InsertToCart(User user, CartItem cartItems)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"INSERT INTO cartProduct (user_id, product_id,quantity) VALUES (@UserId, @ProductId,@Quantity);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", user.getId());
                        command.Parameters.AddWithValue("@ProductId", cartItems.GetProduct().GetId());
                        command.Parameters.AddWithValue("@Quantity", cartItems.GetQuantity());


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
        public List<CartItem> GetProductsByUserId(int userId)
        {
            List<CartItem> cartItems = new List<CartItem>();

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
                           p.status,
                           p.genre,
                           b.pages,
                           b.cover,
                           AB.narrator,
                           AB.duration,
                           p.quantity AS product_quantity, 
                           c.quantity AS cart_quantity
                    FROM [dbi529535_soloprj2].[dbo].[product] p
                    INNER JOIN [dbi529535_soloprj2].[dbo].[cartProduct] c 
                        ON p.id = c.product_id
                    LEFT JOIN [dbi529535_soloprj2].[dbo].[book] b 
                        ON b.book_id = p.id
                    LEFT JOIN [dbi529535_soloprj2].[dbo].[audioBook] AB 
                        ON AB.audioBook_id = p.id
                    WHERE c.user_id = @UserId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Common product details
                                int id = reader.GetInt32(reader.GetOrdinal("id"));
                                string title = reader.GetString(reader.GetOrdinal("title"));
                                string author = reader.GetString(reader.GetOrdinal("author"));
                                string description = reader.GetString(reader.GetOrdinal("description"));
                                string availability = reader.GetString(reader.GetOrdinal("availability"));
                                decimal price = reader.GetDecimal(reader.GetOrdinal("price"));
                                string genre = reader.GetString(reader.GetOrdinal("genre"));
                                int productQuantity = reader.GetInt32(reader.GetOrdinal("product_quantity"));
                                int cartQuantity = reader.GetInt32(reader.GetOrdinal("cart_quantity"));
                                string status = reader.GetString(reader.GetOrdinal("status"));

                                // Check if it's a Book
                                if (!reader.IsDBNull(reader.GetOrdinal("pages")) && !reader.IsDBNull(reader.GetOrdinal("cover")))
                                {
                                    int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                                    string cover = reader.GetString(reader.GetOrdinal("cover"));

                                    Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, productQuantity,status);
                                    CartItem cartItem = new CartItem(book, cartQuantity);
                                    cartItems.Add(cartItem);
                                }
                                // Check if it's an AudioBook
                                else if (!reader.IsDBNull(reader.GetOrdinal("narrator")) && !reader.IsDBNull(reader.GetOrdinal("duration")))
                                {
                                    string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                                    string durationStr = reader.GetString(reader.GetOrdinal("duration"));
                                    TimeSpan duration = TimeSpan.Parse(durationStr);

                                    AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, productQuantity, status);
                                    CartItem cartItem = new CartItem(audioBook, cartQuantity);
                                    cartItems.Add(cartItem);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving products from the cart.", ex);
            }

            return cartItems;
        }

        private int GetProductQuantityById(int userId, int productId)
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
        public void AddQuantityToProduct(User user, CartItem cartItem)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Check if the product is already in the cart
                    int currentQuantity = GetProductQuantityById(user.getId(),(int)cartItem.GetProduct().GetId());

                    if (currentQuantity > 0)
                    {
                        // If it exists, update the quantity
                        string updateQuery = @"UPDATE cartProduct SET quantity = quantity + @QuantityToAdd WHERE user_id = @UserId AND product_id = @ProductId;";

                        using (SqlCommand command = new SqlCommand(updateQuery, connection))
                        {
                            command.Parameters.AddWithValue("@UserId",user.getId());
                            command.Parameters.AddWithValue("@ProductId", cartItem.GetProduct().GetId());
                            command.Parameters.AddWithValue("@QuantityToAdd", cartItem.GetQuantity());

                            // Execute the update command
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // If it doesn't exist, insert it
                        InsertToCart(user, cartItem);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed (logging, rethrowing, etc.)
                throw new Exception("An error occurred while adding quantity to the product.", ex);
            }
        }
        public void DeleteProductFromCart(User user,Product product)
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
                        command.Parameters.AddWithValue("@UserId", user.getId());
                        command.Parameters.AddWithValue("@ProductId", product.GetId());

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
