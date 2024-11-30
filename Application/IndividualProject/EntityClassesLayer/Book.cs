using EntityClassesLayer.Exceptions;

namespace EntityClassesLayer
{
    public class Book : Product
    {
        private int pages;
        private CoverType cover;

        public Book(int pages, string cover,int? id, string title, string author, string description,
        string availabilty, decimal price, string genre, int quantity) : base(id,title, author, description,
        availabilty, price, genre, quantity)
        {
            this.pages = pages;
            this.cover=DetermineCover(cover);
        }
        public Book(int pages, string cover, int? id, string title, string author, string description,
        string availabilty, decimal price, string genre, int quantity,string imageFilePath) : base(id, title, author, description,
        availabilty, price, genre, quantity,imageFilePath)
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
        private void CheckPages(int pages)
        {
            if (pages <= 0)
            {
                throw new InvalidPropertiesException("Pages cant be less or equal to zero");
            }
        }
        private void CheckCover(string cover)
        {
            if (string.IsNullOrEmpty(cover))
            {
                throw new InvalidPropertiesException("Book cover cant be empty");
            }
        }
        public override void CheckProperties(string title, string author, string description, string availbility, decimal price, string genre, int quantity)
        {
            base.CheckProperties(title, author, description, availbility, price, genre, quantity);
            CheckPages(pages);
            CheckCover(cover.ToString());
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
