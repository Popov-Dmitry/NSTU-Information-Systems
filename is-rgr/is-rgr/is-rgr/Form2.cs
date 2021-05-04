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

        private void button2_Click(object sender, EventArgs e)
        {
            var changedRows = ((DataTable)dataGridView1.DataSource).GetChanges(DataRowState.Modified); //получаем изменения в таблице
            if (changedRows != null) //если изменения есть
            {
                foreach (DataRow row in changedRows.Rows) //цикл перебора всех измененных строк
                {
                    NpgsqlCommand updateCommand = null;
                    switch (treeView1.SelectedNode.Index)
                    {
                        case 0: updateCommand = new NpgsqlCommand(
                            "UPDATE cars SET type_id = " + row["type_id"] + ", registration_number = '" + row["registration_number"] + "', date_of_receipt = '" + 
                            row["date_of_receipt"] + "', malfunction_description = '" + row["malfunction_description"] + "', repair_completion_date = '" + 
                            row["repair_completion_date"] + "', cost = " + row["cost"] + " WHERE id = " + row["id"] + ";", connection);
                            break;
                        case 1: updateCommand = new NpgsqlCommand(
                                "UPDATE repairs SET type_id = " + row["type_id"] + ", car_id = " + row["car_id"] + " WHERE id = " + row["id"] + ";", connection);
                            break;
                        case 2: updateCommand = new NpgsqlCommand(
                                "UPDATE type SET name = '" + row["name"] + "' WHERE id = " + row["id"] + ";", connection);
                            break;
                        case 3: updateCommand = new NpgsqlCommand(
                                "UPDATE workers SET first_name = '" + row["first_name"] + "', last_name = '" + row["last_name"] + "', specialty = '" + 
                                row["specialty"] + "', employment_date = '" + row["employment_date"] + "', car_id = " + 
                                row["car_id"] + " WHERE id = " + row["id"] + ";", connection);
                            break;
                    }

                    dataAdapter.UpdateCommand = updateCommand; //установка свойства UpdateCommand объекта класса DataSet с командой обновления записи в таблице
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