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
            string normalizedAvailability = availabilityString.Trim().Replace("_", " ");

            switch (normalizedAvailability)
            {
                case "In stock":
                    return Availability.In_stock;

                case "Out of stock":
                    return Availability.Out_of_stock;
                //case "In_Stock":
                //    return Availability.In_Stock;
                //case "Out_Of_Stock":
                //    return Availability.Out_Of_Stock;
            }
            return default;
        }

        private Genres DetermineGenre(string genreString)
        {
            string normalizedGenre = genreString.Trim().Replace("_", " ").Replace("-", " "); ;

            switch (normalizedGenre.Trim()) 
            {
                case "Fiction":
                    return Genres.Fiction;

                case "Mystery":
                    return Genres.Mystery;

                case "Romance":
                    return Genres.Romance;

                case "Fantasy":
                    return Genres.Fantasy;

                case "Science Fiction":
                    return Genres.Science_Fiction;

                case "Historical Fiction":
                    return Genres.Historical_Fiction;

                case "Non Fiction":
                    return Genres.Non_Fiction;

                case "Horror":
                    return Genres.Horror;

                case "Biography":
                    return Genres.Biography;

                case "Self Help":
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
        public string GetAvailiabilityAsString()
        {
            string normalizedAvailability = availability.ToString().Trim().Replace("_", " ");

            return normalizedAvailability;
        }
        public decimal GetPrice()
        {
            return Math.Round(price, 2);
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
