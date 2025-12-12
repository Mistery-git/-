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
    public partial class IzdDobav : Form
    {
        public IzdDobav()
        {
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            DialogResult = DialogResult.OK;
        } 
        public izd CurrentIzd { get; set; } // null — добавление, не null — редактирование
        private void IzdDobav_Load(object sender, EventArgs e)
        {
            
            this.izdTableAdapter.Fill(this.bibliotekaDataSet1.izd);

            if (CurrentIzd != null)
            {
                kizdTextBox.Text = CurrentIzd.kizd.ToString();
                kizdTextBox.Enabled = false; // ID нельзя менять при редактировании
                nameizdTextBox.Text = CurrentIzd.nameizd;
                adresTextBox.Text = CurrentIzd.adres;
                label1.Text = "Редактировать издательство";
            }
            else
            {
                kizdTextBox.Text = string.Empty;
                nameizdTextBox.Text = string.Empty;
                adresTextBox.Text = string.Empty;
                kizdTextBox.Enabled = true; // при добавлении ID вводится вручную
                label1.Text = "Добавить издательство";
            }
        }
       
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(nameizdTextBox.Text))
                {
                    MessageBox.Show("Введите название издательства.");
                    return;
                }

                if (!int.TryParse(kizdTextBox.Text, out int kizd))
                {
                    MessageBox.Show("Некорректный код издательства.");
                    return;
                }

                if (CurrentIzd == null)
                {
                    // Проверка на уникальность kizd
                    if (Program.db.izd.Any(i => i.kizd == kizd))
                    {
                        MessageBox.Show("Издательство с таким кодом уже существует.");
                        return;
                    }

                    // Добавление
                    izd newIzd = new izd
                    {
                        kizd = kizd,
                        nameizd = nameizdTextBox.Text,
                        adres = adresTextBox.Text
                    };
                    Program.db.izd.Add(newIzd);
                }
                else
                {
                    // Редактирование
                    CurrentIzd.nameizd = nameizdTextBox.Text;
                    CurrentIzd.adres = adresTextBox.Text;
                    // kizd не меняется — поле заблокировано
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
