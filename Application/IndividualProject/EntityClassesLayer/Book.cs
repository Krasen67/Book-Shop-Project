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

        public Book(int pages, CoverType cover, string title, string author, string description,
        Availabilty availabilty, decimal price, Genres genre, int quantity) : base(title, author, description,
        availabilty, price, genre, quantity)
        {
            this.pages = pages;
            this.cover = cover;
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
