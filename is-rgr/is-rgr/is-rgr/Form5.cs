using System;
using System.Windows.Forms;

namespace is_rgr
{
    public partial class Form5 : Form
    {
        private Form1 form1;
        
        public Form5()
        {
            InitializeComponent();
        }
        
        public Form5(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            form1.Show();
            Hide();
        }
    }
}