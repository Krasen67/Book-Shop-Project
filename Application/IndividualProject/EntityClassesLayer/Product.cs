using EntityClassesLayer.Enums;
using EntityClassesLayer.Exceptions;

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
                default:
                    throw new InvalidPropertiesException("Invalid availability provided.");
            }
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
                default:
                    throw new InvalidPropertiesException("Invalid genre provided.");
            }
        }

        private void CheckTitle(string title)
        {
            if (string.IsNullOrEmpty(title))
            {
                throw new InvalidPropertiesException("Title cant be empty.");
            }
        }
        private void CheckAuthor(string author)
        {
            if (string.IsNullOrEmpty(author))
            {
                throw new InvalidPropertiesException("Author cant be empty.");
            }
        }
        private void CheckDescription(string description)
        {
            if (string.IsNullOrEmpty(description))
            {
                throw new InvalidPropertiesException("Description cant be empty");
            }
        }
        private void CheckAvailability(string available)
        {
            if (string.IsNullOrEmpty(available))
            {
                throw new InvalidPropertiesException("Availiability cant be empty");
            }
        }
        private void CheckPrice(decimal price)
        {
            if(price <= 0)
            {
                throw new InvalidPropertiesException("Price cant be less or equal to 0");
            }
        }
        private void CheckGenre(string genre)
        {
            if (string.IsNullOrEmpty(genre))
            {
                throw new InvalidPropertiesException("Genre cant be empty");
            }
        }
        private void CheckQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new InvalidPropertiesException("Quantity cant be less or equa to 0");
            }
        }

        public virtual void CheckProperties(string title,string author,string description,string availbility,
            decimal price,string genre,int quantity)
        {
            CheckTitle(title);
            CheckAuthor(author);
            CheckDescription(description);
            CheckAvailability(availbility);
            CheckPrice(price);
            CheckGenre(genre);
            CheckQuantity(quantity);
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
