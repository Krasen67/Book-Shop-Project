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
    }
}
