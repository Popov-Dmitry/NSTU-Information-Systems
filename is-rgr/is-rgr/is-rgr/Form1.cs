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

namespace is_rgr
{
    public partial class Form1 : Form
    {
        private Form2 form2;
        private Form3 form3;
        private Form4 form4;
        private Form5 form5;
        public Form1()
        {
            InitializeComponent();
            form2 = new Form2(this);
            form3 = new Form3(this);
            form4 = new Form4(this);
            form5 = new Form5(this);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            form2.Show();
            Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            form3.Show();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            form4.Show();
            Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            form5.Show();
            Hide();
        }
    }
}