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
        
        public Form2(Form1 form1) //перегруженный конструктор принимающий в параметры объект класса Form1
        {
            InitializeComponent();
            this.form1 = form1;

            treeView1.Nodes.Add(new TreeNode("cars")); //добавление в treeView1 узла с текстом "cars"
            treeView1.Nodes.Add(new TreeNode("repairs")); //добавление в treeView1 узла с текстом "repairs"
            treeView1.Nodes.Add(new TreeNode("type")); //добавление в treeView1 узла с текстом "type"
            treeView1.Nodes.Add(new TreeNode("workers")); //добавление в treeView1 узла с текстом "workers"
            
            try
            {
                connection = new NpgsqlConnection(connectionString); // попытка создать объект класса NpgsqlConnection, принемающего в конструктор строку подключения
            }
            catch (PostgresException exception) //в случае возникновения исключения PostgresException
            {
                Console.WriteLine(exception); //распечатать информацию в консоль
            }
        }

        private void button1_Click(object sender, EventArgs e) //обработчик события нажатия на кнопку "Назад"
        {
            form1.Show(); //показать форму 1
            Hide(); //скрыть форму 2
        }
        
        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e) //обработчик события щелчка мыши по узлу treeView1
        {
            NpgsqlCommand selectTableCommand = new NpgsqlCommand("SELECT * FROM " + e.Node.Text, connection); //создание объекта класса NpgsqlCommand с коммандой выборки всех данных из таблицы
            dataAdapter = new NpgsqlDataAdapter(selectTableCommand); //создание объекта класса NpgsqlDataAdapter, передавая в конструкторе объект класса NpgsqlCommand
            dataSet = new DataSet(); //создание объекта класса DataSet
            dataAdapter.Fill(dataSet); //заполнение объекта класса DataSet данными из таблицы 
            dataGridView1.DataSource = dataSet.Tables[0]; //заполнение dataGridView1 данными из таблицы  
        }

        private void button2_Click(object sender, EventArgs e) //обработчик события нажатия на кнопку "Сохранить изменения"
        {
            var changedRows = ((DataTable)dataGridView1.DataSource).GetChanges(DataRowState.Modified); //получаем изменения в таблице
            var addedRows = ((DataTable)dataGridView1.DataSource).GetChanges(DataRowState.Added); //получаем добавления в таблице
            var deletedRows = ((DataTable)dataGridView1.DataSource).GetChanges(DataRowState.Deleted); //получаем удаления в таблице

            if (changedRows != null) //если изменения есть
            {
                foreach (DataRow row in changedRows.Rows) //цикл перебора всех измененных строк
                {
                    NpgsqlCommand updateCommand = null;
                    switch (treeView1.SelectedNode.Index) //определение выделенного узла treeView1
                    {
                        case 0: updateCommand = new NpgsqlCommand(
                            "UPDATE cars SET type_id = " + row["type_id"] + ", registration_number = '" + row["registration_number"] + "', date_of_receipt = '" + 
                            row["date_of_receipt"] + "', malfunction_description = '" + row["malfunction_description"] + "', repair_completion_date = '" + 
                            row["repair_completion_date"] + "', cost = " + row["cost"] + " WHERE id = " + row["id"] + ";", connection); //создание команды обновления данных в таблице cars
                            break;
                        case 1: updateCommand = new NpgsqlCommand(
                                "UPDATE repairs SET type_id = " + row["type_id"] + ", car_id = " + row["car_id"] + " WHERE id = " + row["id"] + ";", connection); //создание команды обновления данных в таблице repairs
                            break;
                        case 2: updateCommand = new NpgsqlCommand(
                                "UPDATE type SET name = '" + row["name"] + "' WHERE id = " + row["id"] + ";", connection); //создание команды обновления данных в таблице type
                            break;
                        case 3: updateCommand = new NpgsqlCommand(
                                "UPDATE workers SET first_name = '" + row["first_name"] + "', last_name = '" + row["last_name"] + "', specialty = '" + 
                                row["specialty"] + "', employment_date = '" + row["employment_date"] + "', car_id = " + 
                                row["car_id"] + " WHERE id = " + row["id"] + ";", connection); //создание команды обновления данных в таблице workers
                            break;
                    }

                    dataAdapter.UpdateCommand = updateCommand; //установка свойства UpdateCommand объекта класса DataAdapter с командой обновления записи в таблице
                    dataAdapter.Update(dataSet.Tables[0]); //обновление данных в таблице БД
                }
            }
            if (addedRows != null) //если добавления есть
            {
                connection.Open(); //открытие соединения с БД
                foreach (DataRow row in addedRows.Rows) //цикл перебора всех добавленных строк
                {
                    NpgsqlCommand insertCommand = null;
                    switch (treeView1.SelectedNode.Index) //определение выделенного узла treeView1
                    {
                        case 0: insertCommand = new NpgsqlCommand(
                            "INSERT INTO cars (type_id, registration_number, date_of_receipt, malfunction_description, repair_completion_date, cost) VALUES (" + 
                                row["type_id"] + ", '" + row["registration_number"] + "', '" + row["date_of_receipt"] + "', '" + row["malfunction_description"] +
                                "', '" + row["repair_completion_date"] + "', " + row["cost"] + ");", connection); //создание команды добавления данных в таблицу cars
                                break;
                        case 1: insertCommand = new NpgsqlCommand(
                                "INSERT INTO repairs (type_id, car_id) VALUES (" + row["type_id"] + ", " + row["car_id"] + ");", connection); //создание команды добавления данных в таблицу repairs
                            break;
                        case 2: insertCommand = new NpgsqlCommand(
                                "INSERT INTO type (name) VALUES ('" + row["name"] + "');", connection); //создание команды добавления данных в таблицу type
                            break;
                        case 3:
                            insertCommand = new NpgsqlCommand(
                                "INSERT INTO workers (first_name, last_name, specialty, employment_date, car_id) VALUES ('" +
                                row["first_name"] + "', '" + row["last_name"] + "', '" + row["specialty"] + "', '" +
                                row["employment_date"] + "',  " + row["car_id"] + ");", connection); //создание команды добавления данных в таблицу workers
                            break;
                    }

                    dataAdapter.InsertCommand = insertCommand; //установка свойства UpdateCommand объекта класса DataSet с командой обновления записи в таблице
                    dataAdapter.InsertCommand.ExecuteNonQuery(); //выполнения команды вставки записей в таблицу БД
                }
                connection.Close(); //закрытие соединения с БД
            }
            if (deletedRows != null) //если удаления есть
            {
                connection.Open(); //открытие соединения с БД
                foreach (DataRow row in deletedRows.Rows) //цикл перебора всех удаленных строк
                {
                    NpgsqlCommand deleteCommand = null;
                    switch (treeView1.SelectedNode.Index) //определение выделенного узла treeView1
                    {
                        case 0: deleteCommand = new NpgsqlCommand(
                                "DELETE FROM cars WHERE id = " + row["id", DataRowVersion.Original] + ";", connection); //создание команды удаления данных из таблицы cars
                                break;
                        case 1: deleteCommand = new NpgsqlCommand(
                                "DELETE FROM repairs WHERE id = " + row["id", DataRowVersion.Original] + ";", connection); //создание команды удаления данных из таблицы repairs
                            break;
                        case 2: deleteCommand = new NpgsqlCommand(
                                "DELETE FROM type WHERE id = " + row["id", DataRowVersion.Original] + ";", connection); //создание команды удаления данных из таблицы type
                            break;
                        case 3:
                            deleteCommand = new NpgsqlCommand(
                                "DELETE FROM workers WHERE id = " + row["id", DataRowVersion.Original] + ";", connection); //создание команды удаления данных из таблицы workers
                            break;
                    }

                    dataAdapter.DeleteCommand = deleteCommand; //установка свойства UpdateCommand объекта класса DataSet с командой обновления записи в таблице
                    dataAdapter.DeleteCommand.ExecuteNonQuery(); //выполнения команды удаления записей из таблицы БД
                }
                connection.Close(); //закрытие соединения с БД
            }
            if (changedRows == null && addedRows == null && deletedRows == null) //если изменений нет
            {
                MessageBox.Show("Нет изменений для обновления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); //вывести об этом сообщение
            }
        }
    }
}