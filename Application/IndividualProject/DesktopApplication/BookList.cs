using DataAccessLayer;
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
using System.Xml;


namespace DesktopApplication
{
    public partial class BookList : Form
    {
        ProductManager productManager = new ProductManager(new ProductDBManager(),new BookDBManager(),new AudioBookDBManager());
  
        public BookList()
        {
            InitializeComponent();
        }

        private void addProductBTN_Click(object sender, EventArgs e)
        {
            new AddProduct(productManager).ShowDialog();
        }

        private void BookList_Load(object sender, EventArgs e)
        {
            productTable.Rows.Clear();
            foreach (Product product in productManager.GetAllProducts())
            {
                productTable.Rows.Add(new object[] { product.GetId(), product.GetTitle(), product.GetAuthor() });
            }
        }

        private void productTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (productTable.Columns[e.ColumnIndex].Name == "Info" && e.RowIndex >= 0)
            {
                // Get the game information from the clicked row
                int productId = Convert.ToInt32(productTable.Rows[e.RowIndex].Cells[0].Value);

                // Find the corresponding game object
                Product selectedProduct = productManager.GetAllProducts().FirstOrDefault(product => product.GetId() == productId);

                if (selectedProduct != null)
                {
                    // Check the type of the game and open the appropriate form
                    if (selectedProduct is Book)
                    {
                        Book book = (Book)selectedProduct;
                        new EditBook(book, productManager).ShowDialog();
                        BookList_Load(sender, e);
                    }
                    else if (selectedProduct is AudioBook)
                    {
                        AudioBook audioBook = (AudioBook)selectedProduct;
                        new EditAudioBook(audioBook, productManager).ShowDialog();
                        BookList_Load(sender, e);
                    }
                }
            }
            if (productTable.Columns[e.ColumnIndex].Name == "Delete" && e.RowIndex >= 0)
            {
                // Get the game information from the clicked row
                int productId = Convert.ToInt32(productTable.Rows[e.RowIndex].Cells[0].Value);

                // Find the corresponding game object
                Product selectedProduct = productManager.GetAllProducts().FirstOrDefault(product => product.GetId() == productId);

                if (selectedProduct != null)
                {
                    new DeleteProduct(selectedProduct,productManager).ShowDialog();
                    BookList_Load(sender, e);
                }
            }
        }

        private void searchBTN_Click(object sender, EventArgs e)
        {
            productTable.Rows.Clear();

            string title = searchTXT.Text;

            List<Product> searchedProducts = productManager.GetProductsByName(title);

            foreach (Product product in searchedProducts)
            {
                productTable.Rows.Add(new object[] { product.GetId(), product.GetTitle(), product.GetAuthor() });
            }

            searchTXT.Clear();
        }

        private void filterBTN_Click(object sender, EventArgs e)
        {
            productTable.Rows.Clear();
            string filter = filterCBX.Text;
            productManager.GetProductsByFilter(filter);

            foreach(Product product in productManager.GetProductsByFilter(filter))
            {
                productTable.Rows.Add(new object[] { product.GetId(), product.GetTitle(), product.GetAuthor() });
            }
           //if(filter == "Book")
           // {
           //     foreach (Product product in productManager.GetAllBooks(filter))
           //     {
           //         productTable.Rows.Add(new object[] { product.GetId(), product.GetTitle(), product.GetAuthor() });
           //     }
           // }else if(filter =="Audio book")
           // {
           //     foreach (Product product in productManager.GetAllAudioBooksFilter(filter))
           //     {
           //         productTable.Rows.Add(new object[] { product.GetId(), product.GetTitle(), product.GetAuthor() });
           //     }
           // }
                

            
            
            
        }
    }
}
