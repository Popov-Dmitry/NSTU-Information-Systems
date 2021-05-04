using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace is_rgr
{
    public partial class Form4 : Form
    {
        private Form1 form1;
        private String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;"; //строка, содержащая параметры для подключения к базе данных

        public Form4()
        {
            InitializeComponent();
        }

        public Form4(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;

            treeView1.Nodes.Add(new TreeNode("2021"));
            treeView1.Nodes.Add(new TreeNode("2020"));

            foreach (TreeNode node in treeView1.Nodes)
            {
                node.Nodes.Add("декабрь");
                node.Nodes.Add("ноябрь");
                node.Nodes.Add("октябрь");
                node.Nodes.Add("сентябрь");
                node.Nodes.Add("август");
                node.Nodes.Add("июль");
                node.Nodes.Add("июнь");
                node.Nodes.Add("май");
                node.Nodes.Add("апрель");
                node.Nodes.Add("март");
                node.Nodes.Add("февраль");
                node.Nodes.Add("январь");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            form1.Show();
            Hide();
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e) //обработчик события щелчка мыши по узлу treeView1
        {
            DataTable dataTable = null;
            try
            {
                NpgsqlConnection connection = new NpgsqlConnection(connectionString);
                NpgsqlCommand selectTableCommand = new NpgsqlCommand("SELECT * FROM cars;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(selectTableCommand); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataTable = new DataTable();
                dataAdapter.Fill(dataTable); //заполнение объекта класса DataTable данными из таблицы 
            }
            catch (PostgresException exception)
            {
                Console.WriteLine(exception);
            }
            
            switch (e.Node.Index)
            {
                case 0:
                    if (e.Node.Text.Equals("2021"))
                    {
                        var dataTable2021 = from table in dataTable.AsEnumerable()
                            where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 1, 1) &&
                                  (DateTime)table["repair_completion_date"] <= new DateTime(2021, 12, 31) select table;
                        int income = 0;
                        try
                        {
                            foreach (DataRow row in dataTable2021)
                            {
                                income += (int) row["cost"];
                            }
                        }
                        catch (Exception exception)
                        {
                            Console.WriteLine(exception);
                        }

                        label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                      " год автомастерская получила доход в размере " + income + " рублей.";
                    }
                    else
                    {
                        var dataTable1 = from table in dataTable.AsEnumerable()
                            where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 12, 1) &&
                                  (DateTime)table["repair_completion_date"] <= new DateTime(2021, 12, 31) select table;
                        int income = 0;
                        try
                        {
                            foreach (DataRow row in dataTable1)
                            {
                                income += (int) row["cost"];
                            }
                        }
                        catch (Exception exception)
                        {
                            Console.WriteLine(exception);
                        }

                        label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                      " 2021 года автомастерская получила доход в размере " + income + " рублей.";
                    }
                    break;
                case 1:
                    if (e.Node.Text.Equals("2020"))
                    {
                        var dataTable2020 = from table in dataTable.AsEnumerable()
                            where (DateTime)table["repair_completion_date"] >= new DateTime(2020, 1, 1) &&
                                  (DateTime)table["repair_completion_date"] <= new DateTime(2020, 12, 31) select table;
                        int income = 0;
                        try
                        {
                            foreach (DataRow row in dataTable2020)
                            {
                                income += (int) row["cost"];
                            }
                        }
                        catch (Exception exception)
                        {
                            Console.WriteLine(exception);
                        }

                        label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                      " год автомастерская получила доход в размере " + income + " рублей.";
                    }
                    else
                    {
                        var dataTable2 = from table in dataTable.AsEnumerable()
                            where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 11, 1) &&
                                  (DateTime)table["repair_completion_date"] <= new DateTime(2021, 11, 30) select table;
                        int income = 0;
                        try
                        {
                            foreach (DataRow row in dataTable2)
                            {
                                income += (int) row["cost"];
                            }
                        }
                        catch (Exception exception)
                        {
                            Console.WriteLine(exception);
                        }

                        label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                      " 2021 года автомастерская получила доход в размере " + income + " рублей.";
                    }
                    break;
                case 2:
                    var dataTable3 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 10, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 10, 31) select table;
                    int income1 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable3)
                        {
                            income1 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income1 + " рублей.";
                    break;
                case 3:
                    var dataTable4 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 9, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 9, 30) select table;
                    int income2 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable4)
                        {
                            income2 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income2 + " рублей.";
                    break;
                case 4:
                    var dataTable5 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 8, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 8, 31) select table;
                    int income3 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable5)
                        {
                            income3 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income3 + " рублей.";
                    break;
                case 5:
                    var dataTable6 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 7, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 7, 31) select table;
                    int income4 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable6)
                        {
                            income4 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income4 + " рублей.";
                    break;
                case 6:
                    var dataTable7 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 6, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 6, 30) select table;
                    int income5 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable7)
                        {
                            income5 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income5 + " рублей.";
                    break;
                case 7:
                    var dataTable8 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 5, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 5, 31) select table;
                    int income6 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable8)
                        {
                            income6 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income6 + " рублей.";
                    break;
                case 8:
                    var dataTable9 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 4, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 4, 30) select table;
                    int income7 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable9)
                        {
                            income7 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income7 + " рублей.";
                    break;
                case 9:
                    var dataTable10 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 3, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 3, 31) select table;
                    int income8 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable10)
                        {
                            income8 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income8 + " рублей.";
                    break;
                case 10:
                    var dataTable11 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 2, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 2, 28) select table;
                    int income9 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable11)
                        {
                            income9 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income9 + " рублей.";
                    break;
                case 11:
                    var dataTable12 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 1, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 1, 31) select table;
                    int income10 = 0;
                    try
                    {
                        foreach (DataRow row in dataTable12)
                        {
                            income10 += (int) row["cost"];
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception);
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income10 + " рублей.";
                    break;
            }
            label3.Text = "Дата: " + DateTime.Today;
        }
    }
}