using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.ModelEF;

namespace WindowsFormsApp1
{
    public partial class adinDobav : Form
    {
        public enum AdminMode { Add, Delete }
        public AdminMode Mode { get; set; } = AdminMode.Add;
        public adinDobav()
        {
            InitializeComponent();
        }

        private void adinDobav_Load(object sender, EventArgs e)
        {
            
            // TODO: данная строка кода позволяет загрузить данные в таблицу "bibliotekaDataSet1.admin". При необходимости она может быть перемещена или удалена.
            this.adminTableAdapter.Fill(this.bibliotekaDataSet1.admin);

            if (Mode == AdminMode.Add)
            {
                label1.Text = "Добавить нового администратора";
                passwordTextBox.Visible = true;
                label2.Visible = true;
                button1.Text = "Сохранить";
                passwordTextBox.Text = string.Empty;
                loginTextBox.Text = string.Empty ;
            }
            else if (Mode == AdminMode.Delete)
            {
                label1.Text = "Удалить администратора";
                passwordTextBox.Visible = false;
                label3.Visible = false;
                button1.Text = "Удалить";
                loginTextBox.Text = string.Empty;
                checkBox1.Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = loginTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин.");
                return;
            }

            if (Mode == AdminMode.Add)
            {
                string password = passwordTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Введите пароль.");
                    return;
                }

                if (Program.db.admin.Any(a => a.login == login))
                {
                    MessageBox.Show("Администратор с таким логином уже существует.");
                    return;
                }

                admin newAdmin = new admin
                {
                    login = login,
                    password = password
                };
                Program.db.admin.Add(newAdmin);
                Program.db.SaveChanges();
                MessageBox.Show("Администратор добавлен.");
            }
            else if (Mode == AdminMode.Delete)
            {
                var adminToDelete = Program.db.admin.FirstOrDefault(a => a.login == login);
                if (adminToDelete == null)
                {
                    MessageBox.Show("Администратор не найден.");
                    return;
                }

                DialogResult result = MessageBox.Show($"Удалить администратора '{login}'?", "Подтверждение", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    Program.db.admin.Remove(adminToDelete);
                    Program.db.SaveChanges();
                    MessageBox.Show("Администратор удалён.");
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked) { passwordTextBox.UseSystemPasswordChar = false; }
            else passwordTextBox.UseSystemPasswordChar = true;
        }
    }
}
