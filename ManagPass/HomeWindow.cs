using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagPass
{
    public partial class HomeWindow : Form
    {
        private bool _isUpdatingUI = false;
        private string _currentFilePath;
        private string _masterPassword;

        // Список записей (пока пустой для нового файла)
        private List<PasswordRecord> _records = new List<PasswordRecord>();

        public HomeWindow(string filePath, string password, bool isNew)
        {
            InitializeComponent();

            _currentFilePath = filePath;
            _masterPassword = password;

            // Отображаем путь в интерфейсе
            isFile.Text = _currentFilePath;

            // Подставляем пароль в поле "Пароль файла"
            FilePass.Text = password;

            if (!isNew)
            {
                // ЗДЕСЬ ПОЗЖЕ БУДЕТ КОД РАСШИФРОВКИ И ЧТЕНИЯ ФАЙЛА
                // (если файл открывается существующий)
            }
            else
            {
                // Для нового файла просто ставим алгоритм по умолчанию (например, AES)
                AgorithmType.SelectedIndex = 0;
            }

            // Обновляем ListBox (пока пустой)
            //RefreshList();
        }

        private void nameGropList_SelectedIndexChanged(object sender, EventArgs e)
        {
            nameGropBox.Text = nameGropList.Text;
        }

        private void помощьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вас приветствует программа \"Менеджер паролей\"!\n\n" +
                "");
        }

        private void выйтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowPass.Checked == true)
            {
                Password.PasswordChar = '\0';
            }


            if (ShowPass.Checked == false)
            {
                Password.PasswordChar = '*';
            }
        }
    }

    public class PasswordRecord
    {
        public string Title { get; set; } = "";
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";

        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(Title) ? "(Без названия)" : Title;
        }
    }
}
