using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text.Json;

namespace ManagPass
{
    public partial class HomeWindow : Form
    {
        private bool _isUpdatingUI = false;
        private string _currentFilePath;
        private string _masterPassword;

        // Список записей (пока пустой для нового файла)
        private List<PasswordRecord> _records = new List<PasswordRecord>();

        public HomeWindow(string filePath, string password, bool isNew, List<PasswordRecord> records = null, byte algoId = 1)
        {
            InitializeComponent();

            toolTip1.SetToolTip(isFile, isFile.Text);
            toolTip1.SetToolTip(AddGroup, "Добавить запись.");
            toolTip1.SetToolTip(DeleteGroup, "Удалить запись.");
            toolTip1.SetToolTip(nameGropBox, "Название запись.");
            toolTip1.SetToolTip(Login, "Логин.");
            toolTip1.SetToolTip(Password, "Пароль.");
            toolTip1.SetToolTip(GeneratePass, "Сгенерировать пароль (10-18 символов).");
            toolTip1.SetToolTip(AlgorithmType, "Выбор алгоритма шифрования файла.");
            toolTip1.SetToolTip(FilePass, "Пароль для открытия файла.");

            _currentFilePath = filePath;
            _masterPassword = password;

            // Заполняем ComboBox (если вы еще не сделали это вручную в свойствах)
            AlgorithmType.Items.Clear();
            AlgorithmType.Items.Add("AES-256-GCM");
            AlgorithmType.Items.Add("ChaCha20-Poly1305");

            isFile.Text = _currentFilePath;
            FilePass.Text = _masterPassword;

            if (isNew)
            {
                _records = new List<PasswordRecord>();
                AlgorithmType.SelectedIndex = 0; // По умолчанию AES
            }
            else
            {
                // Загружаем переданные записи
                _records = records ?? new List<PasswordRecord>();

                // Устанавливаем алгоритм, который был прочитан из файла
                AlgorithmType.SelectedIndex = (algoId == 2) ? 1 : 0;
            }

            // Обновляем список на экране
            RefreshList();
        }

