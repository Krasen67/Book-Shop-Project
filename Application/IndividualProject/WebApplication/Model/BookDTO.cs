using EntityClassesLayer;
using EntityClassesLayer.Enums;

namespace WebApplication.Model
{
    public class BookDTO
    {
        public int? id {  get; set; }
        public string title {  get; set; }
        public string author { get; set; }
        public string description { get; set; }
        public string availability { get; set; }
        public decimal price { get; set; }
        public string genre { get; set; }
        public int quantity { get; set; }
        public int pages { get; set; }
        public string cover {  get; set; }
        public string imgFilePath { get; set; }

        public BookDTO()
        {
        }

        public BookDTO(int? id, string title, string author, string description, 
            string availability, decimal price, string genre, int quantity, int pages,
            string cover, string imgFilePath)
        {
            this.id = id;
            this.title = title;
            this.author = author;
            this.description = description;
            this.availability = availability;
            this.price = price;
            this.genre = genre;
            this.quantity = quantity;
            this.pages = pages;
            this.cover = cover;
            this.imgFilePath = imgFilePath;
        }
        public BookDTO(Book book)
        {
            this.id = book.GetId();
            this.title = book.GetTitle();
            this.author = book.GetAuthor();
            this.description = book.GetDescription();
            this.availability = book.GetAvailiabilityAsString(); // Assuming Availability is an Enum
            this.price = book.GetPrice();
            this.genre = book.GetGenre().ToString(); // Assuming Genre is an Enum
            this.quantity = book.GetQuantity();
            this.pages = book.GetPages();
            this.cover = book.GetCover().ToString(); // Assuming Cover is an Enum
            this.imgFilePath = book.GetImageFilePath();
        }
    }
}
