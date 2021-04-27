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

        private void button1_Click(object sender, EventArgs e) //обработчик клика по кнопке "Сохранить БД"
        {
            string path = Interaction.InputBox("Укажите путь до места сохранения БД", "Сохранение БД", 
                "E:/save.backup"); //строка пути до места сохранения дампа БД, получаемая из диалогового окна
            Process.Start("E:\\Programs\\PostgreSQL\\12\\bin\\pg_dump.exe", 
                "--host localhost --port 5432 --username admin --format custom --blobs --verbose --file "+ path + " postgres"); //запуск процесса pg_dump.exe с параметрами и указанием пути сохранения дампа
        }

        private void button2_Click(object sender, EventArgs e) //обработчик клика по кнопке "Восстановить БД"
        {
            string path = Interaction.InputBox("Укажите путь к файлу загружаемой БД:", "Загрузка БД", 
                "E:/save.backup"); //строка пути до места хранения дампа БД, получаемая из диалогового окна
            Process.Start("E:\\Programs\\PostgreSQL\\12\\bin\\pg_restore.exe", 
                "-d postgres -h localhost -U admin -p 5432 " + path); //запуск процесса pg_restore.exe с параметрами и указанием пути до сохраненного дампа
        }
        
        private void toolStripMenuItem1_Click(object sender, EventArgs e) //обработчик клика по пункту меню "Сохранить БД"
        {
            string path = Interaction.InputBox("Укажите путь до места сохранения БД", "Сохранение БД", 
                "E:/save.backup"); //строка пути до места сохранения дампа БД, получаемая из диалогового окна
            Process.Start("E:\\Programs\\PostgreSQL\\12\\bin\\pg_dump.exe", 
                "--host localhost --port 5432 --username admin --format custom --blobs --verbose --file "+ path + " postgres"); //запуск процесса pg_dump.exe с параметрами и указанием пути сохранения дампа
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e) //обработчик клика по пункту меню "Восстановить БД"
        {
            string path = Interaction.InputBox("Введите путь к файлу загружаемой БД:", "Загрузка БД", 
                "E:/save.backup"); //строка пути до места хранения дампа БД, получаемая из диалогового окна
            Process.Start("E:\\Programs\\PostgreSQL\\12\\bin\\pg_restore.exe", 
                "-d postgres -h localhost -U admin -p 5432 " + path); //запуск процесса pg_restore.exe с параметрами и указанием пути до сохраненного дампа
        }
    }
}