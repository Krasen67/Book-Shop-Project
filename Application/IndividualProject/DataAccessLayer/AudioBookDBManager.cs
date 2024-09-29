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
                    command.Parameters.AddWithValue("@availability", audioBook.GetAvailability().ToString());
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
    }
}
