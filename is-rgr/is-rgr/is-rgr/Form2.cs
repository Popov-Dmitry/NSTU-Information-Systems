using System;
using System.Windows.Forms;
using Npgsql;

namespace is_rgr
{
    public partial class Form2 : Form
    {
        private Form1 form1;
        
        public Form2()
        {
            InitializeComponent();
        }
        
        public Form2(Form1 form1)
        {
            this.form1 = form1;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            form1.Show();
            Hide();
        }
    }
}