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
    public partial class IzdSprav : Form
    {
        public IzdSprav()
        {
            InitializeComponent();
        }

        private void IzdSprav_Load(object sender, EventArgs e)
        {
           
            if (!Program.IsAdmin)
            {
                Del.Enabled = false;
                button2.Enabled = false;
                button1.Enabled = false;
                // и другие кнопки, если нужно
            }
            this.izdTableAdapter.Fill(this.bibliotekaDataSet1.izd);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            IzdDobav izdDobav = new IzdDobav();
            DialogResult dr = izdDobav.ShowDialog();

            if (dr == DialogResult.OK)
            {
                podgotovka();
            }
        }
        List<izd> lst = new List<izd>();
        public void podgotovka()
        {
            lst = Program.db.izd.ToList();
            this.izdTableAdapter.Fill(this.bibliotekaDataSet1.izd);
        }
        private void Del_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите издательство для удаления.");
                return;
            }

            int kizd = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["kizd"].Value);
            var selectedIzd = Program.db.izd.FirstOrDefault(i => i.kizd == kizd);

            if (Program.db.book.Any(b => b.kizd == kizd))
            {
                MessageBox.Show("Невозможно удалить: издательство используется в книге.");
                return;
            }

            DialogResult result = MessageBox.Show($"Удалить издательство '{selectedIzd.nameizd}'?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Program.db.izd.Remove(selectedIzd);
                Program.db.SaveChanges();
                podgotovka();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите издательство для редактирования.");
                return;
            }

            int kizd = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["kizd"].Value);
            var selectedIzd = Program.db.izd.FirstOrDefault(i => i.kizd == kizd);

            if (selectedIzd == null)
            {
                MessageBox.Show("Издательство не найдено.");
                return;
            }

            IzdDobav izdDobav = new IzdDobav();
            izdDobav.CurrentIzd = selectedIzd;

            DialogResult dr = izdDobav.ShowDialog();
            if (dr == DialogResult.OK)
            {
                podgotovka();
            }
        }
    }
}
