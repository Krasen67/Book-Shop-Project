using EntityClassesLayer;

namespace WebApplication.Model
{
    public class AudioBookDTO
    {
        public int? id { get; set; }
        public string title { get; set; }
        public string author { get; set; }
        public string description { get; set; }
        public string availability { get; set; }
        public decimal price { get; set; }
        public string genre { get; set; }
        public int quantity { get; set; }
        public string narrator { get; set; }
        public TimeSpan duration { get; set; }
        public string imgFilePath { get; set; }


        public AudioBookDTO(int? id, string title, string author, string description, string availability,
            decimal price, string genre, int quantity, string narrator, TimeSpan duration, string imgFilePath)
        {
            this.id = id;
            this.title = title;
            this.author = author;
            this.description = description;
            this.availability = availability;
            this.price = price;
            this.genre = genre;
            this.quantity = quantity;
            this.narrator = narrator;
            this.duration = duration;
            this.imgFilePath = imgFilePath;
        }

        public AudioBookDTO()
        {
        }
        public AudioBookDTO(AudioBook book)
        {
            this.id = book.GetId();
            this.title = book.GetTitle();
            this.author = book.GetAuthor();
            this.description = book.GetDescription();
            this.availability = book.GetAvailiabilityAsString(); // Assuming Availability is an Enum
            this.price = book.GetPrice();
            this.genre = book.GetGenre().ToString(); // Assuming Genre is an Enum
            this.quantity = book.GetQuantity();
            this.narrator = book.GetNarrator();
            this.duration = book.GetDuration(); // Assuming Cover is an Enum
            this.imgFilePath = book.GetImageFilePath();
        }
    }
}
