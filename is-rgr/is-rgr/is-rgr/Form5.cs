using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Npgsql;

namespace is_rgr
{
    public partial class Form5 : Form
    {
        private Form1 form1;
        private String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;"; //строка, содержащая параметры для подключения к базе данных
        private DataTable dataTableWorkers;
        private DataTable dataTableCars;
        
        public Form5()
        {
            InitializeComponent();
        }
        
        public Form5(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
            
            try
            {
                NpgsqlConnection connection = new NpgsqlConnection(connectionString);
                NpgsqlCommand selectTableCommand1 = new NpgsqlCommand("SELECT * FROM workers;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                NpgsqlCommand selectTableCommand2 = new NpgsqlCommand("SELECT * FROM cars;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(selectTableCommand1); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataTableWorkers = new DataTable();
                dataAdapter.Fill(dataTableWorkers); //заполнение объекта класса DataAdapter данными из таблицы 
                dataAdapter = new NpgsqlDataAdapter(selectTableCommand2); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataTableCars = new DataTable();
                dataAdapter.Fill(dataTableCars); //заполнение объекта класса DataAdapter данными из таблицы 
                
                var workersJoinCars = from workers in dataTableWorkers.AsEnumerable()
                    join cars in dataTableCars.AsEnumerable() on workers["car_id"] equals cars["id"]
                    select new
                    {
                        id = cars["id"],
                        registrationNumber = cars["registration_number"],
                        firstName = workers["first_name"],
                        lastName = workers["last_name"],
                        specialty = workers["specialty"]
                    };
                workersJoinCars = workersJoinCars.GroupBy(x => x.registrationNumber).Select(g => g.First());

                foreach (var car in workersJoinCars)
                {
                    treeView1.Nodes.Add(new TreeNode(car.registrationNumber.ToString()));
                }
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
            var workersJoinCars = from workers in dataTableWorkers.AsEnumerable()
                join cars in dataTableCars.AsEnumerable() on workers["car_id"] equals cars["id"] 
                where cars["registration_number"].Equals(e.Node.Text)
                select new
                {
                    id = workers["id"],
                    firstName = workers["first_name"],
                    lastName = workers["last_name"],
                    specialty = workers["specialty"]
                };
            listBox1.Items.Clear();
            foreach (var worker in workersJoinCars)
            {
                listBox1.Items.Add(worker.firstName + " " + worker.lastName + " (" + worker.specialty + ")");
            }
            
        }
    }
}