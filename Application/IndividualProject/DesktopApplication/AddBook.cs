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
        ProductManager productManager;

        public AddBook(ProductManager productManager)
        {
            InitializeComponent();
            this.productManager = productManager;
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


            Book book = new Book(pages, cover,0, title, author, description, availability, price, genre, quantity);

            productManager.InsertProduct(book);
            

            this.Close();

        }
    }
}
