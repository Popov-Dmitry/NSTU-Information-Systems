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

        public Form4(Form1 form1) //перегруженный конструктор принимающий в параметры объект класса Form1
        {
            InitializeComponent();
            this.form1 = form1;

            treeView1.Nodes.Add(new TreeNode("2021")); //добавление в treeView1 узла с текстом "2021"
            treeView1.Nodes.Add(new TreeNode("2020")); //добавление в treeView1 узла с текстом "2020"

            foreach (TreeNode node in treeView1.Nodes) //цикл перебора всех узлов treeView1
            {
                node.Nodes.Add("декабрь"); //добавление в treeView1 дочернего узла с текстом "декабрь"
                node.Nodes.Add("ноябрь"); //добавление в treeView1 дочернего узла с текстом "ноябрь"
                node.Nodes.Add("октябрь"); //добавление в treeView1 дочернего узла с текстом "октябрь"
                node.Nodes.Add("сентябрь"); //добавление в treeView1 дочернего узла с текстом "сентябрь"
                node.Nodes.Add("август"); //добавление в treeView1 дочернего узла с текстом "август"
                node.Nodes.Add("июль"); //добавление в treeView1 дочернего узла с текстом "июль"
                node.Nodes.Add("июнь"); //добавление в treeView1 дочернего узла с текстом "июнь"
                node.Nodes.Add("май"); //добавление в treeView1 дочернего узла с текстом "май"
                node.Nodes.Add("апрель"); //добавление в treeView1 дочернего узла с текстом "апрель"
                node.Nodes.Add("март"); //добавление в treeView1 дочернего узла с текстом "март"
                node.Nodes.Add("февраль"); //добавление в treeView1 дочернего узла с текстом "февраль"
                node.Nodes.Add("январь"); //добавление в treeView1 дочернего узла с текстом "январь"
            }
        }

        private void button1_Click(object sender, EventArgs e) //обработчик события нажатия на кнопку "Назад"
        {
            form1.Show(); //показать форму 1
            Hide(); //скрыть форму 4
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e) //обработчик события щелчка мыши по узлу treeView1
        {
            DataTable dataTable = null;
            try
            {
                NpgsqlConnection connection = new NpgsqlConnection(connectionString); // попытка создать объект класса NpgsqlConnection, принемающего в конструктор строку подключения
                NpgsqlCommand selectTableCommand = new NpgsqlCommand("SELECT * FROM cars;", connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
                NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(selectTableCommand); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
                dataTable = new DataTable();
                dataAdapter.Fill(dataTable); //заполнение объекта класса DataTable данными из таблицы 
            }
            catch (PostgresException exception) //в случае возникновения исключения PostgresException
            {
                Console.WriteLine(exception); //распечатать информацию в консоль
            }
            
            switch (e.Node.Index) //определение по какому узлу treeView1 был произведен клик
            {
                case 0: //если индекс узла 0
                    if (e.Node.Text.Equals("2021")) //и текст узла "2021"
                    {
                        var dataTable2021 = from table in dataTable.AsEnumerable()
                            where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 1, 1) &&
                                  (DateTime)table["repair_completion_date"] <= new DateTime(2021, 12, 31) select table; //выборка из таблицы строк с датой окончания ремонта в 2021 году
                        int income = 0; //доходы автомастерской
                        try
                        {
                            foreach (DataRow row in dataTable2021) //цикл перебора всех строк из dataTable2021
                            {
                                income += (int) row["cost"]; //подсчет дохода
                            }
                        }
                        catch (Exception exception) //в случае возникновения исключения
                        {
                            Console.WriteLine(exception); //распечатать о нем информацию в консоль
                        }

                        label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                      " год автомастерская получила доход в размере " + income + " рублей."; //вставка текста справки с подсчитанным доходом
                    }
                    else //иначе
                    {
                        var dataTable1 = from table in dataTable.AsEnumerable()
                            where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 12, 1) &&
                                  (DateTime)table["repair_completion_date"] <= new DateTime(2021, 12, 31) select table; //выборка из таблицы строк с датой окончания ремонта в декабре
                        int income = 0; //доходы автомастерской
                        try
                        {
                            foreach (DataRow row in dataTable1) //цикл перебора всех строк из dataTable1
                            {
                                income += (int) row["cost"]; //подсчет дохода
                            }
                        }
                        catch (Exception exception) //в случае возникновения исключения
                        {
                            Console.WriteLine(exception); //распечатать о нем информацию в консоль
                        }

                        label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                      " 2021 года автомастерская получила доход в размере " + income + " рублей."; //вставка текста справки с подсчитанным доходом
                    }
                    break;
                case 1: //если индекс узла 1
                    if (e.Node.Text.Equals("2020")) //и текст узла "2020"
                    {
                        var dataTable2020 = from table in dataTable.AsEnumerable()
                            where (DateTime)table["repair_completion_date"] >= new DateTime(2020, 1, 1) &&
                                  (DateTime)table["repair_completion_date"] <= new DateTime(2020, 12, 31) select table; //выборка из таблицы строк с датой окончания ремонта в 2020 году
                        int income = 0; //доходы автомастерской
                        try
                        {
                            foreach (DataRow row in dataTable2020) //цикл перебора всех строк из dataTable2020
                            {
                                income += (int) row["cost"]; //подсчет дохода
                            }
                        }
                        catch (Exception exception) //в случае возникновения исключения
                        {
                            Console.WriteLine(exception); //распечатать о нем информацию в консоль
                        }

                        label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                      " год автомастерская получила доход в размере " + income + " рублей."; //вставка текста справки с подсчитанным доходом
                    }
                    else //иначе
                    {
                        var dataTable2 = from table in dataTable.AsEnumerable()
                            where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 11, 1) &&
                                  (DateTime)table["repair_completion_date"] <= new DateTime(2021, 11, 30) select table; //выборка из таблицы строк с датой окончания ремонта в ноябре
                        int income = 0; //доходы автомастерской
                        try
                        {
                            foreach (DataRow row in dataTable2) //цикл перебора всех строк из dataTable2
                            {
                                income += (int) row["cost"]; //подсчет дохода
                            }
                        }
                        catch (Exception exception) //в случае возникновения исключения
                        {
                            Console.WriteLine(exception); //распечатать о нем информацию в консоль
                        }

                        label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                      " 2021 года автомастерская получила доход в размере " + income + " рублей."; //вставка текста справки с подсчитанным доходом
                    }
                    break;
                case 2: //если индекс узла 2
                    var dataTable3 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 10, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 10, 31) select table; //выборка из таблицы строк с датой окончания ремонта в октябре
                    int income1 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable3) //цикл перебора всех строк из dataTable3
                        {
                            income1 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income1 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
                case 3: //если индекс узла 3
                    var dataTable4 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 9, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 9, 30) select table; //выборка из таблицы строк с датой окончания ремонта в сентябре
                    int income2 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable4) //цикл перебора всех строк из dataTable4
                        {
                            income2 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income2 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
                case 4: //если индекс узла 4
                    var dataTable5 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 8, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 8, 31) select table; //выборка из таблицы строк с датой окончания ремонта в августе
                    int income3 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable5) //цикл перебора всех строк из dataTable5
                        {
                            income3 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income3 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
                case 5: //если индекс узла 5
                    var dataTable6 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 7, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 7, 31) select table; //выборка из таблицы строк с датой окончания ремонта в июле
                    int income4 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable6) //цикл перебора всех строк из dataTable6
                        {
                            income4 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income4 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
                case 6: //если индекс узла 6
                    var dataTable7 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 6, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 6, 30) select table; //выборка из таблицы строк с датой окончания ремонта в июне
                    int income5 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable7) //цикл перебора всех строк из dataTable7
                        {
                            income5 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income5 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
                case 7: //если индекс узла 7
                    var dataTable8 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 5, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 5, 31) select table; //выборка из таблицы строк с датой окончания ремонта в мае
                    int income6 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable8) //цикл перебора всех строк из dataTable8
                        {
                            income6 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income6 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
                case 8: //если индекс узла 8
                    var dataTable9 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 4, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 4, 30) select table; //выборка из таблицы строк с датой окончания ремонта в впреле
                    int income7 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable9) //цикл перебора всех строк из dataTable9
                        {
                            income7 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income7 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
                case 9: //если индекс узла 9
                    var dataTable10 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 3, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 3, 31) select table; //выборка из таблицы строк с датой окончания ремонта в марте
                    int income8 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable10) //цикл перебора всех строк из dataTable10
                        {
                            income8 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income8 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
                case 10: //если индекс узла 10
                    var dataTable11 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 2, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 2, 28) select table; //выборка из таблицы строк с датой окончания ремонта в феврале
                    int income9 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable11) //цикл перебора всех строк из dataTable11
                        {
                            income9 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income9 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
                case 11: //если индекс узла 11
                    var dataTable12 = from table in dataTable.AsEnumerable()
                        where (DateTime)table["repair_completion_date"] >= new DateTime(2021, 1, 1) &&
                              (DateTime)table["repair_completion_date"] <= new DateTime(2021, 1, 31) select table; //выборка из таблицы строк с датой окончания ремонта в январе
                    int income10 = 0; //доходы автомастерской
                    try
                    {
                        foreach (DataRow row in dataTable12) //цикл перебора всех строк из dataTable12
                        {
                            income10 += (int) row["cost"]; //подсчет дохода
                        }
                    }
                    catch (Exception exception) //в случае возникновения исключения
                    {
                        Console.WriteLine(exception); //распечатать о нем информацию в консоль
                    }

                    label2.Text = "Данная справка подтверждает, что за " + e.Node.Text +
                                  " 2021 года автомастерская получила доход в размере " + income10 + " рублей."; //вставка текста справки с подсчитанным доходом
                    break;
            }
            label3.Text = "Дата: " + DateTime.Today; //установка даты выдачи справки
        }
    }
}