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
            var addedRows = ((DataTable)dataGridView1.DataSource).GetChanges(DataRowState.Added); //получаем изменения в таблице
            var deletedRows = ((DataTable)dataGridView1.DataSource).GetChanges(DataRowState.Deleted); //получаем изменения в таблице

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
            if (addedRows != null) //если изменения есть
            {
                connection.Open();
                foreach (DataRow row in addedRows.Rows) //цикл перебора всех измененных строк
                {
                    NpgsqlCommand insertCommand = null;
                    switch (treeView1.SelectedNode.Index)
                    {
                        case 0: insertCommand = new NpgsqlCommand(
                            "INSERT INTO cars (type_id, registration_number, date_of_receipt, malfunction_description, repair_completion_date, cost) VALUES (" + 
                                row["type_id"] + ", '" + row["registration_number"] + "', '" + row["date_of_receipt"] + "', '" + row["malfunction_description"] +
                                "', '" + row["repair_completion_date"] + "', " + row["cost"] + ");", connection);
                                break;
                        case 1: insertCommand = new NpgsqlCommand(
                                "INSERT INTO repairs (type_id, car_id) VALUES (" + row["type_id"] + ", " + row["car_id"] + ");", connection);
                            break;
                        case 2: insertCommand = new NpgsqlCommand(
                                "INSERT INTO type (name) VALUES ('" + row["name"] + "');", connection);
                            break;
                        case 3:
                            insertCommand = new NpgsqlCommand(
                                "INSERT INTO workers (first_name, last_name, specialty, employment_date, car_id) VALUES ('" +
                                row["first_name"] + "', '" + row["last_name"] + "', '" + row["specialty"] + "', '" +
                                row["employment_date"] + "',  " + row["car_id"] + ");", connection);
                            break;
                    }

                    dataAdapter.InsertCommand = insertCommand; //установка свойства UpdateCommand объекта класса DataSet с командой обновления записи в таблице
                    dataAdapter.InsertCommand.ExecuteNonQuery();
                }
                connection.Close();
            }
            if (deletedRows != null) //если изменения есть
            {
                connection.Open();
                foreach (DataRow row in deletedRows.Rows) //цикл перебора всех измененных строк
                {
                    NpgsqlCommand deleteCommand = null;
                    switch (treeView1.SelectedNode.Index)
                    {
                        case 0: deleteCommand = new NpgsqlCommand(
                                "DELETE FROM cars WHERE id = " + row["id", DataRowVersion.Original] + ";", connection);
                                break;
                        case 1: deleteCommand = new NpgsqlCommand(
                                "DELETE FROM repairs WHERE id = " + row["id", DataRowVersion.Original] + ";", connection);
                            break;
                        case 2: deleteCommand = new NpgsqlCommand(
                                "DELETE FROM type WHERE id = " + row["id", DataRowVersion.Original] + ";", connection);
                            break;
                        case 3:
                            deleteCommand = new NpgsqlCommand(
                                "DELETE FROM workers WHERE id = " + row["id", DataRowVersion.Original] + ";", connection);
                            break;
                    }

                    dataAdapter.DeleteCommand = deleteCommand; //установка свойства UpdateCommand объекта класса DataSet с командой обновления записи в таблице
                    dataAdapter.DeleteCommand.ExecuteNonQuery();
                }
                connection.Close();
            }
            if (changedRows == null && addedRows == null && deletedRows == null) //если изменений нет
            {
                MessageBox.Show("Нет изменений для обновления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); //вывести об этом сообщение
            }
        }
    }
}