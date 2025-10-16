using System;
using System.IO;

/// <summary>
/// Клас, який уміє читати вміст файлу і виводити його на консоль.
/// Має власні обробники виключень.
/// </summary>
public class FileReader
{
    // 🔹 Власні типи виключень:

    /// <summary>
    /// Викидається, якщо файл не знайдено
    /// </summary>
    public class FileNotFoundCustomException : Exception
    {
        public FileNotFoundCustomException(string message) : base(message) { }
    }

    /// <summary>
    /// Викидається, якщо файл не доступний для запису
    /// </summary>
    public class FileNotWritableException : Exception
    {
        public FileNotWritableException(string message) : base(message) { }
    }

  
    public class FileTooLongException : Exception
    {
        public FileTooLongException(string message) : base(message) { }
    }

    public void ReadAndDisplayFile(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundCustomException($"Файл '{filePath}' не знайдено.");

            FileInfo fileInfo = new FileInfo(filePath);
            if (fileInfo.IsReadOnly)
                throw new FileNotWritableException($"Файл '{filePath}' недоступний для запису.");

            string[] lines = File.ReadAllLines(filePath);

            if (lines.Length > 100)
                throw new FileTooLongException("Файл містить більше 100 рядків!");

            Console.WriteLine("Вміст файлу:");
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }
        catch (FileNotFoundCustomException ex)
        {
            Console.WriteLine($" Помилка: {ex.Message}");
        }
        catch (FileNotWritableException ex)
        {
            Console.WriteLine($"  Помилка доступу: {ex.Message}");
        }
        catch (FileTooLongException ex)
        {
            Console.WriteLine($" Помилка розміру файлу: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Невідома помилка: {ex.Message}");
        }
    }
}