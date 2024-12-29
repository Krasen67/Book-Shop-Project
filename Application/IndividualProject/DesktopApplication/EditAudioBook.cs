using EntityClassesLayer;
using EntityClassesLayer.Exceptions;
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
    public partial class EditAudioBook : Form
    {
        private AudioBook audioBook;
        private ProductManager productManager; 
        private string imgFilePath = null;

        public EditAudioBook(AudioBook audioBook, ProductManager productManager)
        {
            InitializeComponent();
            this.audioBook = audioBook;
            this.productManager = productManager;

            quantityNUD.Maximum = 10001;
            hoursNUD.Maximum = 10000;
            minutesNUD.Maximum = 60;
        }

        private void confirmBTN_Click(object sender, EventArgs e)
        {
            try 
            { 
                string title = titleTXT.Text;
                string author = authorTXT.Text;
                int quantity = (int)quantityNUD.Value;
                string description = descriptionTXT.Text;
                string genre = genreCBX.Text;
                string availability = availabilityCBX.Text;
                string narrator = narratorTXT.Text;
                TimeSpan duration = new TimeSpan((int)hoursNUD.Value, (int)minutesNUD.Value, 0);

                decimal price;
                if (!decimal.TryParse(priceTXT.Text, out price))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }

                if (!string.IsNullOrEmpty(imgFilePath))
                {
                    AudioBook audioBook1 = new AudioBook(narrator, duration, audioBook.GetId(), title, author, description, availability, price, genre, quantity,imgFilePath,"Active");

                    audioBook1.CheckProperties(title, author, description, availability, price, genre, quantity);

                    productManager.EditProduct(audioBook1);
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

        private void EditAudioBook_Load(object sender, EventArgs e)
        {
            string fullImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot", audioBook.GetImageFilePath().TrimStart('/'));

            if (File.Exists(fullImagePath))
            {
                imagePicBox.Image = Image.FromFile(fullImagePath);
                imgFilePath = audioBook.GetImageFilePath();
            }
            else
            {
                // Handle case when the image file doesn't exist
                MessageBox.Show("Image file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            titleTXT.Text = audioBook.GetTitle();
            authorTXT.Text = audioBook.GetAuthor();
            availabilityCBX.Text = audioBook.GetAvailiabilityAsString();
            priceTXT.Text = audioBook.GetPrice().ToString();
            genreCBX.Text = audioBook.GetGenre().ToString();
            quantityNUD.Value = audioBook.GetQuantity();
            narratorTXT.Text = audioBook.GetNarrator();
            descriptionTXT.Text = audioBook.GetDescription();
            TimeSpan duration = audioBook.GetDuration();
            hoursNUD.Value = duration.Days * 24 + duration.Hours;
            minutesNUD.Value = duration.Minutes;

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
