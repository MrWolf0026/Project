using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;
using System.Text.Json;

namespace ManagPass
{
    class VaultCrypto
    {
        // Размеры солей, Nonce (векторов) и тегов (меток целостности)
        public const int SaltSize = 16;
        public const int NonceSize = 12;
        public const int TagSize = 16;
        public const int KeySize = 32; // 256 бит

        // Генерация 256-битного ключа из пароля и соли (PBKDF2)
        public static byte[] DeriveKey(string password, byte[] salt)
        {
            // 100 000 итераций — хороший баланс безопасности и скорости
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            return pbkdf2.GetBytes(KeySize);
        }

        // ================= AES-256-GCM =================
        public static byte[] EncryptAesGcm(byte[] plainBytes, byte[] key, out byte[] nonce, out byte[] tag)
        {
            nonce = new byte[NonceSize];
            RandomNumberGenerator.Fill(nonce); // Генерируем случайный Nonce

            byte[] cipherBytes = new byte[plainBytes.Length];
            tag = new byte[TagSize];

            using var aes = new AesGcm(key, TagSize);
            aes.Encrypt(nonce, plainBytes, cipherBytes, tag); // Шифруем и считаем тег[reference:1]

            return cipherBytes;
        }

        public static byte[] DecryptAesGcm(byte[] cipherBytes, byte[] key, byte[] nonce, byte[] tag)
        {
            byte[] plainBytes = new byte[cipherBytes.Length];
            using var aes = new AesGcm(key, TagSize);
            // Если файл был изменён, этот метод выбросит исключение AuthenticationTagMismatchException
            aes.Decrypt(nonce, cipherBytes, tag, plainBytes); 
            return plainBytes;
        }

        // ================= ChaCha20-Poly1305 =================
        public static byte[] EncryptChaCha20(byte[] plainBytes, byte[] key, out byte[] nonce, out byte[] tag)
        {
            if (!ChaCha20Poly1305.IsSupported)
                throw new PlatformNotSupportedException("ChaCha20-Poly1305 не поддерживается на этой ОС.");

            nonce = new byte[NonceSize];
            RandomNumberGenerator.Fill(nonce);

            byte[] cipherBytes = new byte[plainBytes.Length];
            tag = new byte[TagSize];

            using var chacha = new ChaCha20Poly1305(key);
            chacha.Encrypt(nonce, plainBytes, cipherBytes, tag); //[reference:3]

            return cipherBytes;
        }

        public static byte[] DecryptChaCha20(byte[] cipherBytes, byte[] key, byte[] nonce, byte[] tag)
        {
            byte[] plainBytes = new byte[cipherBytes.Length];
            using var chacha = new ChaCha20Poly1305(key);
            chacha.Decrypt(nonce, cipherBytes, tag, plainBytes); //[reference:4]
            return plainBytes;
        }
        public static List<PasswordRecord> LoadVault(string filePath, string password, out byte algoId)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (BinaryReader reader = new BinaryReader(fs))
            {
                // 1. Читаем заголовок
                string magic = Encoding.ASCII.GetString(reader.ReadBytes(4));
                if (magic != "PWM1")
                    throw new Exception("Неверный формат файла или файл поврежден.");

                algoId = reader.ReadByte();
                byte[] salt = reader.ReadBytes(SaltSize);
                byte[] nonce = reader.ReadBytes(NonceSize);
                byte[] tag = reader.ReadBytes(TagSize);

                // Читаем оставшуюся часть файла (шифротекст)
                long remainingBytes = fs.Length - fs.Position;
                byte[] cipherBytes = reader.ReadBytes((int)remainingBytes);

                // 2. Получаем ключ
                byte[] key = DeriveKey(password, salt);

                // 3. Расшифровываем
                byte[] plainBytes;
                if (algoId == 2)
                    plainBytes = DecryptChaCha20(cipherBytes, key, nonce, tag);
                else
                    plainBytes = DecryptAesGcm(cipherBytes, key, nonce, tag);

                // 4. Превращаем JSON обратно в список
                string json = Encoding.UTF8.GetString(plainBytes);
                return JsonSerializer.Deserialize<List<PasswordRecord>>(json);
            }
        }
    }
}
