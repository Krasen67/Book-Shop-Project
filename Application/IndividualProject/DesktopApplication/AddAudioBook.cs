using DataAccessLayer;
using EntityClassesLayer;
using EntityClassesLayer.Exceptions;
using LogicLayer.Managers;

namespace DesktopApplication
{
    public partial class AddAudioBook : Form
    {
        private ProductManager productManager;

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
                
                AudioBook audioBook = new AudioBook(narrator, duration, 0, title, author, description, availability, price, genre, quantity);

                audioBook.CheckProperties(title,author,description,availability,price, genre, quantity);

                productManager.InsertProduct(audioBook);
                this.Close();
            }
            catch (InvalidPropertiesException ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
    }
}
