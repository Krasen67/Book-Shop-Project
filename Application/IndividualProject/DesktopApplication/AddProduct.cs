using LogicLayer.Managers;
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
        private ProductManager productManager;

        public AddProduct(ProductManager productManager)
        {
            InitializeComponent();
            this.productManager = productManager;
        }

        private void addBookBTN_Click(object sender, EventArgs e)
        {
            new AddBook(productManager).ShowDialog();
        }

        private void addAudioBookBTN_Click(object sender, EventArgs e)
        {
            new AddAudioBook(productManager).ShowDialog();
        }
    }
}
