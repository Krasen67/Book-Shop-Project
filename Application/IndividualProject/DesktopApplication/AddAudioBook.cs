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
        public AddAudioBook()
        {
            InitializeComponent();
        }

       string title=titleTXT.Text;
        TimeSpan duration = new TimeSpan((int)h.Value, (int)numericUpDownMinutes.Value, 0);
    }
}
