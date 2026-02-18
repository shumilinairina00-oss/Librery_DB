using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
//-------------- Подключить библиотеку для работы с БД ---------------------------------
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;




namespace Библиотека1
{
    public partial class Выданные_книги : Form
    {
        public Выданные_книги()
        {
            InitializeComponent();
        }
        OleDbConnection con;    //Строка соединения с БД
        OleDbCommand SqlCom;    //Переменная для Sql-запросов
        OleDbCommand SqlComV;   //Врачи
        OleDbCommand SqlComP;   //Пациенты
        DataTable DT;           //Таблица для хранения результатов запроса
        OleDbDataAdapter DA;    // Адаптер для заполнения таблицы после запроса
        bool ifcon = false;     //Флаг срединения с базой данных  
        private int currentIssuedBookId = -1;
        private int currentReaderId = -1;

        private void ShowVP()
        {
            //Вывод списка Название книги в ComboBox1 и кодов в ComboBox2

            SqlComV = new OleDbCommand("SELECT * FROM [Книги]", con);
            OleDbDataReader dataReaderV = SqlComV.ExecuteReader();     //Создать объект для чтения и выполнить команду
                                                                       //Таблица прочитана в dataReaderV (виртуальная таблица)
            ComboBox1.Items.Clear();    //Очистка списка ComboBox1 (Названия книг)
            ComboBox2.Items.Clear();    //Очистка списка ComboBox2 (Коды книг)
            while (dataReaderV.Read())  //Пока не конец виртуальной таблицы
            {
                ComboBox1.Items.Add(dataReaderV.GetValue(1)); // Название книг
                ComboBox2.Items.Add(dataReaderV.GetValue(0)); //Код книги
            }
            dataReaderV.Close();    //Закрыть объект чтения

            //Вывод списка ФИО Читателей в ComboBox3 и кодов в ComboBox4
            SqlComP = new OleDbCommand("SELECT * FROM [Читатели]", con);
            OleDbDataReader dataReaderP = SqlComP.ExecuteReader();
            ComboBox3.Items.Clear();
            ComboBox4.Items.Clear();
            while (dataReaderP.Read())
            {
                ComboBox3.Items.Add(dataReaderP.GetValue(1) + " " + dataReaderP.GetValue(2) + " " + dataReaderP.GetValue(3)); // Фамилия Имя Отчество
                ComboBox4.Items.Add(dataReaderP.GetValue(0)); //Код читателя
            }
            dataReaderP.Close();
            //Исходная установка указателей списков
            ComboBox1.SelectedIndex = -1;
            ComboBox2.SelectedIndex = -1;
            ComboBox3.SelectedIndex = -1;
            ComboBox4.SelectedIndex = -1;
        }
        private void ShowList()
        {
            //Вывод списка в таблицу DataGridView  
            DT = new DataTable();  //Создаем заново таблицу       
            SqlCom.ExecuteNonQuery(); //Выполняем запрос
            DA = new OleDbDataAdapter(SqlCom); //Через адаптер получаем результаты запроса
            DA.Fill(DT); // Заполняем таблицу результами
            DataGridView1.DataSource = DT; // Привязываем DataGridView1 к источнику данных
            DataGridView1.Columns[0].Visible = false;    //Код выданные_книги
            //DataGridView1.Columns[10].Visible = false;  //Код книги невидимый
            //DataGridView1.Columns[11].Visible = false;  //Код читателя невидимый
        }

