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
    public class BookDBManager : IBookDBManager
    {
        public void InsertBook(int bookID, Book book)
        {
            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();

                string query = @"INSERT INTO book (book_id,pages,cover)
                                VALUES (@bookID,@pages, @cover);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@bookID", bookID);
                    command.Parameters.AddWithValue("@pages", book.GetPages());
                    command.Parameters.AddWithValue("@cover", book.GetCover().ToString());

                    int rowsAffected = command.ExecuteNonQuery();
                }
            }
        }
        public void EditBook(Book book)
        {
            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();

                string query = @"
                            UPDATE product 
                            SET title = @title, 
                                author = @author, 
                                description = @description, 
                                availability = @availability, 
                                price = @price, 
                                genre = @genre, 
                                quantity = @quantity
                            WHERE id = @productID;

                            UPDATE book 
                            SET pages = @pages, 
                                cover = @cover
                            WHERE book_id = @productID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parameters for the product table update
                    command.Parameters.AddWithValue("@productID", book.GetId());
                    command.Parameters.AddWithValue("@title", book.GetTitle());
                    command.Parameters.AddWithValue("@author", book.GetAuthor());
                    command.Parameters.AddWithValue("@description", book.GetDescription());
                    command.Parameters.AddWithValue("@availability", book.GetAvailability().ToString().Trim());
                    command.Parameters.AddWithValue("@price", book.GetPrice());
                    command.Parameters.AddWithValue("@genre", book.GetGenres().ToString());
                    command.Parameters.AddWithValue("@quantity", book.GetQuantity());

                    // Parameters for the book table update
                    command.Parameters.AddWithValue("@pages", book.GetPages());
                    command.Parameters.AddWithValue("@cover", book.GetCover().ToString());

                    // Execute both updates
                    int rowsAffected = command.ExecuteNonQuery();


                }
            }
        }
        public void DeleteBook(int bookID)
        {
            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();

                string query = @"
                    DELETE FROM book 
                    WHERE book_id = @bookID;

                    DELETE FROM product 
                    WHERE id = @bookID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@bookID", bookID);

                    // Execute the delete command
                    int rowsAffected = command.ExecuteNonQuery();
                }
            }
        }
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();

            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();

                string query = @"
            SELECT p.id, p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity,
                   b.pages, b.cover
            FROM product p
            INNER JOIN book b ON p.id = b.book_id;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Reading data from the SQL query
                            int id = reader.GetInt32(0);
                            string title = reader.GetString(1);
                            string author = reader.GetString(2);
                            string description = reader.GetString(3);
                            string availability = reader.GetString(4);
                            decimal price = reader.GetDecimal(5);
                            string genre = reader.GetString(6);
                            int quantity = reader.GetInt32(7);
                            int pages = reader.GetInt32(8);
                            string cover = reader.GetString(9);

                            // Creating a new Book object using the constructor
                            Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity);

                            // Adding the book to the list
                            books.Add(book);
                        }
                    }
                }
            }

            return books;
        }


    }
}

    
