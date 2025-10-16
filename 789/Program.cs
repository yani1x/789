using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть шлях до файлу: ");
        string filePath = Console.ReadLine(); 

        FileReader reader = new FileReader(); 

        reader.ReadAndDisplayFile(filePath); 
    }
}