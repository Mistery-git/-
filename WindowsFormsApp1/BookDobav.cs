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

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class BookDobav : Form
    {
        public BookDobav()
        {
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            DialogResult = DialogResult.OK;
        }
        private void BookDobav_Load(object sender, EventArgs e)
        {
            
            this.AutoValidate = AutoValidate.Disable;

            // Загружаем списки (локально)
            var authors = Program.db.autor.ToList();
            var izdList = Program.db.izd.ToList();
            var genres = Program.db.genre.ToList();

            // Настраиваем ComboBox'ы (DisplayMember и ValueMember до DataSource)
            kautorComboBox.DisplayMember = "FullName";
            kautorComboBox.ValueMember = "kautor";
            kautorComboBox.DataSource = authors;
            

            kautorComboBox.DrawMode = DrawMode.OwnerDrawFixed;
            kautorComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            kautorComboBox.DrawItem += (l, k) =>
            {
                if (k.Index < 0) return;

                k.DrawBackground();

                using (Brush brush = new SolidBrush(Color.OldLace)) // фон
                {
                    k.Graphics.FillRectangle(brush, k.Bounds);
                }

                using (Brush textBrush = new SolidBrush(Color.Black)) // цвет текста
                {
                    object item = kautorComboBox.Items[k.Index];
                    string text = item.GetType().GetProperty("FullName")?.GetValue(item)?.ToString() ?? item.ToString();
                    k.Graphics.DrawString(text, kautorComboBox.Font, textBrush, k.Bounds);
                }

                k.DrawFocusRectangle();
            };


            kizdComboBox.DisplayMember = "nameizd";
            kizdComboBox.ValueMember = "kizd";
            kizdComboBox.DataSource = izdList;
            kizdComboBox.DrawMode = DrawMode.OwnerDrawFixed;
            kizdComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            kizdComboBox.DrawItem += (l, k) =>
            {
                if (k.Index < 0) return;

                k.DrawBackground();

                using (Brush brush = new SolidBrush(Color.OldLace)) // фон
                {
                    k.Graphics.FillRectangle(brush, k.Bounds);
                }

                using (Brush textBrush = new SolidBrush(Color.Black)) // цвет текста
                {
                    object item = kizdComboBox.Items[k.Index];
                    string text = item.GetType().GetProperty("nameizd")?.GetValue(item)?.ToString() ?? item.ToString();
                    k.Graphics.DrawString(text, kizdComboBox.Font, textBrush, k.Bounds);
                }

                k.DrawFocusRectangle();
            };

            kgenreComboBox.DisplayMember = "namegenre";
            kgenreComboBox.ValueMember = "kgenre";
            kgenreComboBox.DataSource = genres;
            kgenreComboBox.DrawMode = DrawMode.OwnerDrawFixed;
            kgenreComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            kgenreComboBox.DrawItem += (l, k) =>
            {
                if (k.Index < 0) return;

                k.DrawBackground();

                using (Brush brush = new SolidBrush(Color.OldLace)) // фон
                {
                    k.Graphics.FillRectangle(brush, k.Bounds);
                }

                using (Brush textBrush = new SolidBrush(Color.Black)) // цвет текста
                {
                    object item = kgenreComboBox.Items[k.Index];
                    string text = item.GetType().GetProperty("namegenre")?.GetValue(item)?.ToString() ?? item.ToString();
                    k.Graphics.DrawString(text, kgenreComboBox.Font, textBrush, k.Bounds);
                }

                k.DrawFocusRectangle();
            };

            // Теперь связываем книгу (boo) с bookBindingSource и устанавливаем SelectedValue
            if (boo == null)
            {
                boo = new book();
                bookBindingSource.DataSource = boo;
                label2.Text = "Добавление новой книги";
            }
            else
            {
                bookBindingSource.DataSource = boo;
                label2.Text = "Редактирование книги " + boo.ISBN;

                // Устанавливаем SelectedValue только если совпадающий элемент есть в списке
                if (authors.Any(a => a.kautor == boo.kautor)) kautorComboBox.SelectedValue = boo.kautor;
                if (izdList.Any(i => i.kizd == boo.kizd)) kizdComboBox.SelectedValue = boo.kizd;
                if (genres.Any(g => g.kgenre == boo.kgenre)) kgenreComboBox.SelectedValue = boo.kgenre;

                // Заполняем текстовые поля (если не привязаны)
                yearTextBox.Text = boo.year.ToString();
                langTextBox.Text = boo.lang;
                annotTextBox.Text = boo.annot;
                dopTextBox.Text = boo.dop;
                nameTextBox.Text = boo.name;
                iSBNTextBox.Text = boo.ISBN;
                iSBNTextBox.ReadOnly = true;
                // Загружаем экземпляр, связанный с книгой
                var ex = Program.db.ex.FirstOrDefault(l => l.INV == boo.INV);
                if (ex != null)
                {
                    dateDateTimePicker.Value = ex.date;
                    mestTextBox.Text = ex.mest;
                    coastTextBox.Text = ex.coast.HasValue ? ex.coast.Value.ToString("N2") : "";
                    colvoTextBox.Text = ex.colvo.ToString();
                }
            }
        }

        public ModelEF.book boo { get; set; } = null;

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ex ex = Program.db.ex.FirstOrDefault(n => n.INV == boo.INV);
                if (ex == null)
                {
                    ex = new ex();
                    // Присваиваем поля экземпляра
                    ex.date = dateDateTimePicker.Value;
                    if (string.IsNullOrWhiteSpace(mestTextBox.Text))
                    {
                        MessageBox.Show("Поле 'Место хранения' обязательно.");
                        return;
                    }
                    ex.mest = mestTextBox.Text.Trim();

                    if (!int.TryParse(colvoTextBox.Text, out int colvo))
                    {
                        MessageBox.Show("Некорректное количество.");
                        return;
                    }
                    ex.colvo = colvo;

                    if (!decimal.TryParse(coastTextBox.Text, out decimal coast))
                    {
                        MessageBox.Show("Некорректная стоимость.");
                        return;
                    }
                    ex.coast = coast;

                    Program.db.ex.Add(ex);
                    Program.db.SaveChanges(); // ← теперь всё заполнено
                    boo.INV = ex.INV;
                }
                else
                {
                    // Обновляем существующий экземпляр
                    ex.date = dateDateTimePicker.Value;
                    ex.mest = mestTextBox.Text.Trim();

                    if (!int.TryParse(colvoTextBox.Text, out int colvo))
                    {
                        MessageBox.Show("Некорректное количество.");
                        return;
                    }
                    ex.colvo = colvo;

                    if (!decimal.TryParse(coastTextBox.Text, out decimal coast))
                    {
                        MessageBox.Show("Некорректная стоимость.");
                        return;
                    }
                    ex.coast = coast;
                }

                // Проверка обязательных полей
                if (string.IsNullOrWhiteSpace(nameTextBox.Text) ||
                    string.IsNullOrWhiteSpace(stTextBox.Text) ||
                    string.IsNullOrWhiteSpace(langTextBox.Text) ||
                    string.IsNullOrWhiteSpace(annotTextBox.Text) ||
                    kautorComboBox.SelectedValue == null ||
                    kizdComboBox.SelectedValue == null ||
                    kgenreComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Заполните все обязательные поля: название, страницы, язык, аннотация, автор, издательство, жанр.");
                    return;
                }

                // Присваивание значений
                boo.ISBN = iSBNTextBox.Text;
                boo.name = nameTextBox.Text;
                boo.kautor = Convert.ToInt64(kautorComboBox.SelectedValue);
                boo.kizd = Convert.ToInt32(kizdComboBox.SelectedValue);
                boo.kgenre = Convert.ToInt64(kgenreComboBox.SelectedValue);
                boo.lang = langTextBox.Text.Trim();
                boo.annot = annotTextBox.Text.Trim();
                boo.dop = dopTextBox.Text;

                if (!int.TryParse(yearTextBox.Text, out int year))
                {
                    MessageBox.Show("Некорректный год.");
                    return;
                }
                boo.year = year;

                if (!int.TryParse(stTextBox.Text, out int st))
                {
                    MessageBox.Show("Некорректное количество страниц.");
                    return;
                }
                boo.st = st;

                if (Program.db.book.Find(boo.ISBN) == null)
                    Program.db.book.Add(boo);

                this.Validate();
                bookBindingSource.EndEdit();
                Program.db.SaveChanges();
                MessageBox.Show("Успешно");

                this.Close();
                DialogResult = DialogResult.OK;
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                var errors = dbEx.EntityValidationErrors
                    .SelectMany(s => s.ValidationErrors)
                    .Select(d => $"{d.PropertyName}: {d.ErrorMessage}")
                    .ToList();
                MessageBox.Show("Ошибка валидации:\n" + string.Join("\n", errors));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}
