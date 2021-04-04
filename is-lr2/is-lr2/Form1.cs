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
        public Form1()
        {
            InitializeComponent();
            listBox1.Items.Add("add_student");
            listBox1.Items.Add("delete_student");
            listBox1.SetSelected(0, true);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (listBox1.SelectedIndex)
            {
                case 0:
                    textBox4.Visible = true;
                    label4.Visible = true;
                    break;
                case 1:
                    textBox4.Visible = false;
                    label4.Visible = false;
                    break;
            }
        }
        
        void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            
            String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;";
            try
            {
                connection = new NpgsqlConnection(connectionString);
                connection.Open();
            }
            catch(PostgresException exception)
            {
                
            }
            
            NpgsqlCommand command = new NpgsqlCommand();
            command.Connection = connection;
            switch (listBox1.IndexFromPoint(e.Location))
            {
                case 0:
                    if (String.IsNullOrEmpty(textBox1.Text) || String.IsNullOrEmpty(textBox2.Text) ||
                        String.IsNullOrEmpty(textBox3.Text) || String.IsNullOrEmpty(textBox4.Text))
                    {
                        MessageBox.Show("Заполните поля", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                    command.CommandText = "SELECT * FROM add_student('" + textBox1.Text + "', '" + textBox2.Text +
                                          "', '" + textBox3.Text + "', " + textBox4.Text + ");";
                    command.ExecuteNonQuery();
                    break;
                case 1:
                    if (String.IsNullOrEmpty(textBox1.Text) || String.IsNullOrEmpty(textBox2.Text) ||
                        String.IsNullOrEmpty(textBox3.Text))
                    {
                        MessageBox.Show("Заполните поля", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                    command.CommandText = "SELECT * FROM delete_student('" + textBox1.Text + "', '" + textBox2.Text +
                                          "', '" + textBox3.Text + "');";
                    command.ExecuteNonQuery();
                    break;
            }
            command.CommandText = "SELECT * FROM students;";
            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
            DataSet dataSet = new DataSet();
            dataAdapter.Fill(dataSet);
            dataGridView1.DataSource = dataSet.Tables[0];
            connection.Close();
        }
    }
}