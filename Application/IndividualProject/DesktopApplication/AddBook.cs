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
using EntityClassesLayer.Exceptions;
using LogicLayer.Managers;

namespace DesktopApplication
{
    public partial class AddBook : Form
    {
        ProductManager productManager;

        public AddBook(ProductManager productManager)
        {
            InitializeComponent();
            this.productManager = productManager;

            quantityNUD.Maximum = 10000;
            pagesNUD.Maximum = 10000;
        }

        private void confirmBTN_Click(object sender, EventArgs e)
        {
            try
            {
                string title = titleTXT.Text;
                string author = authorTXT.Text;
                int quantity = (int)quantityNUD.Value;
                string cover = coverCBX.Text;
                int pages = (int)pagesNUD.Value;
                string description = descriptionTXT.Text;
                string genre = genreCBX.Text;
                string availability = availabilityCBX.Text;

                decimal price;
                if (!decimal.TryParse(priceTXT.Text, out price))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }

                Book book = new Book(pages, cover, 0, title, author, description, availability, price, genre, quantity);

                book.CheckProperties(title, author, description, availability, price, genre, quantity);

                productManager.InsertProduct(book);


                this.Close();
            }
            catch (InvalidPropertiesException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