        private void nameGropList_SelectedIndexChanged(object sender, EventArgs e)
        {
            nameGropBox.Text = nameGropList.Text;

            if (nameGropList.SelectedItem is PasswordRecord selectedRecord)
            {
                // Включаем защиту, чтобы TextChanged не сработал при программном заполнении
                _isUpdatingUI = true;

                nameGropBox.Text = selectedRecord.Title;
                Login.Text = selectedRecord.Login;
                Password.Text = selectedRecord.Password;

                _isUpdatingUI = false; // Выключаем защиту
            }
            else
            {
                // Если ничего не выбрано, очищаем поля
                _isUpdatingUI = true;
                nameGropBox.Clear();
                Login.Clear();
                Password.Clear();
                _isUpdatingUI = false;
            }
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

        private void GeneratePass_Click(object sender, EventArgs e)
        {
            const string lowerCase = "abcdefghijklmnopqrstuvwxyz";
            const string upperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string special = "!@#$%^&*()_+-=[]{}|;:,.<>?"; // Спецсимволы (по желанию можно убрать)

            // Общий пул символов, из которых будем собирать пароль
            string allChars = lowerCase + upperCase + digits + special;

            // 2. Генерируем случайную длину от 10 до 18
            // Метод GetInt32(10, 19) вернет число от 10 до 18 включительно (19 — не включается)
            int length = RandomNumberGenerator.GetInt32(10, 19);

            // 3. Собираем пароль
            StringBuilder passwordBuilder = new StringBuilder();

            for (int i = 0; i < length; i++)
            {
                // Получаем случайный индекс в пуле символов
                int index = RandomNumberGenerator.GetInt32(allChars.Length);
                passwordBuilder.Append(allChars[index]);
            }

            // 4. Выводим пароль в текстовое поле Password
            Password.Text = passwordBuilder.ToString();
        }

        private void AddGroup_Click(object sender, EventArgs e)
        {
            // 1. Блокируем автосохранение на время манипуляций со списком
            _isUpdatingUI = true;

            // 2. Создаем новую запись
            var newRecord = new PasswordRecord
            {
                Title = "Новая запись",
                Login = "",
                Password = ""
            };

            // 3. Добавляем в наш список в памяти
            _records.Add(newRecord);

            // 4. Обновляем ListBox (перерисовываем элементы)
            // Для этого нам понадобится метод RefreshList()
            RefreshList();

            // 5. Автоматически выбираем новую запись в списке
            nameGropList.SelectedItem = newRecord;

            // 6. Разблокируем автосохранение
            _isUpdatingUI = false;

            // 7. Ставим курсор в поле "Название", чтобы сразу можно было его изменить
            nameGropBox.Focus();
            nameGropBox.SelectAll();
        }

        private void RefreshList()
        {
            // 1. Полностью очищаем текущий список на экране
            nameGropList.Items.Clear();

            // 2. Проходимся по всем записям в памяти и добавляем их в ListBox
            foreach (var record in _records)
            {
                nameGropList.Items.Add(record);
            }
        }

        private void SaveFile()
        {
            try
            {
                // 1. Проверяем, что пароль не пустой
                if (string.IsNullOrWhiteSpace(FilePass.Text))
                {
                    MessageBox.Show("Пароль файла не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Сериализуем список записей в JSON
                // (Предполагается, что _records — это ваш List<PasswordRecord>)
                string jsonString = JsonSerializer.Serialize(_records);
                byte[] plainBytes = Encoding.UTF8.GetBytes(jsonString);

                // 3. Генерируем уникальную соль (Salt) для этого сохранения
                byte[] salt = new byte[16];
                RandomNumberGenerator.Fill(salt);

                // 4. Получаем ключ шифрования из пароля и соли (PBKDF2)
                byte[] key = VaultCrypto.DeriveKey(FilePass.Text, salt);

                // 5. Определяем выбранный алгоритм по индексу ComboBox
                // (0 - AES-256-GCM, 1 - ChaCha20-Poly1305)
                int selectedIndex = AlgorithmType.SelectedIndex;
                byte algoId = (selectedIndex == 1) ? (byte)2 : (byte)1; // 1 = AES, 2 = ChaCha

                byte[] cipherBytes;
                byte[] nonce;
                byte[] tag;

                // 6. Шифруем данные
                if (algoId == 2) // ChaCha20
                {
                    cipherBytes = VaultCrypto.EncryptChaCha20(plainBytes, key, out nonce, out tag);
                }
                else // AES-256-GCM
                {
                    cipherBytes = VaultCrypto.EncryptAesGcm(plainBytes, key, out nonce, out tag);
                }

                // 7. Записываем всё в файл
                using (FileStream fs = new FileStream(_currentFilePath, FileMode.Create, FileAccess.Write))
                using (BinaryWriter writer = new BinaryWriter(fs))
                {
                    writer.Write(Encoding.ASCII.GetBytes("PWM1")); // Магия (4 байта)
                    writer.Write(algoId);                          // ID алгоритма (1 байт)
                    writer.Write(salt);                            // Соль (16 байт)
                    writer.Write(nonce);                           // Nonce (12 байт)
                    writer.Write(tag);                             // Тег (16 байт)
                    writer.Write(cipherBytes);                     // Зашифрованные данные
                }

                // 8. Сообщаем об успехе
                MessageBox.Show("Файл успешно сохранён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Если что-то пошло не так (например, нет прав на запись в папку)
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void Login_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingUI) return;
            if (nameGropList.SelectedItem is PasswordRecord selectedRecord)
            {
                selectedRecord.Login = Login.Text;
            }
        }

        private void DeleteGroup_Click(object sender, EventArgs e)
        {
            // 1. Проверяем, выбрана ли какая-то запись в списке
            if (nameGropList.SelectedItem is not PasswordRecord selectedRecord)
            {
                MessageBox.Show("Сначала выберите запись для удаления.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Спрашиваем подтверждение (чтобы случайно не удалить нужное)
            var result = MessageBox.Show($"Вы уверены, что хотите удалить запись \"{selectedRecord.Title}\"?",
                                         "Подтверждение удаления",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // 3. Блокируем автосохранение, чтобы при очистке полей ничего не сломалось
                _isUpdatingUI = true;

                // 4. Удаляем из памяти и из списка на экране
                _records.Remove(selectedRecord);
                nameGropList.Items.Remove(selectedRecord);

                // 5. Очищаем текстовые поля справа, так как запись удалена
                nameGropBox.Clear();
                Login.Clear();
                Password.Clear();

                // 6. Разблокируем автосохранение
                _isUpdatingUI = false;
            }
        }

        private void nameGropBox_Leave(object sender, EventArgs e)
        {
            // Если запись не выбрана, ничего не делаем
            if (nameGropList.SelectedItem is not PasswordRecord selectedRecord) return;

            // Если название изменилось, обновляем его
            if (selectedRecord.Title != nameGropBox.Text)
            {
                selectedRecord.Title = nameGropBox.Text;

                // Обновляем визуальный список
                int currentIndex = nameGropList.SelectedIndex;

                _isUpdatingUI = true; // Защита от сброса каретки и повторного вызова SelectedIndexChanged

                nameGropList.Items[currentIndex] = selectedRecord;
                nameGropList.SelectedIndex = currentIndex; // Возвращаем выделение на место

                _isUpdatingUI = false;
            }
        }

        private void Login_Leave(object sender, EventArgs e)
        {
            if (nameGropList.SelectedItem is PasswordRecord selectedRecord)
            {
                selectedRecord.Login = Login.Text;
            }
        }

        private void Password_Leave(object sender, EventArgs e)
        {
            if (nameGropList.SelectedItem is PasswordRecord selectedRecord)
            {
                selectedRecord.Password = Password.Text;
            }
        }

        private void HomeWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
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