        private void ClearAll()
        {
            // Процедура очистки текстовых полей
            textBox1.Clear();
            TextBox6.Clear();

            ComboBox1.SelectedIndex = -1;
            ComboBox2.SelectedIndex = -1;
            ComboBox3.SelectedIndex = -1;
            ComboBox4.SelectedIndex = -1;

            DateTimePicker1.Value = DateTime.Today;

            dateTimePicker2.Value = DateTime.Today.AddDays(14); // дата возврата по умолчанию +14 дней

            //СБРОС: текущего ID
            currentIssuedBookId = -1;
            currentReaderId = -1;


        }
        private bool IfNull()
        {
            //Функция определения некорректных данных
            int ncombo1 = ComboBox1.SelectedIndex;
            int ncombo2 = ComboBox3.SelectedIndex;

            // Проверяем то, что действительно используется в добавлении
            if ((ncombo1 < 0) || (ncombo2 < 0))
            {
                MessageBox.Show("Не выбрана Книга или Читатель!", "КОНТРОЛЬ ДАННЫХ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
            }
            else
            {
                return false;  //Все данные корректные!            
            }

        }
        private void Выданные_книги_Load(object sender, EventArgs e)
        {
            //Загрузка таблицы ОБРАЩЕНИЯ
            try
            {
                con = new OleDbConnection("Provider=Microsoft.ACE.Oledb.12.0;Data Source=libreri.accdb");
                con.Open();     //Открыть базу данных
                ifcon = true;   //Флаг поднят. Соединение с базой данных прошло успешно.          
                ShowVP();       //Вызов процедуры формирования списков врачей и пациентов
                                // Указываем строку запроса и привязываем к соединению
                SqlCom = new OleDbCommand("SELECT Выданные_книги.ID_Книги,Выданные_книги.ID_Читателя,Выданные_книги.Дата_выдачи, Выданные_книги.Дата_возврата," +
                    "Книги.Название,Читатели.Фамилия, Читатели.Имя, Читатели.Отчество " +
                    "FROM Выданные_книги, Книги, Читатели " +
                    "WHERE Выданные_книги.ID_Книги = Книги.ID_Книги AND Выданные_книги.ID_Читателя = Читатели.ID_Читателя ORDER BY Выданные_книги.Дата_выдачи, Читатели.Фамилия", con);
                ShowList(); //Вызов процедуры пручения списка обращений

            }
            catch (System.Exception err)
            {
                MessageBox.Show(err.Message, "ОШИБКА ДОСТУПА К БАЗЕ ДАННЫХ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Обращения_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ifcon) con.Close(); //Закрыть базу данных, если она была успешно открыта
        }
        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DataGridView1.Rows.Count > 1) //таблица не пустая! Первая строка - это заголовок
            {
                //Копирование строки DataGridView в текстовые поля
                int i = DataGridView1.CurrentRow.Index; //Номер выбранной строки в DataGridView1
                string kod = "";
                if ((i >= 0) && (i < DataGridView1.Rows.Count - 1)) //Выделена строка в пределах таблицы
                {
                    //Установка курсора на нужную строку в списке книги
                    kod = DataGridView1[0, i].Value.ToString(); //Код книги
                    int j = 0;
                    int k = -1;
                    while (j < ComboBox2.Items.Count)
                    {
                        if (Convert.ToString(ComboBox2.Items[j]) == kod)
                        {
                            k = j;
                            break;
                        }
                        j = j + 1;
                    }
                    ComboBox1.SelectedIndex = k;
                    // Установка курсора на нужную строку в списке читателей
                    kod = DataGridView1[1, i].Value.ToString(); //Код читателя
                    j = 0;
                    k = -1;
                    while (j < ComboBox4.Items.Count)
                    {
                        if (Convert.ToString(ComboBox4.Items[j]) == kod)
                        {
                            k = j;
                            break;
                        }
                        j = j + 1;
                    }
                    ComboBox3.SelectedIndex = k;
                    //Установка курсора на нужную дату в календаре
                    DateTimePicker1.Value = Convert.ToDateTime(DataGridView1[2, i].Value);
                    TextBox6.Text = DataGridView1[0, i].Value.ToString();    //Скрытое поле для хранения id книг
                    textBox1.Text = DataGridView1[1, i].Value.ToString();   //Скрытое поле для хранения id читателей
                    
                }
            }
            else
            {
                MessageBox.Show("Таблица пустая!", "РАБОТА С ТАБЛИЦЕЙ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }




        private void Button4_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void Button1_Click(object sender, EventArgs e)
        {

            // Добавить
            if (!IfNull())
            {
                int v = ComboBox1.SelectedIndex;
                ComboBox2.SelectedIndex = v;
                int idk = Convert.ToInt32(ComboBox2.SelectedItem);

                int p = ComboBox3.SelectedIndex;
                ComboBox4.SelectedIndex = p;
                int idch = Convert.ToInt32(ComboBox4.SelectedItem);

                DateTime dat_v = DateTimePicker1.Value;
                DateTime dat_vos = dateTimePicker2.Value; // используем значение из dateTimePicker2

                string dat_v_str = dat_v.ToString("dd.MM.yyyy");
                string dat_vos_str = dat_vos.ToString("dd.MM.yyyy"); // отдельная дата возврата

                // ПРОВЕРКА: выводим в сообщении какие даты будут сохранены
                MessageBox.Show($"Будет сохранено:\nДата выдачи: {dat_v_str}\nДата возврата: {dat_vos_str}",
                    "ПРОВЕРКА ДАТ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                OleDbCommand SqlCom1 = new OleDbCommand();
                SqlCom1.CommandText = "INSERT INTO [Выданные_книги] (ID_Книги, ID_Читателя, Дата_выдачи, Дата_возврата)" +
                    " VALUES(@idk, @idch, @dat_v, @dat_vos)";
                SqlCom1.Parameters.Clear();
                SqlCom1.Parameters.AddWithValue("@idk", idk);
                SqlCom1.Parameters.AddWithValue("@idch", idch);
                SqlCom1.Parameters.AddWithValue("@dat_v", dat_v_str);
                SqlCom1.Parameters.AddWithValue("@dat_vos", dat_vos_str); //  передаем дату возврата из dateTimePicker2

                SqlCom1.Connection = con;
                SqlCom1.ExecuteNonQuery();
                ShowList();
                ShowVP();
                ClearAll();
                MessageBox.Show("Запись добавлена.", "ДОБАВЛЕНИЕ ЗАПИСИ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void Button2_Click(object sender, EventArgs e)
        {

            //Изменить
            if ((TextBox6.Text.Trim() == "") || (textBox1.Text.Trim() == ""))
                MessageBox.Show("Выберите строку в таблице или нажмите ДОБАВИТЬ.",
                    "ОШИБКА В ОПЕРАЦИИ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (!IfNull())
                {
                    //int k = ComboBox1.SelectedIndex;    //Получить номер строки в списке книг
                    //ComboBox2.SelectedIndex = k;        //Установить курсор на тот же номер строки в списке кодов книг
                    //int idk = Convert.ToInt32(ComboBox2.SelectedItem);  //Получить код книги
                    //int ch = ComboBox3.SelectedIndex;    //Получить номер строки в списке читателей
                    //ComboBox4.SelectedIndex = ch;    //Установить курсор на тот же номер строки в списке кодов читателей
                    //int idch = Convert.ToInt32(ComboBox4.SelectedItem);  //Получить код читателя
                    DateTime dat_v = DateTimePicker1.Value;
                    DateTime dat_vos = dateTimePicker2.Value; // значение из dateTimePicker2

                    string dat_v_str = dat_v.ToString("dd.MM.yyyy");
                    string dat_vos_str = dat_vos.ToString("dd.MM.yyyy"); //отдельная дата возврата

                    // ПРОВЕРКА: выводим в сообщении какие даты будут сохранены
                    MessageBox.Show($"Будет сохранено:\nДата выдачи: {dat_v_str}\nДата возврата: {dat_vos_str}",
                        "ПРОВЕРКА ДАТ", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    OleDbCommand SqlCom1 = new OleDbCommand();
                    SqlCom1.CommandText = "UPDATE [Выданные_книги] SET Дата_выдачи = @dat_v, Дата_возврата = @dat_vos "
                       + "WHERE ID_Книги = @idk AND ID_Читателя = @idch";
                    SqlCom1.Parameters.Clear();
                    //SqlCom1.Parameters.AddWithValue("@v", idk);
                    //SqlCom1.Parameters.AddWithValue("@p", idch);
                    SqlCom1.Parameters.AddWithValue("@dat_v", dat_v_str);
                    SqlCom1.Parameters.AddWithValue("@dat_vos", dat_vos_str); //  передаем дату возврата из dateTimePicker2
                    SqlCom1.Parameters.AddWithValue("@idk", TextBox6.Text);
                    SqlCom1.Parameters.AddWithValue("@idch", textBox1.Text);

                    SqlCom1.Connection = con;
                    SqlCom1.ExecuteScalar(); //Выполняем запрос
                    ShowList();
                    ShowVP();
                    // ClearAll();
                    MessageBox.Show("Изменения сохранены.", "ИЗМЕНЕНИЕ ЗАПИСИ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        

        private void Button3_Click(object sender, EventArgs e)
        {

            //Удалить
            if (TextBox6.Text.Trim() == "")
            {
                MessageBox.Show("Выберите строку для удаления!",
                    "ОШИБКА В ОПЕРАЦИИ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                OleDbCommand SqlCom1 = new OleDbCommand();
                SqlCom1.CommandText = "DELETE FROM [Выданные_книги] WHERE ID_Книги = @idk";
                SqlCom1.Parameters.Clear();
                SqlCom1.Parameters.AddWithValue("@idk", TextBox6.Text);
                SqlCom1.Connection = con;
                SqlCom1.ExecuteScalar(); //Выполняем запрос
                ShowList();
                MessageBox.Show("Запись удалена.", "УДАЛЕНИЕ ЗАПИСИ",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            // При изменении даты выдачи автоматически устанавливаем дату возврата +14 дней
            dateTimePicker2.Value = DateTimePicker1.Value.AddDays(14);
        }
    }
}


