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
                                        b.pages, b.cover,AB.narrator,AB.duration
                                    FROM product p
                                    LEFT JOIN book b ON b.book_id = p.id
                                    LEFT JOIN audioBook AB ON AB.AudioBook_id=p.id;";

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

                            

                            if (!reader.IsDBNull(reader.GetOrdinal("pages")) && !reader.IsDBNull(reader.GetOrdinal("cover")))
                            {
                                // Additional fields specific to Book
                                int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                                string cover = reader.GetString(reader.GetOrdinal("cover"));

                                // Create a Book object
                                Book book = new Book(pages,cover,id,title,author,description,availability,price,genre,quantity);
                                products.Add(book);
                            }else if (!reader.IsDBNull(reader.GetOrdinal("narrator")) && !reader.IsDBNull(reader.GetOrdinal("duration")))
                            {
                                string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                                TimeSpan duration = reader.GetTimeSpan(reader.GetOrdinal("duration"));

                                // Create a Book object
                                AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity);
                                products.Add(audioBook);
                            }
                           
                        }
                    }
                }
            return products;
        }
        public List<Product> GetProductsByName(string name)
        {
            List<Product> products = new List<Product>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    string query = @"
                            SELECT 
                                p.id, p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity, 
                                b.pages, b.cover, AB.narrator, AB.duration
                            FROM product p
                            LEFT JOIN book b ON b.book_id = p.id
                            LEFT JOIN audioBook AB ON AB.AudioBook_id = p.id
                            WHERE p.title LIKE @name;";

                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Use wildcards (%) to allow partial matching
                        command.Parameters.AddWithValue("@name", "%" + name + "%");

                        SqlDataReader reader = command.ExecuteReader();

                        while (reader.Read())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("id"));
                            string title = reader.GetString(reader.GetOrdinal("title"));
                            string author = reader.GetString(reader.GetOrdinal("author"));
                            string description = reader.GetString(reader.GetOrdinal("description"));
                            string availability = reader.GetString(reader.GetOrdinal("availability"));
                            decimal price = reader.GetDecimal(reader.GetOrdinal("price"));
                            string genre = reader.GetString(reader.GetOrdinal("genre"));
                            int quantity = reader.GetInt32(reader.GetOrdinal("quantity"));

                            if (!reader.IsDBNull(reader.GetOrdinal("pages")) && !reader.IsDBNull(reader.GetOrdinal("cover")))
                            {
                                // Book-specific fields
                                int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                                string cover = reader.GetString(reader.GetOrdinal("cover"));

                                // Create a Book object and add to the list
                                Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity);
                                products.Add(book);
                            }
                            else if (!reader.IsDBNull(reader.GetOrdinal("narrator")) && !reader.IsDBNull(reader.GetOrdinal("duration")))
                            {
                                // AudioBook-specific fields
                                string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                                TimeSpan duration = reader.GetTimeSpan(reader.GetOrdinal("duration"));

                                // Create an AudioBook object and add to the list
                                AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity);
                                products.Add(audioBook);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception (optional logging)
            }

            return products;
        }



    }
}
