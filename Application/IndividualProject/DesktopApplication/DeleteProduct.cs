using EntityClassesLayer;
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
    public partial class DeleteProduct : Form
    {
        private ProductManager productManager;
        private Product product;
        public DeleteProduct(Product product,ProductManager productManager)
        {
            InitializeComponent();
            this.product = product;
            this.productManager = productManager;
        }


        private void cancelBTN_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void deleteBTN_Click(object sender, EventArgs e)
        {
            productManager.DeleteProduct(this.product);
            this.Close();
            //if (product is Book)
            //{
            //    Book book = (Book)product;
            //    productManager.DeleteBook((int)book.GetId());
            //    this.Close();
            //}
            //else if (product is AudioBook)
            //{
            //    AudioBook audioBook = (AudioBook)product;
            //    productManager.DeleteAudioBook((int)audioBook.GetId());
            //    this.Close();

            //}
        }

        private void DeleteProduct_Load(object sender, EventArgs e)
        {
            label2.Text=product.GetTitle();
        }
    }
}
