namespace ManagPass
{
    partial class StartWindow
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ShowPass = new CheckBox();
            PasswordBox = new TextBox();
            groupBox1 = new GroupBox();
            groupBox3 = new GroupBox();
            OpenFile = new Button();
            groupBox2 = new GroupBox();
            WayBox = new TextBox();
            ReviewBtn = new Button();
            ExitBtn = new Button();
            CreateBtn = new Button();
            menuStrip1 = new MenuStrip();
            помощьToolStripMenuItem = new ToolStripMenuItem();
            toolTip1 = new ToolTip(components);
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // ShowPass
            // 
            ShowPass.AutoSize = true;
            ShowPass.Location = new Point(7, 81);
            ShowPass.Name = "ShowPass";
            ShowPass.Size = new Size(213, 35);
            ShowPass.TabIndex = 0;
            ShowPass.Text = "Показать пароль";
            ShowPass.UseVisualStyleBackColor = true;
            ShowPass.CheckedChanged += ShowPass_CheckedChanged;
            // 
            // PasswordBox
            // 
            PasswordBox.Location = new Point(6, 37);
            PasswordBox.Name = "PasswordBox";
            PasswordBox.PasswordChar = '*';
            PasswordBox.Size = new Size(366, 38);
            PasswordBox.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Location = new Point(12, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(528, 319);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Открыть существующий файл";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(OpenFile);
            groupBox3.Controls.Add(PasswordBox);
            groupBox3.Controls.Add(ShowPass);
            groupBox3.Location = new Point(6, 179);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(512, 130);
            groupBox3.TabIndex = 11;
            groupBox3.TabStop = false;
            groupBox3.Text = "Пароль";
            // 
            // OpenFile
            // 
            OpenFile.Location = new Point(384, 24);
            OpenFile.Name = "OpenFile";
            OpenFile.Size = new Size(122, 100);
            OpenFile.TabIndex = 9;
            OpenFile.Text = "Открыть";
            OpenFile.UseVisualStyleBackColor = true;
            OpenFile.Click += OpenFile_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(WayBox);
            groupBox2.Controls.Add(ReviewBtn);
            groupBox2.Location = new Point(6, 37);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(512, 136);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Путь";
            // 
            // WayBox
            // 
            WayBox.Location = new Point(6, 37);
            WayBox.Name = "WayBox";
            WayBox.ReadOnly = true;
            WayBox.Size = new Size(500, 38);
            WayBox.TabIndex = 4;
            // 
            // ReviewBtn
            // 
            ReviewBtn.Location = new Point(379, 81);
            ReviewBtn.Name = "ReviewBtn";
            ReviewBtn.Size = new Size(127, 48);
            ReviewBtn.TabIndex = 11;
            ReviewBtn.Text = "Обзор";
            ReviewBtn.UseVisualStyleBackColor = true;
            ReviewBtn.Click += button1_Click;
            // 
            // ExitBtn
            // 
            ExitBtn.Location = new Point(418, 352);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(122, 49);
            ExitBtn.TabIndex = 8;
            ExitBtn.Text = "Выйти";
            ExitBtn.UseVisualStyleBackColor = true;
            ExitBtn.Click += ExitBtn_Click;
            // 
            // CreateBtn
            // 
            CreateBtn.Location = new Point(12, 352);
            CreateBtn.Name = "CreateBtn";
            CreateBtn.Size = new Size(226, 49);
            CreateBtn.TabIndex = 9;
            CreateBtn.Text = "Создать новый файл";
            CreateBtn.UseVisualStyleBackColor = true;
            CreateBtn.Click += CreateBtn_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { помощьToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(551, 28);
            menuStrip1.TabIndex = 10;
            menuStrip1.Text = "menuStrip1";
            // 
            // помощьToolStripMenuItem
            // 
            помощьToolStripMenuItem.Name = "помощьToolStripMenuItem";
            помощьToolStripMenuItem.Size = new Size(83, 24);
            помощьToolStripMenuItem.Text = "Помощь";
            помощьToolStripMenuItem.Click += помощьToolStripMenuItem_Click;
            // 
            // toolTip1
            // 
            toolTip1.Popup += toolTip1_Popup;
            // 
            // StartWindow
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(551, 411);
            Controls.Add(CreateBtn);
            Controls.Add(ExitBtn);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(5);
            Name = "StartWindow";
            Text = "Окно входа";
            FormClosing += StartWindow_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox ShowPass;
        private TextBox PasswordBox;
        private GroupBox groupBox1;
        private Button ExitBtn;
        private Button CreateBtn;
        private TextBox WayBox;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem помощьToolStripMenuItem;
        private ToolTip toolTip1;
        private Button ReviewBtn;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private Button OpenFile;
    }
}
