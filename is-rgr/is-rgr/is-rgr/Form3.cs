using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Npgsql;

namespace is_rgr
{
    public partial class Form3 : Form
    {
        private Form1 form1;
        private String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;"; //строка, содержащая параметры для подключения к базе данных
        private DataTable dataTableRepairs; //таблица repairs из базы данных
        private DataTable dataTableType; //таблица type из базы данных
        private DataTable dataTableCars; //таблица cars из базы данных
        
        public Form3()
        {
            InitializeComponent();
        }
        
        public Form3(Form1 form1) //перегруженный конструктор принимающий в параметры объект класса Form1
        {
            InitializeComponent();
            this.form1 = form1;

            try
            {
                NpgsqlConnection connection = new NpgsqlConnection(connectionString); // попытка создать объект класса NpgsqlConnection, принемающего в конструктор строку подключения
                NpgsqlCommand selectTableCommand1 = new NpgsqlCommand("SELECT * FROM repairs;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы repairs
                NpgsqlCommand selectTableCommand2 = new NpgsqlCommand("SELECT * FROM type;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы type
                NpgsqlCommand selectTableCommand3 = new NpgsqlCommand("SELECT * FROM cars;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы cars
                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(selectTableCommand1); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataTableRepairs = new DataTable(); //создание объекта класса DataTable
                dataTableType = new DataTable(); //создание объекта класса DataTable
                dataTableCars = new DataTable(); //создание объекта класса DataTable
                dataAdapter.Fill(dataTableRepairs); //заполнение объекта класса DataTable данными из таблицы 
                dataAdapter = new NpgsqlDataAdapter(selectTableCommand2); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataAdapter.Fill(dataTableType); //заполнение объекта класса DataTable данными из таблицы 
                dataAdapter = new NpgsqlDataAdapter(selectTableCommand3); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataAdapter.Fill(dataTableCars); //заполнение объекта класса DataTable данными из таблицы 

                var repairsJoinType = from repairs in dataTableRepairs.AsEnumerable()
                    join type in dataTableType.AsEnumerable() on repairs["type_id"] equals type["id"]
                    select new
                    {
                        id = repairs["id"],
                        name = type["name"]
                    }; //join таблиц repairs и type с выборкой столбцов repairs["id"] и type["name"]
                repairsJoinType = repairsJoinType.GroupBy(x => x.name).Select(g => g.First()); //удаление одинаковых строк

                treeView1.Nodes.Add(new TreeNode("Все")); //добавление в treeView1 узла с текстом "Все"
                foreach (var row in repairsJoinType) //цикл перебора всех строк из repairsJoinType
                {
                    treeView1.Nodes[0].Nodes.Add(new TreeNode(row.name.ToString())); //добавление в treeView1 дочернего узла с текстом названия типа ремонтных работ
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
            Hide(); //скрыть форму 3
        }
        
        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e) //обработчик события щелчка мыши по узлу treeView1
        {
            switch (e.Node.Index) //определение по какому узлу treeView1 был произведен клик
            {
                case 0: //если индекс узла 0
                    if (e.Node.Text.Equals("Все")) //и текст узла "Все"
                    {
                        var repairsJoinCars = from repairs in dataTableRepairs.AsEnumerable()
                            join cars in dataTableCars.AsEnumerable() on repairs["car_id"] equals cars["id"]
                            select new
                            {
                                id = repairs["id"],
                                registrationNumber = cars["registration_number"]
                            };
                        
                        label2.Text =
                            "Данная справка подтверждает, что автомобили с нижеперечисленными регистрационными номерами в данный момент находятся в ремонте в автомастерской:\n\n";
                        foreach (var row in repairsJoinCars) //цикл перебора всех строк из repairsJoinCars
                        {
                            label2.Text += row.registrationNumber + "\n";
                        }
                    }
                    else //иначе
                    {
                        var repairsJoinCarsAndType1 = from repairs in dataTableRepairs.AsEnumerable()
                            join cars in dataTableCars.AsEnumerable() on repairs["car_id"] equals cars["id"]
                            join type in dataTableType.AsEnumerable() on repairs["type_id"] equals type["id"] where type["name"].Equals(e.Node.Text)
                            select new
                            {
                                id = repairs["id"],
                                type_name = type["name"],
                                registrationNumber = cars["registration_number"]
                            }; //join таблиц repairs, cars и type с выборкой столбцов repairs["id"], type["name"] и cars["registration_number"]
                        
                        label2.Text = "Данная справка подтверждает, что автомобили с нижеперечисленными регистрационными номерами в данный момент находятся в ремонте в " +
                                      "автомастерской с типом ремонта \"" + e.Node.Text.ToLower() + "\" :\n\n"; //вставка текста справки
                        foreach (var row in repairsJoinCarsAndType1) //цикл перебора всех строк из repairsJoinCarsAndType1
                        {
                            label2.Text += row.registrationNumber + "\n"; //вставка в текст справки регистрационных номеров автомобилей
                        }
                    }
                    break;
                case 1: //если индекс узла 1
                case 2: //или если индекс узла 2
                case 3: //или если индекс узла 3
                    var repairsJoinCarsAndType2 = from repairs in dataTableRepairs.AsEnumerable()
                        join cars in dataTableCars.AsEnumerable() on repairs["car_id"] equals cars["id"]
                        join type in dataTableType.AsEnumerable() on repairs["type_id"] equals type["id"] where type["name"].Equals(e.Node.Text)
                        select new
                        {
                            id = repairs["id"],
                            type_name = type["name"],
                            registrationNumber = cars["registration_number"]
                        }; //join таблиц repairs, cars и type с выборкой столбцов repairs["id"], type["name"] и cars["registration_number"]

                    label2.Text = "Данная справка подтверждает, что автомобили с нижеперечисленными регистрационными номерами в данный момент находятся в ремонте в " +
                                  "автомастерской с типом ремонта \"" + e.Node.Text.ToLower() + "\" :\n\n"; //вставка текста справки
                    foreach (var row in repairsJoinCarsAndType2) //цикл перебора всех строк из repairsJoinCarsAndType2
                    {
                        label2.Text += row.registrationNumber + "\n"; //вставка в текст справки регистрационных номеров автомобилей
                    }
                    break;
            }

            label3.Text = "Дата: " + DateTime.Today; //установка даты выдачи справки
        }
    }
}