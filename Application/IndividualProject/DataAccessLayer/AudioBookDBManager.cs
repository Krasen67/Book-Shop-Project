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
    public class AudioBookDBManager : IAudioBookDBManager
    {
        public void InsertAudioBook(int audioBookID, AudioBook audioBook)
        {
            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();

                string query = @"INSERT INTO audioBook (audioBook_id,narrator,duration)
                                VALUES (@audioBook_id,@narrator, @duration);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@audioBook_id", audioBookID);
                    command.Parameters.AddWithValue("@narrator", audioBook.GetNarrator());
                    command.Parameters.AddWithValue("@duration", audioBook.GetDuration());

                    int rowsAffected = command.ExecuteNonQuery();
                }
            }
        }
        public void EditAudioBook(AudioBook audioBook)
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

                    UPDATE audioBook 
                    SET narrator = @narrator, 
                        duration = @duration
                    WHERE audioBook_id = @productID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Parameters for the product table update
                    command.Parameters.AddWithValue("@productID", audioBook.GetId());
                    command.Parameters.AddWithValue("@title", audioBook.GetTitle());
                    command.Parameters.AddWithValue("@author", audioBook.GetAuthor());
                    command.Parameters.AddWithValue("@description", audioBook.GetDescription());
                    command.Parameters.AddWithValue("@availability", audioBook.GetAvailiabilityAsString());
                    command.Parameters.AddWithValue("@price", audioBook.GetPrice());
                    command.Parameters.AddWithValue("@genre", audioBook.GetGenres().ToString());
                    command.Parameters.AddWithValue("@quantity", audioBook.GetQuantity());

                    // Parameters for the audioBook table update
                    command.Parameters.AddWithValue("@narrator", audioBook.GetNarrator());
                    command.Parameters.AddWithValue("@duration", audioBook.GetDuration());

                    // Execute both updates
                    int rowsAffected = command.ExecuteNonQuery();


                }
            }
        }
        public void DeleteAudioBook(int audioBookID)
        {
            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();

                // You may want to use a transaction here to ensure both deletes succeed
                string query = @"
                    DELETE FROM audioBook 
                    WHERE audioBook_id = @audioBookID;

                    DELETE FROM product 
                    WHERE id = @audioBookID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@audioBookID", audioBookID);

                    // Execute the delete command
                    int rowsAffected = command.ExecuteNonQuery();

                }
            }

        }
        public List<AudioBook> GetAllAudioBooks()
        {
            List<AudioBook> audioBooks = new List<AudioBook>();

            using (SqlConnection connection = new SqlConnection(Helper.CnnVal("Database")))
            {
                connection.Open();

                string query = @"
            SELECT p.id, p.title, p.author, p.description, p.availability, p.price, p.genre, p.quantity,
                   a.narrator, a.duration
            FROM product p
            INNER JOIN audioBook a ON p.id = a.audioBook_id;";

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
                            string narrator = reader.GetString(8);
                            TimeSpan duration = reader.GetTimeSpan(9);

                            // Creating a new AudioBook object using the constructor
                            AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity);

                            // Adding the audiobook to the list
                            audioBooks.Add(audioBook);
                        }
                    }
                }
            }

            return audioBooks;
        }

    }
}
