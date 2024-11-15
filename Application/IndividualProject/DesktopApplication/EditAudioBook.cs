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
        public EditAudioBook(AudioBook audioBook,ProductManager productManager)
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

            AudioBook audioBook1=new AudioBook(narrator,duration,audioBook.GetId(),title, author,description,availability,price,genre,quantity);

            productManager.EditProduct(audioBook1);
            this.Close();
        }

        private void EditAudioBook_Load(object sender, EventArgs e)
        {
            titleTXT.Text=audioBook.GetTitle();
            authorTXT.Text=audioBook.GetAuthor();
            availabilityCBX.Text = audioBook.GetAvailiabilityAsString();
            priceTXT.Text=audioBook.GetPrice().ToString();
            genreCBX.Text = audioBook.GetGenres().ToString();
            quantityNUD.Value=audioBook.GetQuantity();  
            narratorTXT.Text=audioBook.GetNarrator();
            descriptionTXT.Text=audioBook.GetDescription();
            TimeSpan duration = audioBook.GetDuration();
            hoursNUD.Value = duration.Days * 24 + duration.Hours;
            minutesNUD.Value = duration.Minutes;

        }
    }
}
