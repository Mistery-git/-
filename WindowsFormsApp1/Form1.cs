using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.ModelEF;

using Word = Microsoft.Office.Interop.Word;

namespace WindowsFormsApp1
{
   //сделать в полях ограничение на кол-во символов особенно в коротких
    public partial class MainForm : Form
    {
        private float initialGridWidth;
        private Dictionary<string, int> initialColumnWidths = new Dictionary<string, int>();
        string search = "";
        string sort = "По ISBN";
        string filtgenre = "Все жанры";
        string filtizd = "Все издательства";
        string searchField = "Название";
        
        public MainForm()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            
            label1.Left = (this.ClientSize.Width - label1.Width - 480) / 2;
            initialGridWidth = dataGridView2.ClientSize.Width;

            foreach (DataGridViewColumn col in dataGridView2.Columns)
            {
                initialColumnWidths[col.Name] = col.Width;
            }
        

            if (!Program.IsAdmin)
            {
                Izmbutton.Enabled = false;
                Delbutton.Enabled = false;
                button1.Enabled = false;
                button3.Enabled = false;
            }

            SearchFieldComboBox.Items.AddRange(new string[]
            {
             "Название",
             "Автор",
             "Аннотация",
             "Доп. информация",
             "ISBN"
            });
            SearchFieldComboBox.SelectedIndex = 0;
            this.genreTableAdapter.Fill(this.bibliotekaDataSet.genre);
            this.bookTableAdapter1.Fill(this.bibliotekaDataSet1.book);
            this.izdTableAdapter.Fill(this.bibliotekaDataSet.izd);
            this.bookTableAdapter.Fill(this.bibliotekaDataSet.book);
            this.autorTableAdapter.Fill(this.bibliotekaDataSet.autor);
            SearchFieldComboBox.SelectedIndexChanged += SearchFieldComboBox_SelectedIndexChanged;

            dataGridView2.DefaultCellStyle.Font = new Font("Tahoma", 12F, FontStyle.Regular);
            dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 12F, FontStyle.Regular);
            dataGridView2.DataSource = Program.db.book.ToList();
            Sort.SelectedIndex = 0;

            List<string> list = Program.db.genre.Select(a => a.namegenre).OrderBy(s => s).ToList();
            list.Insert(0, "Все жанры");
            GenreFilt.DataSource = list;
            GenreFilt.SelectedIndex = 0;

