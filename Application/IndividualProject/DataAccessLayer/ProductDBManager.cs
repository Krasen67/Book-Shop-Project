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
    public class ProductDBManager : IProductDBManager
    {

        public int InsertProduct(Product product)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    connection.Open();

                    string query = @"INSERT INTO product (title, author, description, availability, price, genre, quantity)
                                    VALUES (@title, @author, @description, @availability, @price, @genre, @quantity);
                                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@title", product.GetTitle());
                        command.Parameters.AddWithValue("@author", product.GetAuthor());
                        command.Parameters.AddWithValue("@description", product.GetDescription());
                        command.Parameters.AddWithValue("@availability", product.GetAvailability().ToString());
                        command.Parameters.AddWithValue("@price", product.GetPrice());
                        command.Parameters.AddWithValue("@genre", product.GetGenres().ToString());
                        command.Parameters.AddWithValue("@quantity", product.GetQuantity());

                        return (int)command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                return -1; 
            }
        }
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

                using (SqlConnection con = new SqlConnection(Helper.CnnVal("Database")))
                {
                    string query = @"
                                    SELECT 
                                        p.id,p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity, 
                                        b.pages, b.cover 
                                    FROM product p
                                    LEFT JOIN book b ON b.book_id = p.id;";

                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("id")); 
                            string title=reader.GetString(reader.GetOrdinal("title"));
                            string author = reader.GetString(reader.GetOrdinal("author"));
                            string description = reader.GetString(reader.GetOrdinal("description"));
                            string availability = reader.GetString(reader.GetOrdinal("availability"));
                            decimal price = reader.GetDecimal(reader.GetOrdinal("price"));
                            string genre = reader.GetString(reader.GetOrdinal("genre"));
                            int quantity = reader.GetInt32(reader.GetOrdinal("quantity"));

                            // Check if this row represents a Book (by checking if 'pages' and 'cover' are not NULL)
                            bool isBook = !reader.IsDBNull(reader.GetOrdinal("pages")) && !reader.IsDBNull(reader.GetOrdinal("cover"));

                            if (isBook)
                            {
                                // Additional fields specific to Book
                                int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                                string cover = reader.GetString(reader.GetOrdinal("cover"));

                                // Create a Book object
                                Book book = new Book(pages,cover,id,title,author,description,availability,price,genre,quantity);
                                products.Add(book);
                            }
                            //else
                            //{
                            //    // Create a Product object
                            //    Product product = new Product(title, author, description, availability, price, genre, quantity);
                            //    products.Add(product);
                            //}
                        }
                    }
                }
            return products;
        }

    }
}
