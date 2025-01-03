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
using EntityClassesLayer.Exceptions;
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

                if (!string.IsNullOrEmpty(imgFilePath))
                {
                    Book book1 = new Book(pages, cover, book.GetId(), title, author, description, availability, price, genre, quantity, imgFilePath,"Active");

                    book1.CheckProperties(title, author, description, availability, price, genre, quantity);

                    productManager.EditProduct(book1);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Please select an image.");
                }
            }
            catch (InvalidPropertiesException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }           

        private void EditBook_Load(object sender, EventArgs e)
        {
            string fullImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", book.GetImageFilePath().TrimStart('/'));

            if (File.Exists(fullImagePath))
            {
                imagePicBox.Image = Image.FromFile(fullImagePath);
                imgFilePath = book.GetImageFilePath();
            }
            else
            {
                // Handle case when the image file doesn't exist
                MessageBox.Show("Image file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            titleTXT.Text = book.GetTitle();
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

                // Load the image into a MemoryStream to prevent file locking
                using (var stream = new MemoryStream(File.ReadAllBytes(imgFilePath)))
                {
                    imagePicBox.Image = Image.FromStream(stream);
                    imagePicBox.SizeMode = PictureBoxSizeMode.Zoom;
                }

                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", "Images");
                Directory.CreateDirectory(imagesFolder); // Ensure the folder exists

                string fileName = Path.GetFileName(imgFilePath);
                string destinationPath = Path.Combine(imagesFolder, fileName);

                // Copy the file to wwwroot/Images folder
                //File.Copy(imgFilePath, destinationPath, true);

                // Set the relative path for the image
                string relativePath = $"/Images/{fileName}";

                // Store the relative path in imgFilePath for later use
                this.imgFilePath = relativePath;
            }
        }

    }
}
