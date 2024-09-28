using EntityClassesLayer.Enums;

namespace EntityClassesLayer
{
    public class Product
    {
        private int? id;
        private string title;
        private string author;
        private string description;
        private Availability availability;
        private decimal price;
        private Genres genre;
        private int quantity;

        public Product(int? id,string title, string author, string description, string availbilty, decimal price, string genre, int quantity)
        {
            this.id = id;
            this.title = title;
            this.author = author;
            this.description = description;
            this.availability=DetermineAvailability(availbilty);
            this.price = price;
            this.genre=DetermineGenre(genre);
            this.quantity = quantity;
        }
        private Availability DetermineAvailability(string availabilityString)
        {
            switch (availabilityString)  // Use the input string for the switch statement
            {
                case "In Stock":
                    return Availability.In_Stock;

                case "Out of Stock":
                    return Availability.Out_Of_Stock;
            }
            return default;
        }

        private Genres DetermineGenre(string genreString)
        {
            switch (genreString) 
            {
                case "Fiction":
                    return Genres.Fiction;

                case "Mystery":
                    return Genres.Mystery;

                case "Romance":
                    return Genres.Romance;

                case "Fantasy":
                    return Genres.Fantasy;

                case "Science-Fiction":
                    return Genres.Science_Fiction;

                case "Historical-Fiction":
                    return Genres.Historical_Fiction;

                case "Non-Fiction":
                    return Genres.Non_Fiction;

                case "Horror":
                    return Genres.Horror;

                case "Biography":
                    return Genres.Biography;

                case "Self-Help":
                    return Genres.Self_Help;
            }
            return default;
        }

        public int? GetId() 
        { 
            return id; 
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
        public Availability GetAvailability()
        {
            return availability;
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
