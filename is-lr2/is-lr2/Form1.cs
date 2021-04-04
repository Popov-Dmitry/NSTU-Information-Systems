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

namespace is_lr2
{
    public partial class Form1 : Form
    {
        private NpgsqlConnection connection;
        public Form1() //конструктор формы
        {
            InitializeComponent();
            listBox1.Items.Add("add_student"); //добавление в listBox1 пункта для вызова функции вставки записи в таблицу
            listBox1.Items.Add("delete_student"); //добавление в listBox1 пункта для вызова функции удаления записи из таблицы
            listBox1.SetSelected(0, true); //по умолчанию выбран пункт вставки записи в таблицу
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) //метод обработки события изменения выбранного элемента в listBox1
        {
            switch (listBox1.SelectedIndex)
            {
                case 0: //если выбран пункт вставки записи в таблицу
                    textBox4.Visible = true; //то показывать textBox4 для записи среднего балла
                    label4.Visible = true; //и показывать lable4 для информации о поле textBox4
                    break;
                case 1: //если выбран пункт удаления записи из таблицы
                    textBox4.Visible = false; //то скрывать textBox4 для записи среднего балла
                    label4.Visible = false; //и скрывать lable4 для информации о поле textBox4
                    break;
            }
        }
        
        void listBox1_MouseDoubleClick(object sender, MouseEventArgs e) //метод обработки события двойного щелчка мыши по пункту listBox1
        {
            
            String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;"; //строка, содержащая параметры для подключения к базе данных
            try
            {
                connection = new NpgsqlConnection(connectionString); //попытка создать объект класса NpgsqlConnection, в конструктор принимает строку соединения
                connection.Open(); //открыть соединение с базой данных
            }
            catch(PostgresException exception) //если возникло исключение при создании объекта класса NpgsqlConnection
            {
                Console.WriteLine(exception); //распечатывается информация об исключении в консоль
                return; //выход из метода
            }
            
            NpgsqlCommand command = new NpgsqlCommand(); //создание объекта класса NpgsqlCommand с пустым конструктором
            command.Connection = connection; //задание соединения для команды
            switch (listBox1.IndexFromPoint(e.Location))
            {
                case 0: //если двойной щелчек произведен по  пункту add_student
                    if (String.IsNullOrEmpty(textBox1.Text) || String.IsNullOrEmpty(textBox2.Text) ||
                        String.IsNullOrEmpty(textBox3.Text) || String.IsNullOrEmpty(textBox4.Text)) //если какое-либо поле в форме пустое
                    {
                        MessageBox.Show("Заполните поля", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); //показать уведомление об этом
                        break; //выйти
                    }
                    command.CommandText = "SELECT * FROM add_student('" + textBox1.Text + "', '" + textBox2.Text +
                                          "', '" + textBox3.Text + "', " + textBox4.Text + ");"; //задание текста команды для выполнения функции добавления в таблицу
                    command.ExecuteNonQuery(); //выполнить команду
                    break;
                case 1: //если двойной щелчек произведен по  пункту delete_student
                    if (String.IsNullOrEmpty(textBox1.Text) || String.IsNullOrEmpty(textBox2.Text) ||
                        String.IsNullOrEmpty(textBox3.Text)) //если какое-либо поле в форме пустое
                    {
                        MessageBox.Show("Заполните поля", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); //показать уведомление об этом
                        break; //выйти
                    }
                    command.CommandText = "SELECT * FROM delete_student('" + textBox1.Text + "', '" + textBox2.Text +
                                          "', '" + textBox3.Text + "');"; //задание текста команды для выполнения функции удаления из таблицы
                    command.ExecuteNonQuery(); //выполнить команду
                    break;
            }
            
            command.CommandText = "SELECT * FROM students;"; //задание текста команды для показа всех записей из таблицы
            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command); //создание объекта класса NpgsqlDataAdapter, принимающий в конструктор объект класса NpgsqlCommand
            DataSet dataSet = new DataSet(); //создание объекта класса DataSet
            dataAdapter.Fill(dataSet); //заполнение объекта класса DataSet данными из таблицы  
            dataGridView1.DataSource = dataSet.Tables[0]; //заполнение dataGridView1 данными из таблицы  
            connection.Close(); //закрытие соединения с базой данных
        }
    }
}