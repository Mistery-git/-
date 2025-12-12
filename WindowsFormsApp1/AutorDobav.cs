using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.ModelEF;

namespace WindowsFormsApp1
{
    public partial class AutorDobav : Form
    {
        public AutorDobav()
        {
            InitializeComponent();
        }

        public autor CurrentAutor { get; set; } // null — добавление, не null — редактирование

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            DialogResult = DialogResult.OK;
        }
        private void AutorDobav_Load(object sender, EventArgs e)
        {
            
            this.autorTableAdapter.Fill(this.bibliotekaDataSet1.autor);
            if (CurrentAutor != null)
            {
                surnameTextBox.Text = CurrentAutor.surname;
                nameTextBox.Text = CurrentAutor.name;
                otchesTextBox.Text = CurrentAutor.otches;
                label1.Text = "Редактировать автора";
            }
            else
            {
                surnameTextBox.Text = string.Empty;
                nameTextBox.Text = string.Empty;
                otchesTextBox.Text = string.Empty;
                label1.Text = "Добавить автора";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(surnameTextBox.Text) ||
        string.IsNullOrWhiteSpace(nameTextBox.Text))
                {
                    MessageBox.Show("Фамилия и имя обязательны.");
                    return;
                }

                if (CurrentAutor == null)
                {
                    autor newAuthor = new autor
                    {
                        surname = surnameTextBox.Text,
                        name = nameTextBox.Text,
                        otches = otchesTextBox.Text
                    };
                    Program.db.autor.Add(newAuthor);
                }
                else
                {
                    CurrentAutor.surname = surnameTextBox.Text;
                    CurrentAutor.name = nameTextBox.Text;
                    CurrentAutor.otches = otchesTextBox.Text;
                }

                Program.db.SaveChanges();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении автора: " + ex.Message);
            }
        }
    }
}
