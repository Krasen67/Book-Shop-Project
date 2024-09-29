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

namespace DesktopApplication
{
    public partial class AddAudioBook : Form
    {
        private ProductManager productManager;
        private AudioBookManager audioBookManager;
        
        public AddAudioBook(ProductManager productManager,AudioBookManager audioBookManager)
        {
            InitializeComponent();
            this.productManager = productManager;
            this.audioBookManager = audioBookManager;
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
            string narrator=narratorTXT.Text;
            TimeSpan duration=new TimeSpan((int)hoursNUD.Value,(int)minutesNUD.Value,0);

            Product product = new Product(0, title, author, description, availability, price, genre, quantity);
            AudioBook audioBook = new AudioBook(narrator, duration, 0, title, author, description, availability, price, genre, quantity);

            int audioBookID = productManager.InsertProduct(product);
            audioBookManager.InsertAudioBook(audioBookID, audioBook);
            this.Close();
            

        }
    }
}