            List<string> izlist = Program.db.izd.Select(a => a.nameizd).OrderBy(s => s).ToList();
            izlist.Insert(0, "Все издательства");
            IzdFilt.DataSource = izlist;
            IzdFilt.SelectedIndex = 0;
            Podgotovka();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BookDobav bookDobav = new BookDobav();
            DialogResult df = bookDobav.ShowDialog();
            if (df == DialogResult.OK)
            {
                Podgotovka();
            }
        }
        
        private void GenreFilt_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtgenre = GenreFilt.Text;
            Podgotovka();
        }
        private void Sort_SelectedIndexChanged(object sender, EventArgs e)
        {
            sort = Sort.Text;
            Podgotovka();
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Podgotovka();
        }
        private void Search_TextChanged(object sender, EventArgs e)
        {
            search = Search.Text;
            Podgotovka();
        }
        List<book> lstFormatData = new List<book>();
        List<book> lstFD = new List<book>();

        public void Podgotovka()
        {
            lstFormatData = Program.db.book.ToList();
            if (filtgenre != "Все жанры")
            {
                lstFormatData = lstFormatData.Where(p => (p.genre.namegenre == filtgenre)).ToList();
            }
            if (filtizd != "Все издательства")
            {
                lstFormatData = lstFormatData.Where(p => (p.izd.nameizd == filtizd)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                switch (searchField)
                {
                    case "Название":
                        lstFormatData = lstFormatData.Where(p => p.name.Contains(search)).ToList();
                        break;
                    case "Автор":
                        lstFormatData = lstFormatData.Where(p =>
                            Program.db.autor.Any(a => a.kautor == p.kautor && (a.surname + " " + a.name + " " + a.otches).Contains(search))
                        ).ToList();
                        break;
                    case "Аннотация":
                        lstFormatData = lstFormatData.Where(p => p.annot != null && p.annot.Contains(search)).ToList();
                        break;
                    case "Доп. информация":
                        lstFormatData = lstFormatData.Where(p => p.dop != null && p.dop.Contains(search)).ToList();
                        break;
                    case "ISBN":
                        lstFormatData = lstFormatData.Where(p => p.ISBN.Contains(search)).ToList();
                        break;
                }
            }

            if (sort != "По ISBN")
            {
                if (sort == "По названию")
                {
                    if (!checkBox1.Checked)
                    {
                        lstFormatData = lstFormatData.OrderBy(p => p.name).ToList();
                    }
                    else
                    {
                        lstFormatData = lstFormatData.OrderByDescending(p => p.name).ToList();
                    }
                }
                if (sort == "По году")
                {
                    if (!checkBox1.Checked)
                    {
                        lstFormatData = lstFormatData.OrderBy(p => p.year).ToList();
                    }
                    else
                    {
                        lstFormatData = lstFormatData.OrderByDescending(p => p.year).ToList();
                    }
                }
            }
            Range.Text = $"Всего книг {lstFormatData.Count}";
            dataGridView2.DataSource = lstFormatData;
            Range.Left = (this.ClientSize.Width - Range.Width - 480) / 2;
        }
        private void IzdFilt_SelectedIndexChanged(object sender, EventArgs e)
        {
            filtizd = IzdFilt.Text;
            Podgotovka();
        }
        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                var selectedrow = dataGridView2.SelectedRows[0];
                string isbn = selectedrow.Cells["iSBN"].Value.ToString();
                LoadBookDetails(isbn);
            }
        }
        private void SearchFieldComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            searchField = SearchFieldComboBox.Text;
            Podgotovka();
        }
        private void LoadBookDetails(string isbn)
        {
            var bookRow = Program.db.book.FirstOrDefault(b => b.ISBN == isbn);
            if (bookRow == null) return;
            var autorRow = Program.db.autor.FirstOrDefault(a => a.kautor == bookRow.kautor);
            var genreRow = Program.db.genre.FirstOrDefault(g => g.kgenre == bookRow.kgenre);
            var izdRow = Program.db.izd.FirstOrDefault(i => i.kizd == bookRow.kizd);
            var exRows = Program.db.ex.Where(e => e.INV == bookRow.INV).ToList();

            ISBNtb.Text = bookRow.ISBN;
            sttb.Text = bookRow.st.ToString();
            Nametb.Text = bookRow.name;
            Yeartb.Text = bookRow.year.ToString();
            langtb.Text = bookRow.lang;
            Anntb.Text = bookRow.annot;
            Doptb.Text = bookRow.dop;
            Autortb.Text = $"{autorRow.surname} {autorRow.name} {autorRow.otches}";
            genretb.Text = genreRow.namegenre;
            if (izdRow != null)
            {
                izdtb.Text = izdRow.nameizd;
                izdaddrestb.Text = izdRow.adres;
            }
            dataGridViewEx.DataSource = exRows;
            dataGridViewEx.AutoGenerateColumns = false;
            dataGridViewEx.RowHeadersVisible = false;
            dataGridViewEx.Columns.Clear();
           
            // INV
            dataGridViewEx.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "INV",
                HeaderText = "INV",
                Width = 40
            });

            // date
            dataGridViewEx.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "date",
                HeaderText = "Дата поступления",
                Width = 113,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
            });

            // mest
            dataGridViewEx.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "mest",
                HeaderText = "Место хранения",
                Width = 90
            });

            // coast
            dataGridViewEx.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "coast",
                HeaderText = "Стоимость",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            // count 
            if (Program.db.ex.FirstOrDefault()?.GetType().GetProperty("colvo") != null)
            {
                dataGridViewEx.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "colvo",
                    HeaderText = "Количество",
                    Width = 100
                });
            }
        }
        private void Delbutton_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите книгу для удаления.");
                return;
            }

            string isbn = dataGridView2.SelectedRows[0].Cells["iSBN"].Value.ToString();
            var selectedBook = Program.db.book.FirstOrDefault(b => b.ISBN == isbn);
            if (selectedBook == null)
            {
                MessageBox.Show("Книга не найдена.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Удалить книгу:\n\n{selectedBook.name}\nАвтор: {selectedBook.autor.FullName} ?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Удаляем связанный экземпляр
                    var ex = Program.db.ex.FirstOrDefault(g => g.INV == selectedBook.INV);
                    if (ex != null)
                    {
                        Program.db.ex.Remove(ex);
                    }

                    // Удаляем книгу
                    Program.db.book.Remove(selectedBook);
                    Program.db.SaveChanges();
                    MessageBox.Show("Книга и её экземпляр успешно удалены.");
                    Podgotovka();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }
        private void Izmbutton_Click(object sender, EventArgs e)
        {
            string isbn = dataGridView2.SelectedRows[0].Cells["iSBN"].Value.ToString();
            var selectedBook = Program.db.book.FirstOrDefault(b => b.ISBN == isbn);
            if (selectedBook != null)
            {
                BookDobav bookDobav = new BookDobav();
                bookDobav.boo = selectedBook;
                DialogResult dr = bookDobav.ShowDialog();

                if (dr == DialogResult.OK)
                {
                    Podgotovka();
                }
            }
        }
        private void ObnovButton_Click(object sender, EventArgs e)
        {
            SearchFieldComboBox.SelectedIndex = 0;
            this.genreTableAdapter.Fill(this.bibliotekaDataSet.genre);
            this.bookTableAdapter1.Fill(this.bibliotekaDataSet1.book);
            this.izdTableAdapter.Fill(this.bibliotekaDataSet.izd);
            this.bookTableAdapter.Fill(this.bibliotekaDataSet.book);
            this.autorTableAdapter.Fill(this.bibliotekaDataSet.autor);
            SearchFieldComboBox.SelectedIndexChanged += SearchFieldComboBox_SelectedIndexChanged;
            Podgotovka();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Sprav sprav = new Sprav();
            sprav.ShowDialog();
        }

        private void CreateCardButton_Click(object sender, EventArgs e)
        {
            var book = Program.db.book.FirstOrDefault(b => b.ISBN == ISBNtb.Text);
            if (book == null)
            {
                MessageBox.Show("Книга не найдена.");
                return;
            }

            var autor = Program.db.autor.FirstOrDefault(a => a.kautor == book.kautor);
            var genre = Program.db.genre.FirstOrDefault(g => g.kgenre == book.kgenre);
            var izd = Program.db.izd.FirstOrDefault(i => i.kizd == book.kizd);
            var exList = Program.db.ex.Where(s => s.INV == book.INV).ToList();

            string autorFIO = $"{autor.surname.Replace("\n", " ").Replace("\r", " ").Trim()} " +
                  $"{autor.name.Replace("\n", " ").Replace("\r", " ").Trim()} " +
                  $"{autor.otches.Replace("\n", " ").Replace("\r", " ").Trim()}";
            string genreName = genre?.namegenre.Replace("\n", " ").Replace("\r", " ").Trim() ?? "";
            string izdName = izd?.nameizd.Replace("\n", " ").Replace("\r", " ").Trim() ?? "";
            string year = book.year.ToString().Replace("\n", " ").Replace("\r", " ").Trim();
            string pages = book.st.ToString().Replace("\n", " ").Replace("\r", " ").Trim();
            string lang = book.lang.Replace("\n", " ").Replace("\r", " ").Trim();
            string dop = book.dop;
            string isbn = book.ISBN.Replace("\n", " ").Replace("\r", " ").Trim();
            string mest = exList.FirstOrDefault()?.mest.Replace("\n", " ").Replace("\r", " ").Trim() ?? "—";
            int count = exList.Count;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Сохранить карточку";
            sfd.Filter = "Word документ (*.docx)|*.docx";
            sfd.FileName = $"{book.name}.docx";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                Word.Application wordApp = new Word.Application();
                Word.Document doc = wordApp.Documents.Add();
                Word.Paragraph para = doc.Content.Paragraphs.Add();
                Word.Range range = para.Range;

                // Создаём таблицу с одной строкой и одной ячейкой
                Word.Table table = doc.Tables.Add(range, 1, 1);
                table.Borders.Enable = 1;
                table.PreferredWidthType = Word.WdPreferredWidthType.wdPreferredWidthPoints;
                table.PreferredWidth = wordApp.CentimetersToPoints(12); // ширина 12 см
                foreach (Word.Row row in table.Rows)
                {
                    foreach (Word.Cell c in row.Cells)
                    {
                        c.TopPadding = wordApp.CentimetersToPoints(0.3f);
                        c.BottomPadding = wordApp.CentimetersToPoints(0.3f);
                        c.LeftPadding = wordApp.CentimetersToPoints(0.5f);
                        c.RightPadding = wordApp.CentimetersToPoints(0.5f);
                    }
                }



                Word.Range cellRange = table.Cell(1, 1).Range;
                cellRange.Font.Name = "Times New Roman";
                cellRange.Font.Size = 12;
                cellRange.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                cellRange.ParagraphFormat.SpaceAfter = 6;
                cellRange.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceSingle;
                cellRange.ParagraphFormat.FirstLineIndent = wordApp.CentimetersToPoints(1); // красная строка

                // Формируем текст карточки
                string cardText =
                    $"{autorFIO}.\n" +
                    $"{book.name} / {autorFIO}. — {izdName}, {year}. — {pages} с.\n" +
                    $"{count} .экз\n"+
                    $"ISBN {isbn}\n" +
                    $"Жанр: {genreName}";

                if (!string.IsNullOrWhiteSpace(dop))
                {
                    dop = book.dop.Replace("\n", " ").Replace("\r", " ").Trim();
                    cardText += $"\nДополнительная информация:\n{dop}";
                }

                if (exList.Any())
                {
                    
                    foreach (var ex in exList)
                    {
                        
                        string coastText = ex.coast.HasValue ? ex.coast.Value.ToString("N2") : "";
                        cardText +=
                            $"\nINV: {ex.INV}\n" +
                            $"Дата поступления: {ex.date.ToShortDateString()}                                       {mest}\n" +
                            $"Стоимость: {coastText} руб.";
                    }
                }
                cellRange.ParagraphFormat.SpaceAfter = 0;
                cellRange.ParagraphFormat.SpaceBefore = 0;
                cellRange.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceSingle;
                cellRange.ParagraphFormat.FirstLineIndent = wordApp.CentimetersToPoints(1);
                cellRange.Text = cardText;

                doc.SaveAs2(sfd.FileName);
                doc.Close();
                wordApp.Quit();

                MessageBox.Show("Карточка успешно сохранена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании карточки: " + ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            adminVspm adminVspm = new adminVspm();
            adminVspm.ShowDialog();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Hide(); // скрываем текущую форму
            Program.IsAdmin = false; // сбрасываем флаг
            log loginForm = new log();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                MainForm newMainForm = new MainForm();
                newMainForm.Show();
            }
            else
            {
                Application.Exit(); // если пользователь закрыл форму входа
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (initialGridWidth <= 0 || dataGridView2.Columns.Count == 0) return;

            float scaleX = dataGridView2.ClientSize.Width / initialGridWidth;

            foreach (DataGridViewColumn col in dataGridView2.Columns)
            {
                if (initialColumnWidths.ContainsKey(col.Name))
                {
                    col.Width = (int)(initialColumnWidths[col.Name] * (scaleX));
                }
            }
            Range.Left = (this.ClientSize.Width - Range.Width-480) / 2;
            label1.Left = (this.ClientSize.Width - label1.Width-480) / 2;

        }




    }
}
