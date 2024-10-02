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

namespace DesktopApplication
{
    public partial class AddProduct : Form
    {
        private ProductManager ProductManager;

        public AddProduct(ProductManager productManager)
        {
            InitializeComponent();
            this.ProductManager = productManager;
        }

        private void addBookBTN_Click(object sender, EventArgs e)
        {
            new AddBook(ProductManager).ShowDialog();
        }

        private void addAudioBookBTN_Click(object sender, EventArgs e)
        {
            new AddAudioBook(ProductManager).ShowDialog();
        }
    }
}
