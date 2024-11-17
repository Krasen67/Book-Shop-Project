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
                    string query = @"INSERT INTO [order] (user_id, address) 
                             VALUES (@userId, @address);
                             SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", order.GetUserId());
                        command.Parameters.AddWithValue("@address", order.GetAddress());

                        // Execute the insert command and get the new order ID
                        int newOrderId = Convert.ToInt32(command.ExecuteScalar());

                        // Insert each product into the OrderItems table using the quantities from the order

                        List<OrderedProducts>orderItems=order.GetOrderedProducts();

                        foreach(OrderedProducts orderedProducts in orderItems)
                        {
                            InsertOrderItem(newOrderId,orderedProducts,connection);
                        }


                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inserting order: {ex.Message}");
            }
        }
        private void InsertOrderItem(int orderId, OrderedProducts orderedProducts, SqlConnection connection)
        {
            try
            {
                // Insert into OrderItems table
                string query = @"INSERT INTO orderProduct (order_id, product_id, quantity) 
                                 VALUES (@orderId, @productId, @quantity);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.Parameters.AddWithValue("@productId", orderedProducts.GetProduct().GetId());
                    command.Parameters.AddWithValue("@quantity", orderedProducts.GetQuantity());

                    command.ExecuteNonQuery(); // Execute the insert command
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (log it, rethrow it, etc.)
                Console.WriteLine($"Error inserting order item: {ex.Message}");
            }
        }
        public List<Order> GetOrdersByUserId(int userId)
        {
            List<Order> orders = new List<Order>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    // Query to get all orders by userId
                    string query = @"SELECT order_id, user_id, address
                                     FROM [order]
                                     WHERE user_id = @userId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Create a new Order object and add it to the list
                                int orderId = reader.GetInt32(0);
                                string address = reader.GetString(2);


                                // Optionally, you can load ordered products for this order as well
                                List<OrderedProducts> orderedProducts = GetOrderItems(orderId);

                                Order order = new Order(userId,orderedProducts ,address);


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
        private List<OrderedProducts> GetOrderItems(int orderId)
        {
            List<OrderedProducts> orderItems = new List<OrderedProducts>();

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
                        p.quantity AS productQuantity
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

                                Product product = new Product(productId, title, author, description, availability, price, genre, quantity);
                                OrderedProducts orderedProduct = new OrderedProducts(product, quantity);
                                orderItems.Add(orderedProduct);

                                //if (!reader.IsDBNull(reader.GetOrdinal("pages")) && !reader.IsDBNull(reader.GetOrdinal("cover")))
                                //{
                                //    int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                                //    string cover = reader.GetString(reader.GetOrdinal("cover"));

                                //    Book book = new Book(pages, cover, productId, title, author, description, availability, price, genre, quantity);
                                //    OrderedProducts orderedProduct = new OrderedProducts(book, quantity);
                                //    orderItems.Add(orderedProduct);

                                //}
                                //else if (!reader.IsDBNull(reader.GetOrdinal("narrator")) && !reader.IsDBNull(reader.GetOrdinal("duration")))
                                //{
                                //    string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                                //    string durationStr = reader.GetString(reader.GetOrdinal("duration"));
                                //    TimeSpan duration = TimeSpan.ParseExact(durationStr, @"d\.hh\:mm\:ss", null);


                                //    AudioBook audioBook = new AudioBook(narrator, duration, productId, title, author, description, availability, price, genre, quantity);
                                //    OrderedProducts orderedProduct = new OrderedProducts(audioBook, quantity);
                                //    orderItems.Add(orderedProduct);
                                //}
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving order items: {ex.Message}");
            }

            return orderItems;
        }
    }
}
