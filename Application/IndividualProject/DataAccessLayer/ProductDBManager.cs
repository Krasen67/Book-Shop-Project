using DataAccessLayer.Interfaces;
using EntityClassesLayer;
using EntityClassesLayer.Enums;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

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

                    // Insert the product details
                    string query = @"INSERT INTO product (title, author, description, availability, price, genre, quantity,image)
                            VALUES (@title, @author, @description, @availability, @price, @genre, @quantity,@image);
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
                        command.Parameters.AddWithValue("@image",product.GetImageFilePath());   

                        int productId = (int)command.ExecuteScalar();

                        // Call specific insert method based on product type
                        if (product is Book book)
                        {
                            InsertBook(productId, book, connection);
                        }
                        else if (product is AudioBook audioBook)
                        {
                            InsertAudioBook(productId, audioBook, connection);
                        }

                        return productId;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception (consider using a logging framework)
                return -1;
            }
        }
        private void InsertBook(int productId, Book book, SqlConnection connection)
        {
            string query = @"INSERT INTO book (book_id, cover, pages)
                      VALUES (@bookID, @bookCover, @pages);";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@bookID", productId);
                command.Parameters.AddWithValue("@bookCover", book.GetCover().ToString()); // Correct parameter name
                command.Parameters.AddWithValue("@pages", book.GetPages()); // Correct parameter name

                command.ExecuteNonQuery(); // Execute the insert command
            }
        }
        private void InsertAudioBook(int productId, AudioBook audioBook, SqlConnection connection)
        {
            string formattedDuration = audioBook.GetDuration().ToString(@"d\.hh\:mm\:ss");

            string query = @"INSERT INTO audioBook (audioBook_id, narrator, duration)
                      VALUES (@audioBookID, @narrator, @duration);";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@audioBookID", productId);
                command.Parameters.AddWithValue("@narrator", audioBook.GetNarrator());
                command.Parameters.AddWithValue("@duration", formattedDuration); // Adjust according to your database design

                command.ExecuteNonQuery(); // Execute the insert command
            }
        }
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection con = new SqlConnection(Helper.CnnVal("Database")))
            {
                string query = @"
                                    SELECT 
                                        p.id,p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity,p.image, 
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
                        string title = reader.GetString(reader.GetOrdinal("title"));
                        string author = reader.GetString(reader.GetOrdinal("author"));
                        string description = reader.GetString(reader.GetOrdinal("description"));
                        string availability = reader.GetString(reader.GetOrdinal("availability"));
                        decimal price = reader.GetDecimal(reader.GetOrdinal("price"));
                        string genre = reader.GetString(reader.GetOrdinal("genre"));
                        int quantity = reader.GetInt32(reader.GetOrdinal("quantity"));
                        string image=reader.GetString(reader.GetOrdinal("image"));



                        if (!reader.IsDBNull(reader.GetOrdinal("pages")) && !reader.IsDBNull(reader.GetOrdinal("cover")))
                        {
                            // Additional fields specific to Book
                            int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                            string cover = reader.GetString(reader.GetOrdinal("cover"));

                            // Create a Book object
                            Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity,image);
                            products.Add(book);
                        }
                        else if (!reader.IsDBNull(reader.GetOrdinal("narrator")) && !reader.IsDBNull(reader.GetOrdinal("duration")))
                        {
                            string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                            string durationStr = reader.GetString(reader.GetOrdinal("Duration"));
                            TimeSpan duration = TimeSpan.ParseExact(durationStr, @"d\.hh\:mm\:ss", null);


                            // Create a Book object
                            AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity,image);
                            products.Add(audioBook);
                        }

                    }
                }
            }
            return products;
        }
        public void EditProduct(Product product)
        {
            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string query = @"UPDATE product 
                                     SET title = @title, author = @author, description = @description, 
                                         availability = @availability, price = @price, genre = @genre, 
                                         quantity = @quantity,image=@image
                                     WHERE id = @productID;";

                    using (SqlCommand command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@productID", product.GetId());
                        command.Parameters.AddWithValue("@title", product.GetTitle());
                        command.Parameters.AddWithValue("@author", product.GetAuthor());
                        command.Parameters.AddWithValue("@description", product.GetDescription());
                        command.Parameters.AddWithValue("@availability", product.GetAvailability().ToString().Trim());
                        command.Parameters.AddWithValue("@price", product.GetPrice());
                        command.Parameters.AddWithValue("@genre", product.GetGenres().ToString());
                        command.Parameters.AddWithValue("@quantity", product.GetQuantity());
                        command.Parameters.AddWithValue("@image", product.GetImageFilePath());


                        command.ExecuteNonQuery();
                    }

                    // Call specific edit method based on product type
                    if (product is Book book)
                    {
                        EditBook(book, connection, transaction);
                    }
                    else if (product is AudioBook audioBook)
                    {
                        EditAudioBook(audioBook, connection, transaction);
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    // Log exception
                }
            }
        }
        private void EditBook(Book book, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"UPDATE book 
                             SET cover = @bookCover, pages = @pages 
                             WHERE book_id = @bookID;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@bookID", book.GetId()); // Assuming you have an ID for the book
                command.Parameters.AddWithValue("@bookCover", book.GetCover().ToString());
                command.Parameters.AddWithValue("@pages", book.GetPages());

                command.ExecuteNonQuery();
            }
        }
        private void EditAudioBook(AudioBook audioBook, SqlConnection connection, SqlTransaction transaction)
        {
            string formattedDuration = audioBook.GetDuration().ToString(@"d\.hh\:mm\:ss");

            string query = @"UPDATE audiobook 
                             SET narrator = @narrator, duration = @duration 
                             WHERE audioBook_id = @audioBookID;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@audioBookID", audioBook.GetId()); // Assuming you have an ID for the audiobook
                command.Parameters.AddWithValue("@narrator", audioBook.GetNarrator());
                command.Parameters.AddWithValue("@duration", formattedDuration); // Adjust according to your database design

                command.ExecuteNonQuery();
            }
        }
        public void DeleteProduct(Product product)
        {
            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string query = @"DELETE FROM product WHERE id = @productID;";

                    if (IsBook((int)product.GetId(), connection, transaction))
                    {
                        DeleteBook((int)product.GetId(), connection, transaction);
                    }
                    else if (IsAudioBook((int)product.GetId(), connection, transaction))
                    {
                        DeleteAudioBook((int)product.GetId(), connection, transaction);
                    }

                    using (SqlCommand command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@productID", product.GetId());
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    // Log exception
                }
            }
        }
        private void DeleteBook(int productId, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"DELETE FROM book WHERE book_id = @bookID;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@bookID", productId);
                command.ExecuteNonQuery();
            }
        }
        private void DeleteAudioBook(int productId, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"DELETE FROM audiobook WHERE audioBook_id = @audioBookID;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@audioBookID", productId);
                command.ExecuteNonQuery();
            }
        }
        private bool IsBook(int productId, SqlConnection connection, SqlTransaction transaction = null)
        {
            string query = @"SELECT COUNT(*) FROM book WHERE book_id = @productID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@productID", productId);
                int count = (int)command.ExecuteScalar();
                return count > 0; // Returns true if the count is greater than 0, false otherwise
            }
        }
        private bool IsAudioBook(int productId, SqlConnection connection, SqlTransaction transaction = null)
        {
            string query = @"SELECT COUNT(*) FROM audiobook WHERE audioBook_id = @productID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@productID", productId);
                int count = (int)command.ExecuteScalar();
                return count > 0; // Returns true if the count is greater than 0, false otherwise
            }
        }
        public List<Product> GetProductByName(string name)
        {
            List<Product> products = new List<Product>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    string query = @"
                SELECT 
                    p.id, p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity,p.image, 
                    b.pages, b.cover, AB.narrator, AB.duration
                FROM product p
                LEFT JOIN book b ON b.book_id = p.id
                LEFT JOIN audiobook AB ON AB.audioBook_id = p.id
                WHERE p.title LIKE @name;";

                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Use wildcards (%) to allow partial matching
                        command.Parameters.AddWithValue("@name", "%" + name + "%");

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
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
                                string imagePath = reader.GetString(reader.GetOrdinal("image"));

                                if (!reader.IsDBNull(reader.GetOrdinal("pages")) && !reader.IsDBNull(reader.GetOrdinal("cover")))
                                {
                                    // Book-specific fields
                                    int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                                    string cover = reader.GetString(reader.GetOrdinal("cover"));

                                    // Create a Book object and add to the list
                                    Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity,imagePath);
                                    products.Add(book);
                                }
                                else if (!reader.IsDBNull(reader.GetOrdinal("narrator")) && !reader.IsDBNull(reader.GetOrdinal("duration")))
                                {
                                    // AudioBook-specific fields
                                    string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                                    string durationStr = reader.GetString(reader.GetOrdinal("duration"));
                                    TimeSpan duration = TimeSpan.ParseExact(durationStr, @"d\.hh\:mm\:ss", null);
                                    // Create an AudioBook object and add to the list
                                    AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity,imagePath);
                                    products.Add(audioBook);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception (optional logging)
                // You might log ex.Message or other details as needed
            }

            return products;
        }
        public List<Product> GetAllBooks()
        {
            List<Product> books = new List<Product>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    string query = @"
                                    SELECT 
                                        p.id, p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity,p.image, 
                                        b.pages, b.cover
                                    FROM product p
                                    LEFT JOIN book b ON b.book_id = p.id
                                    WHERE b.book_id IS NOT NULL;";

                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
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
                                string image = reader.GetString(reader.GetOrdinal("image"));
                                int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                                string cover = reader.GetString(reader.GetOrdinal("cover"));

                                // Create a Book object and add it to the list
                                Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity,image);
                                books.Add(book);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception (optional logging)
            }

            return books;
        }
        public List<Product> GetAllAudioBooks()
        {
            List<Product> audioBooks = new List<Product>();

            try
            {
                using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
                {
                    string query = @"
                                    SELECT 
                                        p.id, p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity,p.image, 
                                        AB.narrator, AB.duration
                                    FROM product p
                                    LEFT JOIN audiobook AB ON AB.audioBook_id = p.id
                                    WHERE AB.audioBook_id IS NOT NULL;";

                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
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
                                string image = reader.GetString(reader.GetOrdinal("image"));
                                string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                                string durationStr = reader.GetString(reader.GetOrdinal("duration"));
                                TimeSpan duration = TimeSpan.ParseExact(durationStr, @"d\.hh\:mm\:ss", null);

                                // Create an AudioBook object and add it to the list
                                AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity, image);
                                audioBooks.Add(audioBook);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception (optional logging)
            }

            return audioBooks;
        }
        public Product GetProductById(int productId)
        {
            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Product product = null;

                    // Retrieve product details
                    string query = @"SELECT id,title, author, description, availability, price, genre, quantity,image 
                             FROM product 
                             WHERE id = @productId;";

                    using (SqlCommand command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@productId", productId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                product = new Product
                                (
                                    Convert.ToInt32(reader["id"]),
                                    reader["title"].ToString(),
                                    reader["author"].ToString(),
                                    reader["description"].ToString(),
                                    reader["availability"].ToString(),
                                    Convert.ToDecimal(reader["price"]),
                                    reader["genre"].ToString(),
                                    Convert.ToInt32(reader["quantity"]),
                                    Convert.ToString(reader["image"])
                                );
                            }
                        }
                    }

                    // Retrieve additional details based on product type
                    if (IsBook(productId, connection, transaction))
                    {
                        product = GetBookById(productId, product, connection, transaction);
                    }
                    else if (IsAudioBook(productId, connection, transaction))
                    {
                        product = GetAudioBookById(productId, product, connection, transaction);
                    }

                    // Commit the transaction
                    transaction.Commit();
                    return product;
                }
                catch (Exception ex)
                {
                    // Rollback the transaction in case of error
                    transaction.Rollback();
                    // Log the exception (consider using a logging framework)
                    return null; // or throw a custom exception
                }
            }
        }
        private Product GetBookById(int productId, Product product, SqlConnection connection, SqlTransaction transaction)
        {
            Book book = null;

            string query = @"SELECT cover, pages FROM book WHERE book_id = @productId;";
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@productId", productId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        book = new Book
                        (

                            Convert.ToInt32(reader["pages"]),
                            reader["cover"].ToString(),
                            productId,
                            product.GetTitle(),
                            product.GetAuthor(),
                            product.GetDescription(),
                            product.GetAvailability().ToString(),
                            product.GetPrice(),
                            product.GetGenres().ToString(),
                            product.GetQuantity(),
                            product.GetImageFilePath()

                        );
                    }
                }
            }

            return book; // Return the book object with the additional details
        }
        private Product GetAudioBookById(int productId, Product product, SqlConnection connection, SqlTransaction transaction)
        {
            AudioBook audioBook = null;

            string query = @"SELECT narrator, duration FROM audioBook WHERE audioBook_id = @productId;";
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@productId", productId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        audioBook = new AudioBook
                        (
                            reader["narrator"].ToString(),
                            TimeSpan.Parse(reader["duration"].ToString()), productId,
                            product.GetTitle(),
                            product.GetAuthor(),
                            product.GetDescription(),
                            product.GetAvailability().ToString(),
                            product.GetPrice(),
                            product.GetGenres().ToString(),
                            product.GetQuantity(),
                            product.GetImageFilePath()

                        );
                    }
                }
            }

            return audioBook; // Return the audioBook object with the additional details
        }
        public List<Product> GetProductsByGenre(string genre)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection con = new SqlConnection(Helper.CnnVal("Database")))
            {
                string query = @"
                SELECT 
                    p.id, p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity,p.image,
                    b.pages, b.cover, AB.narrator, AB.duration
                FROM product p
                LEFT JOIN book b ON b.book_id = p.id
                LEFT JOIN audioBook AB ON AB.AudioBook_id = p.id
                WHERE p.genre = @genre;";

                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@genre", genre);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int id = reader.GetInt32(reader.GetOrdinal("id"));
                        string title = reader.GetString(reader.GetOrdinal("title"));
                        string author = reader.GetString(reader.GetOrdinal("author"));
                        string description = reader.GetString(reader.GetOrdinal("description"));
                        string availability = reader.GetString(reader.GetOrdinal("availability"));
                        decimal price = reader.GetDecimal(reader.GetOrdinal("price"));
                        int quantity = reader.GetInt32(reader.GetOrdinal("quantity"));
                        string image = reader.GetString(reader.GetOrdinal("image"));

                        // Check if the record is for a Book (it has `pages` and `cover`)
                        if (!reader.IsDBNull(reader.GetOrdinal("pages")) && !reader.IsDBNull(reader.GetOrdinal("cover")))
                        {
                            int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                            string cover = reader.GetString(reader.GetOrdinal("cover"));

                            Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity,image);
                            products.Add(book);
                        }
                        // Check if the record is for an AudioBook (it has `narrator` and `duration`)
                        else if (!reader.IsDBNull(reader.GetOrdinal("narrator")) && !reader.IsDBNull(reader.GetOrdinal("duration")))
                        {
                            string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                            string durationStr = reader.GetString(reader.GetOrdinal("duration"));
                            TimeSpan duration = TimeSpan.ParseExact(durationStr, @"d\.hh\:mm\:ss", null);

                            AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity,image);
                            products.Add(audioBook);
                        }
                        else
                        {
                            // If neither Book nor AudioBook, create a generic Product
                            Product product = new Product(id, title, author, description, availability, price, genre, quantity);
                            products.Add(product);
                        }
                    }
                }
            }
            return products;
        }
        public List<Product> GetTop5PopularBooks()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection con = new SqlConnection(Helper.CnnVal("Database")))
            {
                string query = @"
            SELECT TOP 5 
                p.id, p.title, p.author, p.description, p.availability, 
                p.price, p.genre, p.quantity,p.image, 
                COUNT(DISTINCT o.user_id) AS unique_users, 
                b.pages, b.cover
            FROM product p
            INNER JOIN orderProduct op ON p.id = op.product_id
            INNER JOIN [order] o ON op.order_id = o.order_id
            INNER JOIN book b ON b.book_id = p.id
            GROUP BY p.id, p.title, p.author, p.description, 
                     p.availability, p.price, p.genre, p.quantity,p.image, 
                     b.pages, b.cover
            ORDER BY unique_users DESC;";

                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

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
                        string image = reader.GetString(reader.GetOrdinal("image"));
                        int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                        string cover = reader.GetString(reader.GetOrdinal("cover"));

                        Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity,image);
                        products.Add(book);
                    }
                }
            }
            return products;
        }
        public List<Product> GetTop5PopularAudioBooks()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection con = new SqlConnection(Helper.CnnVal("Database")))
            {
                string query = @"
                    SELECT TOP 5 
                    p.id, p.title, p.author, p.description, p.availability, 
                    p.price, p.genre, p.quantity, p.image, 
                    COUNT(DISTINCT o.user_id) AS unique_users, 
                    AB.narrator, AB.duration
                FROM product p
                INNER JOIN orderProduct op ON p.id = op.product_id
                INNER JOIN [order] o ON op.order_id = o.order_id
                INNER JOIN audioBook AB ON AB.audioBook_id = p.id
                GROUP BY p.id, p.title, p.author, p.description, 
                         p.availability, p.price, p.genre, p.quantity, 
                         p.image, AB.narrator, AB.duration
                ORDER BY unique_users DESC;";

                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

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
                        string image = reader.GetString(reader.GetOrdinal("image"));
                        string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                        string durationStr = reader.GetString(reader.GetOrdinal("duration"));
                        TimeSpan duration = TimeSpan.ParseExact(durationStr, @"d\.hh\:mm\:ss", null);

                        AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity,image);
                        products.Add(audioBook);
                    }
                }
            }
            return products;
        }
        //Statistics
        public Dictionary<Product, int> GetTop5PopularBooksAndSoldCount()
        {
            Dictionary<Product, int> bookSales = new Dictionary<Product, int>();

            using (SqlConnection con = new SqlConnection(Helper.CnnVal("Database")))
            {
                string query = @"
            SELECT p.id, p.title, p.author, p.description, p.availability, 
                   p.price, p.genre, p.quantity, 
                   SUM(op.quantity) AS total_sold,
                   b.pages, b.cover
            FROM product p
            INNER JOIN orderProduct op ON p.id = op.product_id
            INNER JOIN book b ON b.book_id = p.id
            GROUP BY p.id, p.title, p.author, p.description, 
                     p.availability, p.price, p.genre, p.quantity, 
                     b.pages, b.cover
            ORDER BY total_sold DESC
            OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY;";

                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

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
                        int totalSold = reader.GetInt32(reader.GetOrdinal("total_sold"));
                        int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                        string cover = reader.GetString(reader.GetOrdinal("cover"));

                        Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity);
                        bookSales.Add(book, totalSold);
                    }
                }
            }

            return bookSales;
        }
        public Dictionary<Product, int> GetTop5PopularAudioBooksAndSoldCount()
        {
            Dictionary<Product, int> audioBookSales = new Dictionary<Product, int>();

            using (SqlConnection con = new SqlConnection(Helper.CnnVal("Database")))
            {
                string query = @"
                SELECT p.id, p.title, p.author, p.description, p.availability, 
                       p.price, p.genre, p.quantity, 
                       SUM(op.quantity) AS total_sold,
                       AB.narrator, AB.duration
                FROM product p
                INNER JOIN orderProduct op ON p.id = op.product_id
                INNER JOIN audioBook AB ON AB.audioBook_id = p.id
                GROUP BY p.id, p.title, p.author, p.description, 
                         p.availability, p.price, p.genre, p.quantity, 
                         AB.narrator, AB.duration
                ORDER BY total_sold DESC
                OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY;";

                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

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
                        int totalSold = reader.GetInt32(reader.GetOrdinal("total_sold"));
                        string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                        string durationStr = reader.GetString(reader.GetOrdinal("duration"));
                        TimeSpan duration = TimeSpan.ParseExact(durationStr, @"d\.hh\:mm\:ss", null);

                        AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity);
                        audioBookSales.Add(audioBook, totalSold);
                    }
                }
            }

            return audioBookSales;
        }
        public List<Product> GetProductsWithPagination(int pageNumber, int pageSize)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection con = new SqlConnection(Helper.CnnVal("Database")))
            {
                string query = @"
            SELECT 
                p.id, p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity, p.image, 
                b.pages, b.cover, AB.narrator, AB.duration
            FROM product p
            LEFT JOIN book b ON b.book_id = p.id
            LEFT JOIN audioBook AB ON AB.AudioBook_id = p.id
            ORDER BY p.id
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

                con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Calculate the offset
                    int offset = (pageNumber - 1) * pageSize;

                    // Add parameters to the query
                    cmd.Parameters.AddWithValue("@Offset", offset);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    SqlDataReader reader = cmd.ExecuteReader();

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
                        string image = reader.GetString(reader.GetOrdinal("image"));

                        if (!reader.IsDBNull(reader.GetOrdinal("pages")) && !reader.IsDBNull(reader.GetOrdinal("cover")))
                        {
                            // Additional fields specific to Book
                            int pages = reader.GetInt32(reader.GetOrdinal("pages"));
                            string cover = reader.GetString(reader.GetOrdinal("cover"));

                            // Create a Book object
                            Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity, image);
                            products.Add(book);
                        }
                        else if (!reader.IsDBNull(reader.GetOrdinal("narrator")) && !reader.IsDBNull(reader.GetOrdinal("duration")))
                        {
                            string narrator = reader.GetString(reader.GetOrdinal("narrator"));
                            string durationStr = reader.GetString(reader.GetOrdinal("Duration"));
                            TimeSpan duration = TimeSpan.ParseExact(durationStr, @"d\.hh\:mm\:ss", null);

                            // Create an AudioBook object
                            AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity, image);
                            products.Add(audioBook);
                        }
                    }
                }
            }

            return products;
        }


    }
}
