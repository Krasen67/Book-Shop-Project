using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccessLayer;
using EntityClassesLayer;
using EntityClassesLayer.Enums;
using LogicLayer;

namespace DesktopApplication
{
    public partial class AddBook : Form
    {
        ProductManager ProductManager;
        BookManager bookManager;

        public AddBook(ProductManager productManager,BookManager bookManager)
        {
            InitializeComponent();
            this.ProductManager = productManager;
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
            string genre=genreCBX.Text;
            string availability=availabilityCBX.Text;




            

            Product product = new Product(0,title, author, description, availability, price, genre, quantity);
            Book book = new Book(pages, cover,0, title, author, description, availability, price, genre, quantity);

            int bookID= ProductManager.InsertProduct(product);
            bookManager.InsertBook(bookID,book);

            this.Close();

        }

        private void AddBook_Load(object sender, EventArgs e)
        {
         
        }
    }
}
