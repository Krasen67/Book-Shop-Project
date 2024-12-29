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
using LogicLayer.Managers;

namespace DesktopApplication
{
    public partial class EditBook : Form
    {
        private Book book;
        private ProductManager productManager;
        private string imgFilePath = null;

        public EditBook(Book book, ProductManager productManager)
        {
            InitializeComponent();
            this.book = book;
            this.productManager = productManager;

            quantityNUD.Maximum = 10001;
            pagesNUD.Maximum = 10000;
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
            string genre = genreCBX.Text;
            string availability = availabilityCBX.Text;


            if (!string.IsNullOrEmpty(imgFilePath))
            {
                Book book1 = new Book(pages, cover, book.GetId(), title, author, description, availability, price, genre, quantity, imgFilePath, "Active");

                productManager.EditProduct(book1);
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select an image.");
            }
        }

        private void EditBook_Load(object sender, EventArgs e)
        {
            string fullImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", book.GetImageFilePath().TrimStart('/'));

            if (File.Exists(fullImagePath))
            {
                imagePicBox.Image = Image.FromFile(fullImagePath);
            }
            else
            {
                // Handle case when the image file doesn't exist
                MessageBox.Show("Image file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            authorTXT.Text = book.GetAuthor();
            priceTXT.Text = Convert.ToString(book.GetPrice());
            quantityNUD.Value = book.GetQuantity();
            coverCBX.Text = book.GetCover().ToString();
            pagesNUD.Value = book.GetPages();
            descriptionTXT.Text = book.GetDescription();
            genreCBX.Text = book.GetGenre().ToString();
            availabilityCBX.Text = book.GetAvailiabilityAsString();
        }

        private void imagePicBox_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif"
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                imgFilePath = openFileDialog.FileName;

                imagePicBox.Image = Image.FromFile(imgFilePath);
                imagePicBox.SizeMode = PictureBoxSizeMode.Zoom;

                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", "Images");
                Directory.CreateDirectory(imagesFolder); // Ensure the folder exists

                string fileName = Path.GetFileName(imgFilePath);
                string destinationPath = Path.Combine(imagesFolder, fileName);
                File.Copy(imgFilePath, destinationPath, true);  // Copy file to wwwroot/Images folder

                // Set the relative path for the image
                string relativePath = $"/Images/{fileName}";

                // Store the relative path in the imgFilePath (for later use when creating the book)
                this.imgFilePath = relativePath;
            }
        }
    }
}
