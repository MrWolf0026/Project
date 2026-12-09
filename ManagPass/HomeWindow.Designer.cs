namespace ManagPass
{
    partial class HomeWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            label3 = new Label();
            groupBox2 = new GroupBox();
            FilePass = new TextBox();
            AgorithmType = new ComboBox();
            label4 = new Label();
            AddGroup = new Button();
            GeneratePass = new Button();
            label2 = new Label();
            Password = new TextBox();
            label1 = new Label();
            Login = new TextBox();
            panel1 = new Panel();
            ShowPass = new CheckBox();
            groupBox1 = new GroupBox();
            nameGropBox = new TextBox();
            nameGropList = new ListBox();
            выйтиToolStripMenuItem = new ToolStripMenuItem();
            сохранитьToolStripMenuItem = new ToolStripMenuItem();
            файлToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            DeleteGroup = new Button();
            groupBox3 = new GroupBox();
            isFile = new TextBox();
            groupBox2.SuspendLayout();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            menuStrip1.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 34);
            label3.Name = "label3";
            label3.Size = new Size(194, 31);
            label3.TabIndex = 0;
            label3.Text = "Тип шифрования";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(FilePass);
            groupBox2.Controls.Add(AgorithmType);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(12, 504);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(466, 122);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Сохраниение";
            // 
            // FilePass
            // 
            FilePass.Location = new Point(176, 77);
            FilePass.Name = "FilePass";
            FilePass.Size = new Size(284, 38);
            FilePass.TabIndex = 4;
            // 
            // AgorithmType
            // 
            AgorithmType.FormattingEnabled = true;
            AgorithmType.Items.AddRange(new object[] { "AES-256-GCM", "ChaCha20-Poly1305" });
            AgorithmType.Location = new Point(206, 31);
            AgorithmType.Name = "AgorithmType";
            AgorithmType.Size = new Size(254, 39);
            AgorithmType.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 80);
            label4.Name = "label4";
            label4.Size = new Size(164, 31);
            label4.TabIndex = 1;
            label4.Text = "Пароль файла";
            // 
            // AddGroup
            // 
            AddGroup.Location = new Point(12, 185);
            AddGroup.Name = "AddGroup";
            AddGroup.Size = new Size(173, 52);
            AddGroup.TabIndex = 10;
            AddGroup.Text = "Добавить";
            AddGroup.UseVisualStyleBackColor = true;
            AddGroup.Click += AddGroup_Click;
            // 
            // GeneratePass
            // 
            GeneratePass.Location = new Point(6, 98);
            GeneratePass.Name = "GeneratePass";
            GeneratePass.Size = new Size(228, 55);
            GeneratePass.TabIndex = 6;
            GeneratePass.Text = "Сгенерировать";
            GeneratePass.UseVisualStyleBackColor = true;
            GeneratePass.Click += GeneratePass_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 50);
            label2.Name = "label2";
            label2.Size = new Size(93, 31);
            label2.TabIndex = 3;
            label2.Text = "Пароль";
            // 
            // Password
            // 
            Password.Location = new Point(105, 47);
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.Size = new Size(355, 38);
            Password.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 6);
            label1.Name = "label1";
            label1.Size = new Size(77, 31);
            label1.TabIndex = 1;
            label1.Text = "Логин";
            // 
            // Login
            // 
            Login.Location = new Point(89, 3);
            Login.Name = "Login";
            Login.Size = new Size(371, 38);
            Login.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(ShowPass);
            panel1.Controls.Add(GeneratePass);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(Password);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(Login);
            panel1.Location = new Point(12, 331);
            panel1.Name = "panel1";
            panel1.Size = new Size(466, 167);
            panel1.TabIndex = 9;
            // 
            // ShowPass
            // 
            ShowPass.AutoSize = true;
            ShowPass.Location = new Point(240, 98);
            ShowPass.Name = "ShowPass";
            ShowPass.Size = new Size(213, 35);
            ShowPass.TabIndex = 7;
            ShowPass.Text = "Показать пароль";
            ShowPass.UseVisualStyleBackColor = true;
            ShowPass.CheckedChanged += ShowPass_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nameGropBox);
            groupBox1.Location = new Point(12, 243);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(466, 82);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Название записи";
            // 
            // nameGropBox
            // 
            nameGropBox.Location = new Point(6, 37);
            nameGropBox.Name = "nameGropBox";
            nameGropBox.Size = new Size(454, 38);
            nameGropBox.TabIndex = 0;
            // 
            // nameGropList
            // 
            nameGropList.FormattingEnabled = true;
            nameGropList.ItemHeight = 31;
            nameGropList.Location = new Point(12, 113);
            nameGropList.Name = "nameGropList";
            nameGropList.Size = new Size(466, 66);
            nameGropList.TabIndex = 7;
            nameGropList.SelectedIndexChanged += nameGropList_SelectedIndexChanged;
            // 
            // выйтиToolStripMenuItem
            // 
            выйтиToolStripMenuItem.Name = "выйтиToolStripMenuItem";
            выйтиToolStripMenuItem.Size = new Size(67, 24);
            выйтиToolStripMenuItem.Text = "Выйти";
            выйтиToolStripMenuItem.Click += выйтиToolStripMenuItem_Click;
            // 
            // сохранитьToolStripMenuItem
            // 
            сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
            сохранитьToolStripMenuItem.Size = new Size(224, 26);
            сохранитьToolStripMenuItem.Text = "Сохранить";
            сохранитьToolStripMenuItem.Click += сохранитьToolStripMenuItem_Click;
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { сохранитьToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(59, 24);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, выйтиToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(10, 3, 0, 3);
            menuStrip1.Size = new Size(489, 30);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // DeleteGroup
            // 
            DeleteGroup.Location = new Point(307, 185);
            DeleteGroup.Name = "DeleteGroup";
            DeleteGroup.Size = new Size(171, 52);
            DeleteGroup.TabIndex = 12;
            DeleteGroup.Text = "Удалить";
            DeleteGroup.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(isFile);
            groupBox3.Location = new Point(12, 28);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(466, 75);
            groupBox3.TabIndex = 13;
            groupBox3.TabStop = false;
            groupBox3.Text = "Текущий файл";
            // 
            // isFile
            // 
            isFile.Location = new Point(6, 31);
            isFile.Name = "isFile";
            isFile.ReadOnly = true;
            isFile.Size = new Size(454, 38);
            isFile.TabIndex = 1;
            // 
            // HomeWindow
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(489, 634);
            Controls.Add(groupBox3);
            Controls.Add(DeleteGroup);
            Controls.Add(groupBox2);
            Controls.Add(AddGroup);
            Controls.Add(panel1);
            Controls.Add(groupBox1);
            Controls.Add(nameGropList);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(5);
            Name = "HomeWindow";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Менеджер паролей";
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private GroupBox groupBox2;
        private Label label4;
        private Button AddGroup;
        private Button GeneratePass;
        private Label label2;
        private TextBox Password;
        private Label label1;
        private TextBox Login;
        private Panel panel1;
        private GroupBox groupBox1;
        private TextBox nameGropBox;
        private ListBox nameGropList;
        private ToolStripMenuItem выйтиToolStripMenuItem;
        private ToolStripMenuItem сохранитьToolStripMenuItem;
        private ToolStripMenuItem файлToolStripMenuItem;
        private MenuStrip menuStrip1;
        private Button DeleteGroup;
        private GroupBox groupBox3;
        private TextBox isFile;
        private CheckBox ShowPass;
        private TextBox FilePass;
        private ComboBox AgorithmType;
    }
}