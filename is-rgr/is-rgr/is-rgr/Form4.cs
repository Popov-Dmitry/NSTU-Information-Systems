using System.Windows.Forms;

namespace is_rgr
{
    public partial class Form4 : Form
    {
        private Form1 form1;
        
        public Form4()
        {
            InitializeComponent();
        }
        
        public Form4(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
        }
    }
}