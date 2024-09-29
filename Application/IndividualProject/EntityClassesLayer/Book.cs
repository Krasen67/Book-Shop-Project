using EntityClassesLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        private CoverType DetermineCover(string cover)
        {
            switch (cover.Trim())
            {
                case "Hardcover":
                    return CoverType.Hardcover;
                case "Papercover":
                    return CoverType.Papercover;
            }
            return default;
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
