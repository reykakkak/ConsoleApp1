using System.Security.Cryptography;
using System.Text;
class GOST28147
{
    private static readonly byte[] SBox = new byte[]
    {
        4, 10, 9, 2, 13, 8, 0, 14,
        6, 11, 1, 12, 7, 15, 5, 3
    };
    static void Main()
    {
        string message = "Красовская";
        Console.WriteLine("Исходное сообщение: " + message);
        byte[] key = GenerateKey();
        Console.WriteLine("Сгенерированный ключ: " + BitConverter.ToString(key));
        byte[] encrypted = Encrypt(Encoding.UTF8.GetBytes(message), key);
        byte[] decrypted = Decrypt(encrypted, key);
        Console.WriteLine("Зашифрованное сообщение: " + BitConverter.ToString(encrypted));
        Console.WriteLine("Расшифрованное сообщение: " + Encoding.UTF8.GetString(decrypted));
    }
    static byte[] GenerateKey()
    {
        using (var rng = new RNGCryptoServiceProvider())
        {
            byte[] key = new byte[32];
            rng.GetBytes(key);
            return key;
        }
    }
    static byte[] Encrypt(byte[] data, byte[] key)
    {
        byte[] result = new byte[data.Length];
        for (int i = 0; i < data.Length; i++)
        {
            result[i] = (byte)(data[i] ^ key[i % key.Length]); // Простейшее XOR-шифрование
        }
        return result;
    }
    static byte[] Decrypt(byte[] data, byte[] key)
    {
        return Encrypt(data, key); // Симметричное шифрование позволяет использовать тот же алгоритм
    }
}