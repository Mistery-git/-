using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;
using WindowsFormsApp1.ModelEF;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        public static BibliotekaDB db = new BibliotekaDB();
        public static bool IsAdmin = false;
        [STAThread]
        static void Main()
        {
            if (db.Database.Exists() == false)
            {
                MessageBox.Show("База данных не найдена");
                return;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            log loginForm = new log();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm());
            }

        }
    }
}
