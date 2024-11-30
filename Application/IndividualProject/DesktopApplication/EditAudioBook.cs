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
            string title = titleTXT.Text;
            string author = authorTXT.Text;
            decimal price = decimal.Parse(priceTXT.Text);
            int quantity = (int)quantityNUD.Value;
            string description = descriptionTXT.Text;
            string genre = genreCBX.Text;
            string availability = availabilityCBX.Text;
            string narrator = narratorTXT.Text;
            TimeSpan duration = new TimeSpan((int)hoursNUD.Value, (int)minutesNUD.Value, 0);

            if (!string.IsNullOrEmpty(imgFilePath))
            {
                AudioBook audioBook1 = new AudioBook(narrator, duration, audioBook.GetId(), title, author, description, availability, price, genre, quantity,imgFilePath);

                productManager.EditProduct(audioBook1);
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select an image.");
            }
        }

        private void EditAudioBook_Load(object sender, EventArgs e)
        {
            imagePicBox.Image = Image.FromFile($@"D:\GitHub\individual-project-second-try\Application\IndividualProject\WebApplication\wwwroot\{audioBook.GetImageFilePath()}");
            titleTXT.Text = audioBook.GetTitle();
            authorTXT.Text = audioBook.GetAuthor();
            availabilityCBX.Text = audioBook.GetAvailiabilityAsString();
            priceTXT.Text = audioBook.GetPrice().ToString();
            genreCBX.Text = audioBook.GetGenres().ToString();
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
