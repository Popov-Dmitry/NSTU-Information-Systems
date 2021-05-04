using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace is_rgr
{
    public partial class Form2 : Form
    {
        private Form1 form1;
        private String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;"; //строка, содержащая параметры для подключения к базе данных
        private NpgsqlConnection connection;
        private NpgsqlDataAdapter dataAdapter;
        private DataSet dataSet;
        
        public Form2()
        {
            InitializeComponent();
        }
        
        public Form2(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;

            treeView1.Nodes.Add(new TreeNode("cars"));
            treeView1.Nodes.Add(new TreeNode("repairs"));
            treeView1.Nodes.Add(new TreeNode("type"));
            treeView1.Nodes.Add(new TreeNode("workers"));
            
            try
            {
                connection = new NpgsqlConnection(connectionString);
            }
            catch (PostgresException exception)
            {
                Console.WriteLine(exception);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            form1.Show();
            Hide();
        }
        
        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e) //обработчик события щелчка мыши по узлу treeView1
        {
            NpgsqlCommand selectTableCommand = new NpgsqlCommand("SELECT * FROM " + e.Node.Text, connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
            dataAdapter = new NpgsqlDataAdapter(selectTableCommand); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
            dataSet = new DataSet(); //создание объекта класса DataSet
            dataAdapter.Fill(dataSet); //заполнение объекта класса DataAdapter данными из таблицы 
            dataGridView1.DataSource = dataSet.Tables[0]; //заполнение dataGridView1 данными из таблицы  
        }
    }
}