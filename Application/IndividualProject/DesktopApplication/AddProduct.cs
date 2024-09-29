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
        private BookManager BookManager;
        private AudioBookManager AudioBookManager;
        public AddProduct(ProductManager productManager,BookManager bookManager,AudioBookManager audioBookManager)
        {
            InitializeComponent();
            this.ProductManager = productManager;
            this.BookManager = bookManager;
            this.AudioBookManager = audioBookManager;
        }

        private void addBookBTN_Click(object sender, EventArgs e)
        {
            new AddBook(ProductManager,BookManager).ShowDialog();
        }

        private void addAudioBookBTN_Click(object sender, EventArgs e)
        {
            new AddAudioBook(ProductManager,AudioBookManager).ShowDialog();
        }
    }
}
