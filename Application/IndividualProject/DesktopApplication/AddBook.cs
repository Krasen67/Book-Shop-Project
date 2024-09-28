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
    public partial class AddBook : Form
    {
        public AddBook()
        {
            InitializeComponent();
        }

        private void confirmBTN_Click(object sender, EventArgs e)
        {
            string title=titleTXT.Text;
            string author=authorTXT.Text;
            string availability=availabilityCBX.Text;
            decimal price=decimal.Parse(priceTXT.Text);
            string genre=genreCBX.Text;
            int quantity = (int)quantityNUD.Value;
            string cover=coverCBX.Text;
            int pages = (int)pagesNUD.Value;
            string description=descriptionTXT.Text;

            //Book book=new Book(pages,cover,title,author,description, availability, price,genre,quantity)
            
        }
    }
}
