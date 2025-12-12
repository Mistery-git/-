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
{   public partial class GenreDobav : Form
    {
        public GenreDobav()
        {
            InitializeComponent();
        }
        public genre CurrentGenre { get; set; } // null — добавление, не null — редактирование
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            DialogResult = DialogResult.OK;
        }
        private void GenreDobav_Load(object sender, EventArgs e)
        {
            
            this.genreTableAdapter.Fill(this.bibliotekaDataSet1.genre);
            if (CurrentGenre != null)
            {
                namegenreTextBox.Text = CurrentGenre.namegenre;
                label1.Text = "Редактировать жанр";
            }
            else
            {
                namegenreTextBox.Text = string.Empty;
                label1.Text = "Добавить жанр";
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(namegenreTextBox.Text))
                {
                    MessageBox.Show("Введите название жанра.");
                    return;
                }

                if (CurrentGenre == null)
                {
                    genre newGenre = new genre
                    {
                        namegenre = namegenreTextBox.Text
                    };
                    Program.db.genre.Add(newGenre);
                }
                else
                {
                    CurrentGenre.namegenre = namegenreTextBox.Text;
                }

                Program.db.SaveChanges();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении экземпляра: " + ex.Message);
            }
        }
    }
}
