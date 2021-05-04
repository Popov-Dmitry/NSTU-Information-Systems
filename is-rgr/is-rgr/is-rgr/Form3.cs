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
        private DataTable dataTableRepairs;
        private DataTable dataTableType;
        private DataTable dataTableCars;
        
        public Form3()
        {
            InitializeComponent();
        }
        
        public Form3(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;

            try
            {
                NpgsqlConnection connection = new NpgsqlConnection(connectionString);
                NpgsqlCommand selectTableCommand1 = new NpgsqlCommand("SELECT * FROM repairs;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                NpgsqlCommand selectTableCommand2 = new NpgsqlCommand("SELECT * FROM type;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                NpgsqlCommand selectTableCommand3 = new NpgsqlCommand("SELECT * FROM cars;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(selectTableCommand1); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataTableRepairs = new DataTable();
                dataTableType = new DataTable();
                dataTableCars = new DataTable();
                dataAdapter.Fill(dataTableRepairs); //заполнение объекта класса DataTable данными из таблицы 
                dataAdapter = new NpgsqlDataAdapter(selectTableCommand2);
                dataAdapter.Fill(dataTableType);
                dataAdapter = new NpgsqlDataAdapter(selectTableCommand3);
                dataAdapter.Fill(dataTableCars);

                var repairsJoinType = from repairs in dataTableRepairs.AsEnumerable()
                    join type in dataTableType.AsEnumerable() on repairs["type_id"] equals type["id"]
                    select new
                    {
                        id = repairs["id"],
                        name = type["name"]
                    };
                repairsJoinType = repairsJoinType.GroupBy(x => x.name).Select(g => g.First());

                treeView1.Nodes.Add(new TreeNode("Все"));
                foreach (var row in repairsJoinType)
                {
                    treeView1.Nodes[0].Nodes.Add(new TreeNode(row.name.ToString()));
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
            switch (e.Node.Index)
            {
                case 0:
                    if (e.Node.Text.Equals("Все"))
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
                        foreach (var row in repairsJoinCars)
                        {
                            label2.Text += row.registrationNumber + "\n";
                        }
                    }
                    else
                    {
                        var repairsJoinCarsAndType1 = from repairs in dataTableRepairs.AsEnumerable()
                            join cars in dataTableCars.AsEnumerable() on repairs["car_id"] equals cars["id"]
                            join type in dataTableType.AsEnumerable() on repairs["type_id"] equals type["id"] where type["name"].Equals(e.Node.Text)
                            select new
                            {
                                id = repairs["id"],
                                type_name = type["name"],
                                registrationNumber = cars["registration_number"]
                            };
                        
                        label2.Text = "Данная справка подтверждает, что автомобили с нижеперечисленными регистрационными номерами в данный момент находятся в ремонте в " +
                                      "автомастерской с типом ремонта \"" + e.Node.Text.ToLower() + "\" :\n\n";
                        foreach (var row in repairsJoinCarsAndType1)
                        {
                            label2.Text += row.registrationNumber + "\n";
                        }
                    }
                    break;
                case 1:
                case 2:
                case 3:
                    var repairsJoinCarsAndType2 = from repairs in dataTableRepairs.AsEnumerable()
                        join cars in dataTableCars.AsEnumerable() on repairs["car_id"] equals cars["id"]
                        join type in dataTableType.AsEnumerable() on repairs["type_id"] equals type["id"] where type["name"].Equals(e.Node.Text)
                        select new
                        {
                            id = repairs["id"],
                            type_name = type["name"],
                            registrationNumber = cars["registration_number"]
                        };

                    label2.Text = "Данная справка подтверждает, что автомобили с нижеперечисленными регистрационными номерами в данный момент находятся в ремонте в " +
                                  "автомастерской с типом ремонта \"" + e.Node.Text.ToLower() + "\" :\n\n";
                    foreach (var row in repairsJoinCarsAndType2)
                    {
                        label2.Text += row.registrationNumber + "\n";
                    }
                    break;
            }

            label3.Text = "Дата: " + DateTime.Today.ToString();
        }
        
    }
}