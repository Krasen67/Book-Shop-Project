using DataAccessLayer;
using EntityClassesLayer;
using EntityClassesLayer.Exceptions;
using LogicLayer.Managers;

namespace DesktopApplication
{
    public partial class AddAudioBook : Form
    {
        private ProductManager productManager;
        private string imgFilePath = null;

        public AddAudioBook(ProductManager productManager)
        {
            InitializeComponent();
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
                int hours = (int)Math.Round(hoursNUD.Value);
                int minutes = (int)Math.Round(minutesNUD.Value);
                TimeSpan duration = new TimeSpan(hours, minutes, 0);
                double totalHours = duration.TotalHours;

                decimal price;
                if (!decimal.TryParse(priceTXT.Text, out price))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }
                if (!string.IsNullOrEmpty(imgFilePath))
                {
                    AudioBook audioBook = new AudioBook(narrator, duration, 0, title, author, description, availability, price, genre, quantity,imgFilePath,"Active");

                    audioBook.CheckProperties(title, author, description, availability, price, genre, quantity);

                    productManager.InsertProduct(audioBook);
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
