using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Библиотека1
{
    public partial class Отчеты : Form
    {
        public Отчеты()
        {
            InitializeComponent();
        }
        OleDbConnection con;
        OleDbCommand SqlCom;
        OleDbDataReader dataReader;
        OleDbDataReader dataReader2;
        bool ifcon = false;     //Флаг соединения с базой данных  
        bool diagram = true;

        private void Отчеты_Load(object sender, EventArgs e)
        {
            label3.Visible = false;
            try
            {
                con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=libreri.accdb");
                con.Open();     //Открыть базу данных
                ifcon = true;   //Флаг поднят. Соединение с базой данных прошло успешно.                     
            }
            catch (System.Exception err)
            {
                MessageBox.Show(err.Message, "ОШИБКА ДОСТУПА К БАЗЕ ДАННЫХ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Отчеты_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ifcon) con.Close();
        }

        private void Chart1_Click(object sender, EventArgs e)
        {
            diagram = !diagram;
            if (diagram)
                chart1.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            else
                chart1.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            //В этой таблице заказываем две колонки "Книга" и "Доход":
            dt.Columns.Add("Книга");
            dt.Columns.Add("Доход");
            DateTime dat1 = dateTimePicker1.Value;
            DateTime dat2 = dateTimePicker2.Value;
            //Приведение дат к формату dd.mm.yyyy
            //Дата 1
            int d1 = dat1.Day;
            int m1 = dat1.Month;
            int y1 = dat1.Year;
            string dats1 = "";
            if (m1 < 10)
                dats1 = "0" + Convert.ToString(m1) + "/" + Convert.ToString(d1) + "/" + Convert.ToString(y1);
            else
                dats1 = Convert.ToString(m1) + "/" + Convert.ToString(d1) + "/" + Convert.ToString(y1);

            dats1 = "#" + dats1 + "#";

            //Дата 2
            int d2 = dat2.Day;
            int m2 = dat2.Month;
            int y2 = dat2.Year;
            string dats2 = "";
            if (m2 < 10)
                dats2 = "0" + Convert.ToString(m2) + "/" + Convert.ToString(d2) + "/" + Convert.ToString(y2);
            else
                dats2 = Convert.ToString(m2) + "/" + Convert.ToString(d2) + "/" + Convert.ToString(y2);

            dats2 = "#" + dats2 + "#";


            SqlCom = new OleDbCommand(" SELECT  b.ID_Книги, b.Название,b.Стоимость_проката,lb.Дата_возврата FROM Книги b, Выданные_книги lb " +
                "WHERE b.ID_Книги = lb.ID_Книги AND  Дата_возврата >= " + dats1 + " AND Дата_возврата <= " + dats2 +
                " GROUP BY b.ID_Книги, b.Название,b.Стоимость_проката,lb.Дата_возврата", con); 
            dataReader = SqlCom.ExecuteReader();
            long idk;
            Decimal st;
            string naz;
            OleDbCommand SqlCom2 = new OleDbCommand();
            decimal sto = 0.0M;
            bool flag = false;
            while (dataReader.Read())
            {
                flag = true;    //Есть данные за указанный период!
                idk = Convert.ToInt64(dataReader.GetValue(0));  //Код книги
                st = Convert.ToDecimal(dataReader.GetValue(2)); //Стоимость
                sto = sto + st; //Накопление суммы
                //Поиск названия книги по коду
                SqlCom2 = new OleDbCommand("SELECT * FROM Книги WHERE ID_Книги = " + idk, con);
                dataReader2 = SqlCom2.ExecuteReader();
                dataReader2.Read();
                //Получение названия книги
                naz = Convert.ToString(dataReader2.GetValue(1)); // название книги во втором столбце
                dt.Rows.Add(naz, st); //Добавить строку в dt
                dataReader2.Close();
            }
            dataReader.Close();
            label3.Visible = true;

            if (flag)   //Есть ли данные?
            {
                label3.ForeColor = Color.Blue;
                label3.Text = "ОБЩИЙ ДОХОД ОТ ПРОКАТА КНИГ ЗА УКАЗАННЫЙ ПЕРИОД: " + Convert.ToString(sto) + " руб.";
            }
            else
            {
                label3.ForeColor = Color.DarkRed;
                label3.Text = "ОТСУТСТВУЮТ ДАННЫЕ О ПРОКАТЕ КНИГ ЗА УКАЗАННЫЙ ПЕРИОД!";
            }
            DataGridView1.DataSource = dt;  //Привязываем DataGridView1 к источнику данных dt

            //Составленную таблицу указываем в качестве источника данных:
            chart1.DataSource = dt;
            //По горизонтальной оси откладываем названия книг:
            chart1.Series["Series1"].XValueMember = "Книга";
            //По вертикальной оси откладываем доход:
            chart1.Series["Series1"].YValueMembers = "Доход";
            //Название графика (диаграммы):
            chart1.Titles.Clear();  //Очистка названия
            chart1.Titles.Add("Доход от проката книг");
            //Задаем тип диаграммы по умолчанию - столбиковая диаграмма:
            chart1.Series["Series1"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            //Тип диаграммы может быть другим, например: Pie, Line и др.
            // Перечень типов диаграмм можно увидеть в свойствах chart1, далее: series\series1\Diagram\ChartType
            //Задаем цвет диаграммы - Aqua. Рекомендуются цвета: Aqua, LightGreen, Yellow, LightBlue
            chart1.Series["Series1"].Color = Color.Aqua;
        }
    }

    //private void button2_Click(object sender, EventArgs e)
    //{
    //    DataTable dt = new DataTable();
    //    dt.Columns.Add("Читатель");
    //    dt.Columns.Add("Количество книг");

    //    DateTime dat1 = dateTimePicker1.Value;
    //    DateTime dat2 = dateTimePicker2.Value;

    //    string dats1 = dat1.ToString("MM/dd/yyyy");
    //    string dats2 = dat2.ToString("MM/dd/yyyy");

    //    dats1 = "#" + dats1 + "#";
    //    dats2 = "#" + dats2 + "#";

    //    // Запрос для получения активности читателей
    //    SqlCom = new OleDbCommand(@"SELECT в.ID_Читателя, COUNT(*) as Количество 
    //                              FROM [Выданные_книги] в 
    //                              WHERE в.Дата_выдачи >= " + dats1 + " AND в.Дата_выдачи <= " + dats2 +
    //                              " GROUP BY в.ID_Читателя", con);

    //    dataReader = SqlCom.ExecuteReader();
    //    bool flag = false;

    //    while (dataReader.Read())
    //    {
    //        flag = true;
    //        long idч = Convert.ToInt64(dataReader.GetValue(0));
    //        int количество = Convert.ToInt32(dataReader.GetValue(1));

    //        //Поиск ФИО читателя
    //        OleDbCommand cmd = new OleDbCommand("SELECT Фамилия, Имя, Отчество FROM [Читатели] WHERE ID_Читателя = " + idч, con);
    //        dataReader2 = cmd.ExecuteReader();
    //        dataReader2.Read();
    //        string фио = Convert.ToString(dataReader2.GetValue(0)) + " " +
    //                    Convert.ToString(dataReader2.GetValue(1)).Substring(0, 1) + "." +
    //                    Convert.ToString(dataReader2.GetValue(2)).Substring(0, 1) + ".";
    //        dataReader2.Close();

    //        dt.Rows.Add(фио, количество);
    //    }
    //    dataReader.Close();

    //    DataGridView1.DataSource = dt;
    //    chart1.DataSource = dt;
    //    chart1.Series["Series1"].XValueMember = "Читатель";
    //    chart1.Series["Series1"].YValueMembers = "Количество книг";
    //    chart1.Titles.Clear();
    //    chart1.Titles.Add("Активность читателей");
    //    chart1.Series["Series1"].Color = Color.LightBlue;
}
    

