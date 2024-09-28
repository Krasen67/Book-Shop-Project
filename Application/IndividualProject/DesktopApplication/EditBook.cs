using LogicLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EntityClassesLayer;

namespace DesktopApplication
{
    public partial class EditBook : Form
    {
        private Book book;
        private BookManager bookManager;
        public EditBook(Book book, BookManager bookManager)
        {
            InitializeComponent();
            this.book = book;
            this.bookManager = bookManager;
        }

        private void confirmBTN_Click(object sender, EventArgs e)
        {
            string title = titleTXT.Text;
            string author = authorTXT.Text;
            decimal price = decimal.Parse(priceTXT.Text);
            int quantity = (int)quantityNUD.Value;
            string cover = coverCBX.Text;
            int pages = (int)pagesNUD.Value;
            string description = descriptionTXT.Text;
            string genre = genreCBX.Text;
            string availability = availabilityCBX.Text;

            Product product = new Product(book.GetId(), title, author, description, availability, price, genre, quantity);
            Book book1 = new Book(pages, cover, book.GetId(), title, author, description, availability, price, genre, quantity);

            bookManager.EditBook(book1);
            this.Close();
        }

        private void EditBook_Load(object sender, EventArgs e)
        {
            titleTXT.Text=book.GetTitle();
            authorTXT.Text=book.GetAuthor();
            priceTXT.Text=Convert.ToString(book.GetPrice());
            quantityNUD.Value=book.GetQuantity();
            coverCBX.Text=book.GetCover().ToString();
            pagesNUD.Value=book.GetPages();
            descriptionTXT.Text=book.GetDescription();
            genreCBX.Text=book.GetGenres().ToString();
            availabilityCBX.Text = book.GetAvailability().ToString();

        }
    }
}
