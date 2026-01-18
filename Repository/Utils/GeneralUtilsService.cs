using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace STAnovoPro.Repository.Utils
{
    public class GeneralUtilsService : IGeneralUtilsService
    {
        public string EncryptObject<T>(T obj, string key)
        {
            // Serializar el objeto a un string JSON
            string json = JsonSerializer.Serialize(obj);

            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] iv = new byte[16]; // Vector de inicialización

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (var ms = new MemoryStream())
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    using (var writer = new StreamWriter(cs))
                    {
                        writer.Write(json);
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public T DecryptObject<T>(string cipherText, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] iv = new byte[16];

            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (var ms = new MemoryStream(cipherBytes))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                {
                    using (var reader = new StreamReader(cs))
                    {
                        string json = reader.ReadToEnd();
                        // Deserializar el JSON al tipo original
                        return JsonSerializer.Deserialize<T>(json);
                    }
                }
            }
        }
        //public string EncryptString(string plainText, string key)
        //{
        //    byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        //    byte[] iv = new byte[16]; // Initialization vector (can also be randomized and stored)

        //    using (Aes aes = Aes.Create())
        //    {
        //        aes.Key = keyBytes;
        //        aes.IV = iv;

        //        ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        //        using (var ms = new MemoryStream())
        //        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
        //        {
        //            using (var writer = new StreamWriter(cs))
        //            {
        //                writer.Write(plainText);
        //            }
        //            return Convert.ToBase64String(ms.ToArray());
        //        }
        //    }
        //}

        //public string DecryptString(string cipherText, string key)
        //{
        //    byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        //    byte[] iv = new byte[16];

        //    using (Aes aes = Aes.Create())
        //    {
        //        aes.Key = keyBytes;
        //        aes.IV = iv;

        //        ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        //        using (var ms = new MemoryStream(Convert.FromBase64String(cipherText)))
        //        using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
        //        {
        //            using (var reader = new StreamReader(cs))
        //            {
        //                return reader.ReadToEnd();
        //            }
        //        }
        //    }
        //}
    }
}
