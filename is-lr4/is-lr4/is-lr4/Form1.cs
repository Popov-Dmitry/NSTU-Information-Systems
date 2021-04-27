using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.IO;
using System.Diagnostics;

namespace is_lr4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string path = Interaction.InputBox("Укажите путь до места сохранения БД", "Сохранение БД", 
                "E:/save.backup");
            Process.Start("E:\\Programs\\PostgreSQL\\12\\bin\\pg_dump.exe", 
                "--host localhost --port 5432 --username admin --format custom --blobs --verbose --file "+ path + " postgres");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string path = Interaction.InputBox("Введите путь к загружаемой БД:", "Загрузка БД", 
                "E:/save.backup");
            Process.Start("E:\\Programs\\PostgreSQL\\12\\bin\\pg_restore.exe", 
                "-d postgres -h localhost -U admin -p 5432 " + path);
        }
        
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string path = Interaction.InputBox("Укажите путь до места сохранения БД", "Сохранение БД", 
                "E:/save.backup");
            Process.Start("E:\\Programs\\PostgreSQL\\12\\bin\\pg_dump.exe", 
                "--host localhost --port 5432 --username admin --format custom --blobs --verbose --file "+ path + " postgres");
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            string path = Interaction.InputBox("Введите путь к загружаемой БД:", "Загрузка БД", 
                "E:/save.backup");
            Process.Start("E:\\Programs\\PostgreSQL\\12\\bin\\pg_restore.exe", 
                "-d postgres -h localhost -U admin -p 5432 " + path);
        }
    }
}