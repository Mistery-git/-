using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Sprav : Form
    {
        public Sprav()
        {
           
            InitializeComponent();
        }
        private void autors_Click(object sender, EventArgs e)
        {
            AutorSprav autorSprav = new AutorSprav();
            autorSprav.ShowDialog();
        }
        private void genres_Click(object sender, EventArgs e)
        {
            GenreSprav genreSprav = new GenreSprav();
            genreSprav.ShowDialog();
        }
        private void izds_Click(object sender, EventArgs e)
        {
            IzdSprav izdSprav = new IzdSprav();
            izdSprav.ShowDialog();
        }
    }
}
