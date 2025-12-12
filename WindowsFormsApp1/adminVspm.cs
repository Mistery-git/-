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
    public partial class adminVspm : Form
    {
        public adminVspm()
        {
            
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            adinDobav form = new adinDobav();
            form.Mode = adinDobav.AdminMode.Add;
            form.ShowDialog();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            adinDobav form = new adinDobav();
            form.Mode = adinDobav.AdminMode.Delete;
            form.ShowDialog();
        }
    }
}
