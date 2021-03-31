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
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            
            String connectionString = "Server=127.0.0.1;Port=5432;User ID=admin;Password=admin;Database=postgres;";
            try
            {
                connection = new NpgsqlConnection(connectionString);
            }
            catch(PostgresException exception)
            {
                
            }
            
            switch (listBox1.SelectedIndex)
            {
                case 0:
                    break;
                case 1:
                    break;
            }
        }
    }
}