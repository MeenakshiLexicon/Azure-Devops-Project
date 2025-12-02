using System.Security.Cryptography;
using System.Text;

namespace RiskApi.Application.Services
{
    public static class EncryptionHelper
    {
        // 32-byte key for AES-256
        private static readonly byte[] Key = Encoding.UTF8.GetBytes("12345678901234567890123456789012"); 
        // 16-byte IV for AES
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("1234567890123456"); 

        public static string EncryptString(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = Key;
            aes.IV = IV;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(plainText);
            }

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string DecryptString(string cipherTextBase64)
        {
            var cipherBytes = Convert.FromBase64String(cipherTextBase64);
            using var aes = Aes.Create();
            aes.Key = Key;
            aes.IV = IV;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream(cipherBytes);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }
    }
}
