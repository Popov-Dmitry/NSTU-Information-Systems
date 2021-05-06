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
        private DataTable dataTableWorkers; //таблица workers из базы данных
        private DataTable dataTableCars; //таблица cars из базы данных
        
        public Form5()
        {
            InitializeComponent();
        }
        
        public Form5(Form1 form1) //перегруженный конструктор принимающий в параметры объект класса Form1
        {
            InitializeComponent();
            this.form1 = form1;
            
            try
            {
                NpgsqlConnection connection = new NpgsqlConnection(connectionString); // попытка создать объект класса NpgsqlConnection, принемающего в конструктор строку подключения
                NpgsqlCommand selectTableCommand1 = new NpgsqlCommand("SELECT * FROM workers;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы workers
                NpgsqlCommand selectTableCommand2 = new NpgsqlCommand("SELECT * FROM cars;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы cars
                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(selectTableCommand1); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataTableWorkers = new DataTable(); //создание объекта класса DataTable
                dataAdapter.Fill(dataTableWorkers); //заполнение объекта класса DataTable данными из таблицы 
                dataAdapter = new NpgsqlDataAdapter(selectTableCommand2); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataTableCars = new DataTable(); //создание объекта класса DataTable
                dataAdapter.Fill(dataTableCars); //заполнение объекта класса DataTable данными из таблицы 
                
                var workersJoinCars = from workers in dataTableWorkers.AsEnumerable()
                    join cars in dataTableCars.AsEnumerable() on workers["car_id"] equals cars["id"]
                    select new
                    {
                        id = cars["id"],
                        registrationNumber = cars["registration_number"]
                    }; //join таблиц workers и cars с выборкой столбцов cars["id"] и cars["registration_number"]
                workersJoinCars = workersJoinCars.GroupBy(x => x.registrationNumber).Select(g => g.First()); //удаление одинаковых строк

                foreach (var car in workersJoinCars) //цикл перебора всех строк из workersJoinCars
                {
                    treeView1.Nodes.Add(new TreeNode(car.registrationNumber.ToString())); //добавление в treeView1 узла с текстом регистрационного номера машины
                }
            }
            catch (PostgresException exception) //в случае возникновения исключения PostgresException
            {
                Console.WriteLine(exception); //распечатать информацию в консоль
            }
        }

        private void button1_Click(object sender, EventArgs e) //обработчик события нажатия на кнопку "Назад"
        {
            form1.Show(); //показать форму 1
            Hide(); //скрыть форму 5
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
                }; //join таблиц workers и cars с выборкой столбцов workers["id"], workers["first_name"], workers["last_name"] и workers["specialty"]
            listBox1.Items.Clear(); //удаление всех элементов из listBox1
            foreach (var worker in workersJoinCars) //цикл перебора всех строк из workersJoinCars
            {
                listBox1.Items.Add(worker.firstName + " " + worker.lastName + " (" + worker.specialty + ")"); //добавление элемента в listBox1 с текстои имени, фамилии работника и его специальности
            }
            
        }
    }
}