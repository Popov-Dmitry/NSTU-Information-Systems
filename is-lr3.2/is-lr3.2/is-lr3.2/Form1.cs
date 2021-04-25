using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mono.Security;
using Npgsql;

namespace is_lr3._2
{
    public partial class Form1 : Form
    {
        
        private String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;"; //строка, содержащая параметры для подключения к базе данных
        private NpgsqlConnection connection;
        private String selectDbQuery = "SELECT datname From pg_database WHERE datistemplate=false;";
        private String selectTableQuery = "select table_name from information_schema.tables where table_schema = 'public';";
        private NpgsqlDataAdapter dataAdapter;
        private DataSet dataSet;
        private List<int> dbNameNodes = new List<int>(); //список индексов узлов с именами баз данных
        public Form1()
        {
            InitializeComponent();
            
            try
            {
                connection = new NpgsqlConnection(connectionString); //попытка создать объект класса NpgsqlConnection, в конструктор принимает строку соединения
                NpgsqlCommand selectDbCommand = new NpgsqlCommand(selectDbQuery, connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                dataAdapter = new NpgsqlDataAdapter(selectDbCommand); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataSet = new DataSet(); //создание объекта класса DataSet
                dataAdapter.Fill(dataSet); //заполнение объекта класса DataAdapter данными из таблицы  
                int i = 0; //счетчик
                foreach (DataRow row in dataSet.Tables[0].Rows) //перебор всех строк из dataSet
                {
                    treeView1.Nodes.Add(new TreeNode(row["datname"].ToString())); //заполнение treeView1 данными из dataAdapter 
                    dbNameNodes.Add(i); //запоминаем индекс узла с названием базы данных
                    i++; //инкремент счетчика
                }
            }
            catch(PostgresException exception) //если возникло исключение при создании объекта класса NpgsqlConnection
            {
                Console.WriteLine(exception); //распечатывается информация об исключении в консоль
            }
        }

        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e) //обработчик события двойного щелчка мыши по узлу treeView1
        {
            if (dbNameNodes.Contains(e.Node.Index)) //проверка на нажатие по узлу содержащему имя базы данных
            {
                NpgsqlCommand selectTableCommand = new NpgsqlCommand(selectTableQuery, connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех баз данных
                dataAdapter = new NpgsqlDataAdapter(selectTableCommand); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataSet = new DataSet(); //создание объекта класса DataSet
                dataAdapter.Fill(dataSet); //заполнение объекта класса DataAdapter данными из dataSet  
                foreach (DataRow row in dataSet.Tables[0].Rows) //перебор всех строк из dataSet
                {
                    treeView1.Nodes[e.Node.Index].Nodes.Add(new TreeNode(row["table_name"].ToString())); //заполнение treeView1 данными с именами таблиц
                }
            }
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e) //обработчик события щелчка мыши по узлу treeView1
        {
            if (!dbNameNodes.Contains(e.Node.Index)) //проверка на нажатие по узлу не содержащему имя базы данных (содержащему имя таблицы)
            {
                NpgsqlCommand selectTableCommand = new NpgsqlCommand("SELECT * FROM " + e.Node.Text, connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                dataAdapter = new NpgsqlDataAdapter(selectTableCommand); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataSet = new DataSet(); //создание объекта класса DataSet
                dataAdapter.Fill(dataSet); //заполнение объекта класса DataAdapter данными из таблицы 
                dataGridView1.DataSource = dataSet.Tables[0]; //заполнение dataGridView1 данными из таблицы  
            }
        }
    }
}