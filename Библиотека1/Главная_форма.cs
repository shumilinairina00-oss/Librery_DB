using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Библиотека1
{
    public partial class Главная_форма : Form
    {
        public Главная_форма()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void книгиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Книги f = new Книги();
            f.Show();
        }

        private void читателиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Читатели f = new Читатели();
            f.Show();
        }

        private void выданныеКнигиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Выданные_книги f = new Выданные_книги();
            f.Show();
        }

        private void отчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Отчеты f = new Отчеты();
            f.Show();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
