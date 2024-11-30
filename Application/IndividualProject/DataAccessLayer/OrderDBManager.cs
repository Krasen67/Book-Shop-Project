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
    public class OrderDBManager : IOrderDBManager
    {
        public void InsertOrder(Order order)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Insert into Orders table
                    string query = @"INSERT INTO [order] (user_id, address,dateOfOrder) 
                             VALUES (@userId, @address,@dateOfOrder);
                             SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", order.GetUser().getId());
                        command.Parameters.AddWithValue("@address", order.GetAddress());
                        command.Parameters.AddWithValue("@dateOfOrder", order.GetDateOfOrder());

                        // Execute the insert command and get the new order ID
                        int newOrderId = Convert.ToInt32(command.ExecuteScalar());

                        // Insert each product into the OrderItems table using the quantities from the order

                        List<CartItem>cartItems=order.GetItemsInOrder();

                        foreach(CartItem cartItem in cartItems)
                        {
                            InsertOrderItem(newOrderId,cartItem,connection);
                        }


                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inserting order: {ex.Message}");
            }
        }
        private void InsertOrderItem(int orderId, CartItem cartItem, SqlConnection connection)
        {
            try
            {
                // Insert into OrderItems table
                string query = @"INSERT INTO orderProduct (order_id, product_id, quantity) 
                                 VALUES (@orderId, @productId, @quantity);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.Parameters.AddWithValue("@productId", cartItem.GetProduct().GetId());
                    command.Parameters.AddWithValue("@quantity", cartItem.GetQuantity());

                    command.ExecuteNonQuery(); // Execute the insert command
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (log it, rethrow it, etc.)
                Console.WriteLine($"Error inserting order item: {ex.Message}");
            }
        }
        public List<Order> GetOrdersByUserId(User user)
        {
            List<Order> orders = new List<Order>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Query to get all orders by userId
                    string query = @"SELECT order_id, user_id, address,dateOfOrder
                                     FROM [order]
                                     WHERE user_id = @userId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", user.getId());

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Create a new Order object and add it to the list
                                int orderId = reader.GetInt32(0);
                                string address = reader.GetString(2);
                                DateTime dateOfOrder = reader.GetDateTime(3);


                                // Optionally, you can load ordered products for this order as well
                                List<CartItem> cartItems = GetOrderItems(orderId);

                                Order order = new Order(orderId,user,cartItems ,address,dateOfOrder);


                                orders.Add(order);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving orders: {ex.Message}");
            }

            return orders;
        }
        private List<CartItem> GetOrderItems(int orderId)
        {
            List<CartItem> cartItems = new List<CartItem>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"
                    SELECT 
                        op.product_id, 
                        op.quantity, 
                        p.title, 
                        p.author, 
                        p.description, 
                        p.availability, 
                        p.price, 
                        p.genre, 
                        p.quantity AS productQuantity,
                        p.image
                    FROM 
                        orderProduct op
                    INNER JOIN 
                        product p
                    ON 
                        op.product_id = p.id
                    WHERE 
                        op.order_id = @orderId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", orderId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int productId = reader.GetInt32(0);
                                int quantity = reader.GetInt32(1);
                                string title = reader.GetString(2);
                                string author = reader.GetString(3);
                                string description = reader.GetString(4);
                                string availability = reader.GetString(5);
                                decimal price = reader.GetDecimal(6);
                                string genre = reader.GetString(7);
                                int productQuantity = reader.GetInt32(8);
                                string image=reader.GetString(9);   

                                Product product = new Product(productId, title, author, description, availability, price, genre, quantity,image);
                                CartItem cartItem = new CartItem(product, quantity);
                                cartItems.Add(cartItem);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving order items: {ex.Message}");
            }

            return cartItems;
        }
        //Statistics Methods
        public int GetTotalOrderedBooks()
        {
            string query = @"
            SELECT 
                SUM(op.quantity) AS TotalOrderedBooks
            FROM 
                dbo.orderProduct op
            INNER JOIN 
                dbo.book b ON op.product_id = b.book_id";

            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                var result = command.ExecuteScalar();

                return result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }
        public int GetTotalOrderedAudiobooks()
        {
            string query = @"
            SELECT 
                SUM(op.quantity) AS TotalOrderedAudiobooks
            FROM 
                dbo.orderProduct op
            INNER JOIN 
                dbo.audioBook ab ON op.product_id = ab.audioBook_id";

            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                var result = command.ExecuteScalar();

                return result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
        }
    }
}
