using System;
using System.IO;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Выберите что то из списка:");
            Console.WriteLine(" 1 - посмотреть инф-ю о файле \n 2 - открыть файл \n 3 - записать текст в файл \n 4 - удалить указаный файл \n 5 - создать файл");
            string num = Console.ReadLine();
            string path = "";
            switch (num)
            {
                case "1":
                    Console.WriteLine("Введите путь до файла:");
                    path = Console.ReadLine();
                    FileInfo info_f = new FileInfo(path);
                    Console.WriteLine($"Имя файла: {info_f.Name}");
                    Console.WriteLine($"Размер файла: {info_f.Length}");
                    Console.WriteLine($"Время создания файла: {info_f.CreationTime}");

                    break;
                case "2":
                    Console.WriteLine("Введите путь до файла:");
                    path = Console.ReadLine();

                    string text = File.ReadAllText(path);
                    Console.WriteLine(text);
                    break;
                case "3":
                    Console.WriteLine("Введите путь до файла:");
                    path = Console.ReadLine();

                    Console.WriteLine("Введите какой тест записать в файл");
                    string inText = Console.ReadLine();
                    try
                    {
                        File.WriteAllText(path, inText);
                        Console.WriteLine("Успешно");
                    }

                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }

                    break;
                case "4":
                    Console.WriteLine("Введите путь до файла:");
                    path = Console.ReadLine();

                    try 
                    {
                        File.Delete(path);
                    }

                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                    break;
                case "5":
                    Console.WriteLine("Введите путь до файла:");
                    path = Console.ReadLine();

                    try
                    {
                        File.Create(path);
                    }

                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                    }
                    break;
            }
        }
    }
}