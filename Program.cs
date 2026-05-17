using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public class DiffieHellmanInteractive
{
    public static void Main()
    {
        // Налаштування консолі для коректного відображення українського тексту
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=========================================================================");
        Console.WriteLine("    ІНТЕРАКТИВНА ДЕМОНСТРАЦІЯ ПРОТОКОЛУ ДІФФІ-ГЕЛЛМАНА ТА AES            ");
        Console.WriteLine("=========================================================================");

        // КРОК 1: Інтерактивне введення загальних параметрів (p та g)
        Console.WriteLine("--- КРОК 1: ВВЕДЕННЯ ЗАГАЛЬНИХ ПАРАМЕТРІВ ---");

        long p;
        while (true)
        {
            Console.Write("Введіть спільне ПРОСТЕ число p (наприклад, 23, 79, 101): ");
            if (long.TryParse(Console.ReadLine(), out p) && IsPrime(p))
            {
                break;
            }
            Console.WriteLine("[ПОМИЛКА]: Число повинно бути простим (ділитися тільки на 1 і на себе). Спробуйте ще раз.");
        }

        Console.Write($"Введіть спільне число g (примітивний корінь для {p}, наприклад, 5): ");
        long g = long.Parse(Console.ReadLine());

        Console.WriteLine($"\n[ПАРАМЕТРИ ПРИЙНЯТО]: p = {p}, g = {g}\n");

        // КРОК 2: Введення секретних ключів користувачами
        Console.WriteLine("--- КРОК 2: ВВЕДЕННЯ ЗАКРИТИХ КЛЮЧІВ (Ціле число) ---");

        Console.Write("АЛІСА, введіть свій таємний закритий ключ (a): ");
        long aSecret = long.Parse(Console.ReadLine());

        Console.Write("МІША, введіть свій таємний закритий ключ (b): ");
        long bSecret = long.Parse(Console.ReadLine());

        // Розрахунок відкритих ключів
        long aPublic = PowerModulo(g, aSecret, p); // A = (g^a) % p
        long bPublic = PowerModulo(g, bSecret, p); // B = (g^b) % p

        Console.WriteLine("\n--- КРОК 3: РОЗРАХУНОК ВІДКРИТИХ КЛЮЧІВ ТА ОБМІН ---");
        Console.WriteLine($"[АЛІСА] Сформувала відкритий ключ (A) = (g^a) % p = {aPublic}");
        Console.WriteLine($"[МІША] Сформував відкритий ключ (B) = (g^b) % p = {bPublic}");
        Console.WriteLine("Відбувається обмін відкритими ключами по незахищеному каналу зв'язку...");

        // КРОК 3: Обчислення спільного секрету
        long aSharedSecret = PowerModulo(bPublic, aSecret, p); // K = (B^a) % p
        long bSharedSecret = PowerModulo(aPublic, bSecret, p); // K = (A^b) % p

        Console.WriteLine($"\n[АЛІСА] Обчислила спільний секрет: (B^a) % p = {aSharedSecret}");
        Console.WriteLine($"[МІША] Обчислив спільний секрет: (A^b) % p = {bSharedSecret}");

        if (aSharedSecret == bSharedSecret)
        {
            Console.WriteLine($"\n[УСПІХ]: Спільні ключі збігаються! Спільний секрет = {aSharedSecret}\n");
        }
        else
        {
            Console.WriteLine("\n[ПОМИЛКА]: Спільні ключі НЕ збігаються! Перевірте правильність математичних параметрів.");
            return;
        }

        // Перетворення числа на ключ для шифрування AES
        byte[] keyBytes = SHA256.HashData(BitConverter.GetBytes(aSharedSecret));

        // КРОК 4: Шифрування тексту Алісою
        Console.WriteLine("--- КРОК 4: ШИФРУВАННЯ ТА ПІДПИСАННЯ ДАНИХ (АЛІСА) ---");
        string poem = "Як умру, то поховайте\nМене на могилі\nСеред степу широкого\nНа Вкраїні милій,\nЩоб лани широкополі,\nІ Дніпро, і кручі\nБуло видно, було чути,\nЯк реве ревучий.\nПоховайте та вставайте,\nКайдани порвіте\nІ вражою злою кров’ю\nВолю окропіте.\nІ мене в сем’ї великій,\nВ сем’ї вольній, новій,\nНе забудьте пом’янути\nНезлим тихим словом.";

        Console.WriteLine("Текст уривку «Заповіту» для відправки:");
        Console.WriteLine($"\"\"\"\n{poem}\n\"\"\"");

        string encryptedData = EncryptText(poem, keyBytes);
        Console.WriteLine($"\n[АЛІСА]: Текст успішно зашифровано.");
        Console.WriteLine($"Шифротекст в каналі (Base64): {encryptedData}\n");

        // КРОК 5: Дешифрування та валідація Мішею
        Console.WriteLine("--- КРОК 5: ДЕШИФРУВАННЯ ТА ВАЛІДАЦІЯ (МІША) ---");
        try
        {
            string decryptedData = DecryptText(encryptedData, keyBytes);
            Console.WriteLine("[МІША]: Дешифрування пройшло успішно. Ключ правильний, дані ВАЛІДНІ!");
            Console.WriteLine("Отриманий та розшифрований текст вірша:");
            Console.WriteLine($"\"\"\"\n{decryptedData}\n\"\"\"");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[МІША]: [ПОМИЛКА ВАЛІДАЦІЇ] Не вдалося розшифрувати дані. Ключ не підходить! {ex.Message}");
        }

        Console.WriteLine("\n=========================================================================");
        Console.WriteLine("Натисніть будь-яку клавішу для виходу з програми...");
        Console.ReadKey();
    }

    // Швидке піднесення до степеня за модулем: (baseNumber^exponent) % modulo
    private static long PowerModulo(long baseNumber, long exponent, long modulo)
    {
        long result = 1;
        baseNumber = baseNumber % modulo;
        while (exponent > 0)
        {
            if (exponent % 2 == 1)
                result = (result * baseNumber) % modulo;
            exponent = exponent >> 1;
            baseNumber = (baseNumber * baseNumber) % modulo;
        }
        return result;
    }

    // Перевірка, чи є число простим (для валідації p)
    private static bool IsPrime(long number)
    {
        if (number <= 1) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        var boundary = (long)Math.Floor(Math.Sqrt(number));

        for (long i = 3; i <= boundary; i += 2)
            if (number % i == 0) return false;

        return true;
    }

    // Шифрування AES
    private static string EncryptText(string plainText, byte[] key)
    {
        using Aes aes = Aes.Create();
        aes.Key = key;
        aes.GenerateIV();
        byte[] iv = aes.IV;

        using MemoryStream ms = new();
        ms.Write(iv, 0, iv.Length);

        using (CryptoStream cs = new(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
        using (StreamWriter sw = new(cs, Encoding.UTF8))
        {
            sw.Write(plainText);
        }
        return Convert.ToBase64String(ms.ToArray());
    }

    // Дешифрування AES
    private static string DecryptText(string cipherText, byte[] key)
    {
        byte[] allBytes = Convert.FromBase64String(cipherText);
        using MemoryStream ms = new(allBytes);

        byte[] iv = new byte[16];
        int bytesRead = ms.Read(iv, 0, iv.Length);
        if (bytesRead < iv.Length) throw new CryptographicException("Некоректний вектор IV");

        using Aes aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;

        using CryptoStream cs = new(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using StreamReader sr = new(cs, Encoding.UTF8);
        return sr.ReadToEnd();
    }
}