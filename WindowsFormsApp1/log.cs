using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class log : Form
    {
        public log()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Program.IsAdmin = false;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void log_Load(object sender, EventArgs e)
        {
            

            // TODO: данная строка кода позволяет загрузить данные в таблицу "bibliotekaDataSet1.admin". При необходимости она может быть перемещена или удалена.
            this.adminTableAdapter.Fill(this.bibliotekaDataSet1.admin);
            loginTextBox.Text = "";
            passwordTextBox.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            var admin = Program.db.admin.FirstOrDefault(a => a.login == login && a.password == password);

            if (admin != null)
            {
                Program.IsAdmin = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.");
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked) { passwordTextBox.UseSystemPasswordChar = false; }
            else passwordTextBox.UseSystemPasswordChar = true;
        }
    }
}
