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
        private string imageFilePath;
        private Status status;


        public Product(int? id,string title, string author, string description, string availbilty, decimal price, string genre, int quantity,string status)
        {
            this.id = id;
            this.title = title;
            this.author = author;
            this.description = description;
            this.availability=DetermineAvailability(availbilty);
            this.price = price;
            this.genre=DetermineGenre(genre);
            this.quantity = quantity;
            this.status = DetermineStatus(status);
        }

        public Product(int? id, string title, string author, string description, string availbilty, decimal price, string genre, int quantity, string imageFilePath,string status)
        {
            this.id = id;
            this.title = title;
            this.author = author;
            this.description = description;
            this.availability = DetermineAvailability(availbilty);
            this.price = price;
            this.genre = DetermineGenre(genre);
            this.quantity = quantity;
            this.imageFilePath = imageFilePath;
            this.status = DetermineStatus(status);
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
                case "Mystery":
                    return Genres.Mystery;

                case "Romance":
                    return Genres.Romance;

                case "Fantasy":
                    return Genres.Fantasy;
                case "Horror":
                    return Genres.Horror;

                case "Biography":
                    return Genres.Biography;

                case "Adventure":
                    return Genres.Adventure;
                default:
                    throw new InvalidPropertiesException("Invalid genre provided.");
            }
        }
        private Status DetermineStatus(string status)
        {
            string normalizedStatus = status.Trim().Replace("_", " ");

            switch (normalizedStatus)
            {
                case "Active":
                    return Status.Active;

                case "Inactive":
                    return Status.Inactive;
                default:
                    throw new InvalidPropertiesException("Invalid status provided.");
            }
        }
        public virtual void CheckProperties(string title,string author,string description,string availbility,
            decimal price,string genre,int quantity)
        {
            if (string.IsNullOrEmpty(title))
            {
                throw new InvalidPropertiesException("Title cant be empty.");
            }
            if (string.IsNullOrEmpty(author))
            {
                throw new InvalidPropertiesException("Author cant be empty.");
            }
            if (string.IsNullOrEmpty(description))
            {
                throw new InvalidPropertiesException("Description cant be empty");
            }
            if (string.IsNullOrEmpty(availbility))
            {
                throw new InvalidPropertiesException("Availiability cant be empty");
            }
            if (price <= 0)
            {
                throw new InvalidPropertiesException("Price cant be less or equal to 0");
            }
            if (string.IsNullOrEmpty(genre))
            {
                throw new InvalidPropertiesException("Genre cant be empty");
            }
            if (quantity <= 0)
            {
                throw new InvalidPropertiesException("Quantity cant be less or equal to 0");
            }
            else if (string.IsNullOrEmpty(quantity.ToString()))
            {
                throw new InvalidPropertiesException("Quantity cant be empty");
            }
        }

        public override int GetHashCode()
        {
            if (id.HasValue)
                return id.Value;
            return -1;
        }
        public override bool Equals(object obj)
        {
            return obj is Product other && this.id == other.id;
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
        public Genres GetGenre()
        {
            return genre;
        }
        public int GetQuantity()
        {
            return quantity;
        }
        public string GetImageFilePath() 
        {
            return imageFilePath; 
        }
        public string GetStatus()
        {
            return status.ToString();
        }


    }
}
