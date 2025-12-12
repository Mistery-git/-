using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.ModelEF;

namespace WindowsFormsApp1
{
    public partial class AutorSprav : Form
    {
        public AutorSprav()
        {
            InitializeComponent();
        }

        private void AutorSprav_Load(object sender, EventArgs e)
        {
            
            if (!Program.IsAdmin)
            {
                DelButt.Enabled = false;
                button2.Enabled = false;
                button1.Enabled = false;
                // и другие кнопки, если нужно
            }
            this.autorTableAdapter.Fill(this.bibliotekaDataSet1.autor);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AutorDobav autorDobav = new AutorDobav();
            DialogResult dr = autorDobav.ShowDialog();

            if (dr == DialogResult.OK)
            {
                podgotovka(); // обновление данных
            }
        }
        List<autor> lst = new List<autor>();
        public void podgotovka()
        {
            lst = Program.db.autor.ToList();
            this.autorTableAdapter.Fill(this.bibliotekaDataSet1.autor);
        }
        private void DelButt_Click(object sender, EventArgs e)
        {
            // Проверка: есть ли выбранная строка
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите автора для удаления.");
                return;
            }
            // Получаем kautor из выбранной строки
            long kautor = Convert.ToInt64(dataGridView1.SelectedRows[0].Cells["kautor"].Value);
            // Получаем автора из EF
            var selectedAutor = Program.db.autor.FirstOrDefault(a => a.kautor == kautor);

            if (selectedAutor == null)
            {
                MessageBox.Show("Автор не найден.");
                return;
            }
            // Проверка: есть ли книги, связанные с этим автором
            bool isUsed = Program.db.book.Any(b => b.kautor == kautor);

            if (isUsed)
            {
                MessageBox.Show("Невозможно удалить: автор закреплён за книгой.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Удалить автора {selectedAutor.surname} {selectedAutor.name} {selectedAutor.otches}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Program.db.autor.Remove(selectedAutor);
                    Program.db.SaveChanges();
                    MessageBox.Show("Автор успешно удалён.");
                    podgotovka();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите автора для редактирования.");
                return;
            }

            int kauthor = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["kautor"].Value);
            var selectedAuthor = Program.db.autor.FirstOrDefault(a => a.kautor == kauthor);

            if (selectedAuthor == null)
            {
                MessageBox.Show("Автор не найден.");
                return;
            }

            AutorDobav authorForm = new AutorDobav();
            authorForm.CurrentAutor = selectedAuthor;

            DialogResult dr = authorForm.ShowDialog();
            if (dr == DialogResult.OK)
            {
                podgotovka(); // метод обновления таблицы авторов

            }
        }
    }
}
