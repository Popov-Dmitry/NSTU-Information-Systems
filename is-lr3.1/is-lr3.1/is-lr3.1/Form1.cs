using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;
using Mono.Security;

namespace is_lr3._1
{
    public partial class Form1 : Form
    {
        
        private String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;"; //строка, содержащая параметры для подключения к базе данных
        private NpgsqlConnection connection;
        private String selectQuery = "SELECT * FROM students;";
        private NpgsqlDataAdapter dataAdapter;
        private DataSet dataSet;
        public Form1()
        {
            InitializeComponent();
            
            try
            {
                connection = new NpgsqlConnection(connectionString); //попытка создать объект класса NpgsqlConnection, в конструктор принимает строку соединения
                connection.Open();
                NpgsqlCommand selectCommand = new NpgsqlCommand(selectQuery, connection);
                dataAdapter = new NpgsqlDataAdapter(); //создание объекта класса NpgsqlDataAdapter, принимающий в конструктор объект класса NpgsqlCommand
                dataAdapter.SelectCommand = selectCommand;
                dataSet = new DataSet(); //создание объекта класса DataSet
                dataAdapter.Fill(dataSet); //заполнение объекта класса DataSet данными из таблицы  
                dataGridView1.DataSource = dataSet.Tables[0]; //заполнение dataGridView1 данными из таблицы  
                connection.Close(); //закрытие соединения с базой данных
                
            }
            catch(PostgresException exception) //если возникло исключение при создании объекта класса NpgsqlConnection
            {
                Console.WriteLine(exception); //распечатывается информация об исключении в консоль
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var changedRows = ((DataTable)dataGridView1.DataSource).GetChanges(DataRowState.Modified);
            if (changedRows != null)
            {
                listBox1.Items.Clear();
                connection.Open();
                foreach (DataRow row in changedRows.Rows)
                {
                    listBox1.Items.Add(row["id"].ToString());
                    dataAdapter.UpdateCommand =
                        new NpgsqlCommand(
                            "UPDATE students SET name = '" + row["name"] + "', surname = '" + row["surname"] + "', group_name = '" + 
                            row["group_name"] + "', avg_score = " + row["avg_score"] + " WHERE id = " + row["id"] + ";", connection);
                    dataAdapter.Update(dataSet.Tables[0]);
                }
                connection.Close();
            }
            else
            {
                MessageBox.Show("Нет изменений для обновления", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}