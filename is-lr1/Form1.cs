using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;
using Mono.Security;

//todo: в отчете описание использованных классов и их назначение, описание кода
//todo: извлечь данные из бд и отобразить их в приложении (это вся 1 и 2 лаба)
namespace is_lr1
{
    public partial class Form1 : Form
    {
        private NpgsqlConnection connection;

        public Form1()
        {
            InitializeComponent();
            openConnection.Visible = false;
            closeConnection.Visible = false;
            viewTable.Visible = false;
            addRow.Visible = false;
            deleteRow.Visible = false;
            idRow.Visible = false;
            nameRow.Visible = false;
            helpLable.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String connectionString = server.Text + ";" + port.Text +";" + user.Text + ";" + password.Text + ";" + database.Text + ";";
            connection = new NpgsqlConnection(connectionString);
            
            state.Text = "Init";
            openConnection.Visible = true;
            closeConnection.Visible = true;
            closeConnection.Enabled = false;
            initBtn.Enabled = false;
            server.Enabled = false;
            port.Enabled = false;
            user.Enabled = false;
            password.Enabled = false;
            database.Enabled = false;

        }
        private void openConnection_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();
                state.Text = connection.State.ToString();
                closeConnection.Enabled = true;
                openConnection.Enabled = false;
                viewTable.Visible = true;
                addRow.Visible = true;
                deleteRow.Visible = true;
                idRow.Visible = true;
                nameRow.Visible = true;
                helpLable.Visible = true;
            }
            catch (PostgresException exception)
            {
                Console.WriteLine(exception);
                state.Text = "Error";
                openConnection.Visible = false;
                closeConnection.Visible = false;
                initBtn.Enabled = true;
                server.Enabled = true;
                port.Enabled = true;
                user.Enabled = true;
                password.Enabled = true;
                database.Enabled = true;
            }
        }

        private void closeConnection_Click(object sender, EventArgs e)
        {
            connection.Close();
            state.Text = connection.State.ToString();
            openConnection.Enabled = true;
            closeConnection.Enabled = false;
            viewTable.Enabled = false;
            addRow.Enabled = false;
            deleteRow.Enabled = false;
            idRow.Enabled = false;
            nameRow.Enabled = false;
        }

        private void viewTable_Click(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM example;", connection);
            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
            DataSet dataSet = new DataSet();
            dataAdapter.Fill(dataSet);
            dataGridView1.DataSource = dataSet.Tables[0];
            state.Text = connection.State.ToString();
        }

        private void addRow_Click(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand("INSERT INTO example(name) values('" + nameRow.Text + "');SELECT * FROM example;", connection);
            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
            DataSet dataSet = new DataSet();
            dataAdapter.Fill(dataSet);
            dataGridView1.DataSource = dataSet.Tables[0];
        }

        private void deleteRow_Click(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand("DELETE FROM example WHERE(" + idRow.Text + ");SELECT * FROM example;", connection);
            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(command);
            DataSet dataSet = new DataSet();
            dataAdapter.Fill(dataSet);
            dataGridView1.DataSource = dataSet.Tables[0];
        }
    }
}