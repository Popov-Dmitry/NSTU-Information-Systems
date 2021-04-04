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

namespace is_lr2._2
{
    public partial class Form1 : Form
    {
        private String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;"; //строка, содержащая параметры для подключения к базе данных
        private NpgsqlConnection connection;
        private String query = "SELECT * FROM students where avg_score > 88.5";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                connection = new NpgsqlConnection(connectionString); //попытка создать объект класса NpgsqlConnection, в конструктор принимает строку соединения
            }
            catch(PostgresException exception) //если возникло исключение при создании объекта класса NpgsqlConnection
            {
                Console.WriteLine(exception); //распечатывается информация об исключении в консоль
                return; //выход из метода
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            connection.Open();
            NpgsqlCommand command = new NpgsqlCommand(query, connection);
            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command); //создание объекта класса NpgsqlDataAdapter, принимающий в конструктор объект класса NpgsqlCommand
            DataSet dataSet = new DataSet(); //создание объекта класса DataSet
            dataAdapter.Fill(dataSet); //заполнение объекта класса DataSet данными из таблицы  
            dataGridView1.DataSource = dataSet.Tables[0]; //заполнение dataGridView1 данными из таблицы  
            connection.Close(); //закрытие соединения с базой данных
        }
    }
}