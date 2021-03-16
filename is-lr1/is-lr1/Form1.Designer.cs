namespace is_lr1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.initBtn = new System.Windows.Forms.Button();
            this.state = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.server = new System.Windows.Forms.TextBox();
            this.port = new System.Windows.Forms.TextBox();
            this.user = new System.Windows.Forms.TextBox();
            this.password = new System.Windows.Forms.TextBox();
            this.database = new System.Windows.Forms.TextBox();
            this.openConnection = new System.Windows.Forms.Button();
            this.closeConnection = new System.Windows.Forms.Button();
            this.viewTable = new System.Windows.Forms.Button();
            this.addRow = new System.Windows.Forms.Button();
            this.deleteRow = new System.Windows.Forms.Button();
            this.idRow = new System.Windows.Forms.TextBox();
            this.nameRow = new System.Windows.Forms.TextBox();
            this.helpLable = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize) (this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // initBtn
            // 
            this.initBtn.Location = new System.Drawing.Point(180, 82);
            this.initBtn.Name = "initBtn";
            this.initBtn.Size = new System.Drawing.Size(124, 45);
            this.initBtn.TabIndex = 0;
            this.initBtn.Text = "Инициализировать соединение";
            this.initBtn.UseVisualStyleBackColor = true;
            this.initBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // state
            // 
            this.state.Location = new System.Drawing.Point(209, 144);
            this.state.Name = "state";
            this.state.Size = new System.Drawing.Size(75, 23);
            this.state.TabIndex = 1;
            this.state.Text = "Closed";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(389, 58);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(351, 318);
            this.dataGridView1.TabIndex = 2;
            // 
            // server
            // 
            this.server.Location = new System.Drawing.Point(48, 43);
            this.server.Name = "server";
            this.server.Size = new System.Drawing.Size(100, 20);
            this.server.TabIndex = 3;
            this.server.Text = "Server=127.0.0.1";
            // 
            // port
            // 
            this.port.Location = new System.Drawing.Point(48, 69);
            this.port.Name = "port";
            this.port.Size = new System.Drawing.Size(100, 20);
            this.port.TabIndex = 4;
            this.port.Text = "Port=5432";
            // 
            // user
            // 
            this.user.Location = new System.Drawing.Point(48, 95);
            this.user.Name = "user";
            this.user.Size = new System.Drawing.Size(100, 20);
            this.user.TabIndex = 5;
            this.user.Text = "User ID=postgres";
            // 
            // password
            // 
            this.password.Location = new System.Drawing.Point(48, 121);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(100, 20);
            this.password.TabIndex = 6;
            this.password.Text = "Password=admin";
            // 
            // database
            // 
            this.database.Location = new System.Drawing.Point(48, 147);
            this.database.Name = "database";
            this.database.Size = new System.Drawing.Size(100, 20);
            this.database.TabIndex = 7;
            this.database.Text = "Database=postgres";
            // 
            // openConnection
            // 
            this.openConnection.Location = new System.Drawing.Point(48, 213);
            this.openConnection.Name = "openConnection";
            this.openConnection.Size = new System.Drawing.Size(90, 41);
            this.openConnection.TabIndex = 8;
            this.openConnection.Text = "Открыть соединение";
            this.openConnection.UseVisualStyleBackColor = true;
            this.openConnection.Click += new System.EventHandler(this.openConnection_Click);
            // 
            // closeConnection
            // 
            this.closeConnection.Location = new System.Drawing.Point(180, 213);
            this.closeConnection.Name = "closeConnection";
            this.closeConnection.Size = new System.Drawing.Size(90, 41);
            this.closeConnection.TabIndex = 9;
            this.closeConnection.Text = "Закрыть соединение";
            this.closeConnection.UseVisualStyleBackColor = true;
            this.closeConnection.Click += new System.EventHandler(this.closeConnection_Click);
            // 
            // viewTable
            // 
            this.viewTable.Location = new System.Drawing.Point(48, 291);
            this.viewTable.Name = "viewTable";
            this.viewTable.Size = new System.Drawing.Size(90, 34);
            this.viewTable.TabIndex = 10;
            this.viewTable.Text = "Просмотр таблицы";
            this.viewTable.UseVisualStyleBackColor = true;
            this.viewTable.Click += new System.EventHandler(this.viewTable_Click);
            // 
            // addRow
            // 
            this.addRow.Location = new System.Drawing.Point(48, 331);
            this.addRow.Name = "addRow";
            this.addRow.Size = new System.Drawing.Size(90, 34);
            this.addRow.TabIndex = 11;
            this.addRow.Text = "Добавить запись";
            this.addRow.UseVisualStyleBackColor = true;
            this.addRow.Click += new System.EventHandler(this.addRow_Click);
            // 
            // deleteRow
            // 
            this.deleteRow.Location = new System.Drawing.Point(48, 371);
            this.deleteRow.Name = "deleteRow";
            this.deleteRow.Size = new System.Drawing.Size(90, 34);
            this.deleteRow.TabIndex = 12;
            this.deleteRow.Text = "Удалить запись";
            this.deleteRow.UseVisualStyleBackColor = true;
            this.deleteRow.Click += new System.EventHandler(this.deleteRow_Click);
            // 
            // idRow
            // 
            this.idRow.Location = new System.Drawing.Point(180, 379);
            this.idRow.Name = "idRow";
            this.idRow.Size = new System.Drawing.Size(100, 20);
            this.idRow.TabIndex = 13;
            this.idRow.Text = "id=";
            // 
            // nameRow
            // 
            this.nameRow.Location = new System.Drawing.Point(180, 339);
            this.nameRow.Name = "nameRow";
            this.nameRow.Size = new System.Drawing.Size(100, 20);
            this.nameRow.TabIndex = 14;
            // 
            // helpLable
            // 
            this.helpLable.Location = new System.Drawing.Point(179, 324);
            this.helpLable.Name = "helpLable";
            this.helpLable.Size = new System.Drawing.Size(125, 12);
            this.helpLable.TabIndex = 15;
            this.helpLable.Text = "Значение поля name:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.helpLable);
            this.Controls.Add(this.nameRow);
            this.Controls.Add(this.idRow);
            this.Controls.Add(this.deleteRow);
            this.Controls.Add(this.addRow);
            this.Controls.Add(this.viewTable);
            this.Controls.Add(this.closeConnection);
            this.Controls.Add(this.openConnection);
            this.Controls.Add(this.database);
            this.Controls.Add(this.password);
            this.Controls.Add(this.user);
            this.Controls.Add(this.port);
            this.Controls.Add(this.server);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.state);
            this.Controls.Add(this.initBtn);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize) (this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label helpLable;

        private System.Windows.Forms.TextBox nameRow;

        private System.Windows.Forms.TextBox idRow;

        private System.Windows.Forms.Button addRow;
        private System.Windows.Forms.Button deleteRow;

        private System.Windows.Forms.Button viewTable;

        private System.Windows.Forms.Button closeConnection;
        private System.Windows.Forms.Button openConnection;

        private System.Windows.Forms.TextBox database;

        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.TextBox user;

        private System.Windows.Forms.TextBox port;

        private System.Windows.Forms.TextBox server;

        private System.Windows.Forms.DataGridView dataGridView1;

        private System.Windows.Forms.Label state;

        private System.Windows.Forms.Button initBtn;

        #endregion
    }
}