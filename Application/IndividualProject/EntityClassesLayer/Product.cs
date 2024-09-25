using EntityClassesLayer.Enums;

namespace EntityClassesLayer
{
    public class Product
    {
        private string title;
        private string author;
        private string description;
        private Availabilty availbilty;
        private decimal price;
        private Genres genre;
        private int quantity;

        public Product(string title, string author, string description, Availabilty availbilty, decimal price, Genres genre, int quantity)
        {
            this.title = title;
            this.author = author;
            this.description = description;
            this.availbilty = availbilty;
            this.price = price;
            this.genre = genre;
            this.quantity = quantity;
        }

        public string GetTitle()
        {
            return title;
        }
        public string GetAuthor()
        {
            return author;
        }
        public string GetDescription()
        {
            return description;
        }
        public Availabilty GetAvailability()
        {
            return availbilty;
        }
        public decimal GetPrice()
        {
            return price;
        }
        public Genres GetGenres()
        {
            return genre;
        }
        public int GetQuantity()
        {
            return quantity;
        }


    }
}
