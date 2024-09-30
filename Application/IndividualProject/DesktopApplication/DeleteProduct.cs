using EntityClassesLayer;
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
    public partial class DeleteProduct : Form
    {
        private BookManager bookManager;
        private AudioBookManager audioBookManager;
        private Product product;
        public DeleteProduct(Product product, AudioBookManager audioBookManager, BookManager bookManager)
        {
            InitializeComponent();
            this.audioBookManager = audioBookManager;
            this.bookManager = bookManager;
            this.product = product;
        }


        private void cancelBTN_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void deleteBTN_Click(object sender, EventArgs e)
        {
            if (product is Book)
            {
                Book book = (Book)product;
                bookManager.DeleteBook((int)book.GetId());
                this.Close();
            }
            else if (product is AudioBook)
            {
                AudioBook audioBook = (AudioBook)product;
                audioBookManager.DeleteAudioBook((int)audioBook.GetId());
                this.Close();

            }
        }

        private void DeleteProduct_Load(object sender, EventArgs e)
        {
            label2.Text=product.GetTitle();
        }
    }
}
