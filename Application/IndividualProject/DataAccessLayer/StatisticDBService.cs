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
    public class StatisticDBService : IStatisticService
    {
        public Dictionary<Product, int> GetTop5PopularBooksAndSoldCount()
        {
            Dictionary<Product, int> bookSales = new Dictionary<Product, int>();

            using (SqlConnection con = new SqlConnection(Helper.CnnVal("Database")))
            {
                string query = @"
            SELECT p.id, p.title, p.author, p.description, p.availability, 
                   p.price, p.genre, p.quantity,p.status, 
                   SUM(op.quantity) AS total_sold,
                   b.pages, b.cover
            FROM product p
            INNER JOIN orderProduct op ON p.id = op.product_id
            INNER JOIN book b ON b.book_id = p.id
            GROUP BY p.id, p.title, p.author, p.description, 
                     p.availability, p.price, p.genre, p.quantity,p.status, 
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
                        string status = reader.GetString(reader.GetOrdinal("status"));

                        Book book = new Book(pages, cover, id, title, author, description, availability, price, genre, quantity, status);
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
                       p.price, p.genre, p.quantity,p.status, 
                       SUM(op.quantity) AS total_sold,
                       AB.narrator, AB.duration
                FROM product p
                INNER JOIN orderProduct op ON p.id = op.product_id
                INNER JOIN audioBook AB ON AB.audioBook_id = p.id
                GROUP BY p.id, p.title, p.author, p.description, 
                         p.availability, p.price, p.genre, p.quantity,p.status, 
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
                        string status = reader.GetString(reader.GetOrdinal("status"));

                        AudioBook audioBook = new AudioBook(narrator, duration, id, title, author, description, availability, price, genre, quantity, status);
                        audioBookSales.Add(audioBook, totalSold);
                    }
                }
            }

            return audioBookSales;
        }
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
