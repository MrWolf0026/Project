namespace ManagPass
{
    public partial class StartWindow : Form
    {
        public StartWindow()
        {
            InitializeComponent();

            toolTip1.SetToolTip(WayBox, "Путь файла");
            toolTip1.SetToolTip(PasswordBox, "Здесь вводится пароль для открытия файла.");
            toolTip1.SetToolTip(ExitBtn, "Закрыть приложение.");
            toolTip1.SetToolTip(CreateBtn, "Начало работы с пустым файлом.");
            toolTip1.SetToolTip(ShowPass, "Показать пароль.");
            toolTip1.SetToolTip(ReviewBtn, "Выбрать файл с паролями.");
        }

        private void помощьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вас приветствует программа \"Менеджер паролей\"!\n\n" +
                "Чтобы получить информацию о конкретном элементе, вы можете навести на него курсор, после чего появится всплывающая подсказка.");
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void ShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (ShowPass.Checked == true)
            {
                PasswordBox.PasswordChar = '\0';
            }


            if (ShowPass.Checked == false)
            {
                PasswordBox.PasswordChar = '*';
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Password Manager Files (*.pmf)|*.pmf|All files (*.*)|*.*";
                ofd.Title = "Выберите файл";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    WayBox.Text = ofd.FileName;
                }
            }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CreateBtn_Click(object sender, EventArgs e)
        {
            // 1. Проверяем, ввел ли пользователь пароль
            if (string.IsNullOrWhiteSpace(PasswordBox.Text))
            {
                MessageBox.Show("Для создания нового файла необходимо ввести пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PasswordBox.Focus();
                return;
            }

            // 2. Открываем диалог сохранения файла
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Password Manager Files (*.pmf)|*.pmf|All files (*.*)|*.*";
                sfd.Title = "Создать новое хранилище паролей";
                sfd.DefaultExt = "pmf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // 3. Запоминаем выбранный путь
                    string filePath = sfd.FileName;
                    string password = WayBox.Text;

                    // 4. Скрываем окно входа и открываем главное окно
                    // Передаем путь, пароль и флаг, что файл новый (список записей будет пустым)
                    HomeWindow mainForm = new HomeWindow(filePath, password, isNew: true);

                    this.Hide();
                    mainForm.ShowDialog();
                }
            }
        }
    }
}
