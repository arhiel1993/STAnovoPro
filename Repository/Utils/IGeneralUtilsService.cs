namespace STAnovoPro.Repository.Utils
{
    public interface IGeneralUtilsService
    {
        //public string EncryptString(string plainText, string key);
        public string EncryptObject<T>(T obj, string key);
        public T DecryptObject<T>(string cipherText, string key);
        //public string DecryptString(string cipherText, string key);
    }
}
