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
    public partial class GenreSprav : Form
    {
        public GenreSprav()
        {
            InitializeComponent();
        }
        private void GenreSprav_Load(object sender, EventArgs e)
        {
           
            if (!Program.IsAdmin)
            {
                Del.Enabled = false;
                izmb.Enabled = false;
                button1.Enabled = false;
                // и другие кнопки, если нужно
            }
                this.genreTableAdapter.Fill(this.bibliotekaDataSet1.genre);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            GenreDobav genreDobav = new GenreDobav();
            DialogResult dr = genreDobav.ShowDialog();
            if (dr == DialogResult.OK)
            {
                podgotovka();
            }
        }
        List<genre> lst = new List<genre>();
        public void podgotovka()
        {
            lst = Program.db.genre.ToList();
            this.genreTableAdapter.Fill(this.bibliotekaDataSet1.genre);
        }
        private void Del_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите жанр для удаления.");
                return;
            }

            long kgenre = Convert.ToInt64(dataGridView1.SelectedRows[0].Cells["kgenre"].Value);
            var selectedGenre = Program.db.genre.FirstOrDefault(g => g.kgenre == kgenre);

            if (Program.db.book.Any(b => b.kgenre == kgenre))
            {
                MessageBox.Show("Невозможно удалить: жанр используется в книге.");
                return;
            }

            DialogResult result = MessageBox.Show($"Удалить жанр '{selectedGenre.namegenre}'?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Program.db.genre.Remove(selectedGenre);
                Program.db.SaveChanges();
                podgotovka();
            }
        }

        private void izmb_Click(object sender, EventArgs e)
        {
           
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите жанр для редактирования.");
                return;
            }

            int kgenre = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["kgenre"].Value);
            var selectedGenre = Program.db.genre.FirstOrDefault(g => g.kgenre == kgenre);

            if (selectedGenre == null)
            {
                MessageBox.Show("Жанр не найден.");
                return;
            }

            GenreDobav genreForm = new GenreDobav();
            genreForm.CurrentGenre = selectedGenre;

            DialogResult dr = genreForm.ShowDialog();
            if (dr == DialogResult.OK)
            {
                podgotovka(); // метод обновления таблицы жанров
            }
        }
    }
}

