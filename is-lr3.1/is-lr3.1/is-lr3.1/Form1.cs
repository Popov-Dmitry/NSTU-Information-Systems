using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;
using Mono.Security;

namespace is_lr3._1
{
    public partial class Form1 : Form
    {
        
        private String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;"; //строка, содержащая параметры для подключения к базе данных
        private NpgsqlConnection connection;
        private String selectQuery = "SELECT * FROM students;";
        private NpgsqlDataAdapter dataAdapter;
        private DataSet dataSet;
        public Form1()
        {
            InitializeComponent();
            
            try
            {
                connection = new NpgsqlConnection(connectionString); //попытка создать объект класса NpgsqlConnection, в конструктор принимает строку соединения
                NpgsqlCommand selectCommand = new NpgsqlCommand(selectQuery, connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                dataAdapter = new NpgsqlDataAdapter(); //создание объекта класса NpgsqlDataAdapter с использованием конструктора без параметров
                dataAdapter.SelectCommand = selectCommand; //установка свойства SelectCommand объекта класса DataSet с командой выборки всех данных из таблицы
                dataSet = new DataSet(); //создание объекта класса DataSet
                dataAdapter.Fill(dataSet); //заполнение объекта класса DataAdapter данными из таблицы  
                dataGridView1.DataSource = dataSet.Tables[0]; //заполнение dataGridView1 данными из таблицы  
            }
            catch(PostgresException exception) //если возникло исключение при создании объекта класса NpgsqlConnection
            {
                Console.WriteLine(exception); //распечатывается информация об исключении в консоль
            }
            
        }

        private void button1_Click(object sender, EventArgs e) //обработчик нажатия на кнопку "Обновить данные в БД"
        {
            var changedRows = ((DataTable)dataGridView1.DataSource).GetChanges(DataRowState.Modified); //получаем изменения в таблице
            if (changedRows != null) //если изменения есть
            {
                listBox1.Items.Clear(); //очищаем список от прошлых изменений
                foreach (DataRow row in changedRows.Rows) //цикл перебора всех измененных строк
                {
                    listBox1.Items.Add(row["id"].ToString()); //добавление id измененной строки в listBox
                    dataAdapter.UpdateCommand =
                        new NpgsqlCommand(
                            "UPDATE students SET name = '" + row["name"] + "', surname = '" + row["surname"] + "', group_name = '" + 
                            row["group_name"] + "', avg_score = " + row["avg_score"] + " WHERE id = " + row["id"] + ";", connection); //установка свойства UpdateCommand объекта класса DataSet с командой обновления записи в таблице
                    dataAdapter.Update(dataSet.Tables[0]); //обновление данных в таблице БД
                }
            }
            else //если изменений нет
            {
                MessageBox.Show("Нет изменений для обновления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); //вывести об этом сообщение
            }
        }
    }
}