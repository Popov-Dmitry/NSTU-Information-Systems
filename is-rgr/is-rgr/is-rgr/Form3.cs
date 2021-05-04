using System;
using System.Windows.Forms;

namespace is_rgr
{
    public partial class Form3 : Form
    {
        private Form1 form1;
        
        public Form3()
        {
            InitializeComponent();
        }
        
        public Form3(Form1 form1)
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