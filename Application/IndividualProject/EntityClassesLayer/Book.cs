using EntityClassesLayer.Exceptions;

namespace EntityClassesLayer
{
    public class Book : Product
    {
        private int pages;
        private CoverType cover;

        public Book(int pages, string cover, int? id, string title, string author, string description,
        string availabilty, decimal price, string genre, int quantity,string status) : base(id, title, author, description,
        availabilty, price, genre, quantity,status)
        {
            this.pages = pages;
            this.cover = DetermineCover(cover);
        }
        public Book(int pages, string cover, int? id, string title, string author, string description,
        string availabilty, decimal price, string genre, int quantity,string imageFilePath,string status) : base(id, title, author, description,
        availabilty, price, genre, quantity,imageFilePath,status)
        {
            this.pages = pages;
            this.cover = DetermineCover(cover);
        }



        private CoverType DetermineCover(string cover)
        {
            switch (cover.Trim())
            {
                case "Hardcover":
                    return CoverType.Hardcover;
                case "Papercover":
                    return CoverType.Papercover;
                default:
                    throw new InvalidPropertiesException("Invalid book cover provided.");
            }
        }
        public override void CheckProperties(string title, string author, string description, string availbility, decimal price, string genre, int quantity)
        {
            base.CheckProperties(title, author, description, availbility, price, genre, quantity);
            if (pages <= 0)
            {
                throw new InvalidPropertiesException("Pages cant be less or equal to zero");
            }
            if (string.IsNullOrEmpty(cover.ToString()))
            {
                throw new InvalidPropertiesException("Book cover cant be empty");
            }
        }
        public int GetPages()
        {
            return pages;
        }
        public CoverType GetCover()
        {
            return cover;
        }
    }
}
