using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("1 - Шифрування");
        Console.WriteLine("2 - Розшифрування");
        Console.Write("Вибір: ");

        int choice = int.Parse(Console.ReadLine());

        Console.Write("Введіть ім'я файлу: ");
        string fileName = Console.ReadLine();

        Console.Write("Введіть пароль: ");
        string password = Console.ReadLine();

        CancellationTokenSource cts = new CancellationTokenSource();
        Task cancelTask = Task.Run(() =>
        {
            Console.WriteLine("Натисніть ESC для зупинки...");
            while (Console.ReadKey(true).Key != ConsoleKey.Escape) ;
            cts.Cancel();
        });

        try
        {
            if (choice == 1)
            {
                await EncryptFile(fileName, password, cts.Token);
            }
            else if (choice == 2)
            {
                await DecryptFile(fileName, password, cts.Token);
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\n⛔ Операцію скасовано користувачем!");
        }
    }
    static async Task EncryptFile(string fileName, string password, CancellationToken token)
    {
        if (!File.Exists(fileName))
        {
            Console.WriteLine("Файл не знайдено!");
            return;
        }

        string text = await File.ReadAllTextAsync(fileName);

        StringBuilder result = new StringBuilder();

        for (int i = 0; i < text.Length; i++)
        {
            token.ThrowIfCancellationRequested();

            char encrypted = (char)(text[i] + password[i % password.Length]);
            result.Append(encrypted);

            await Task.Delay(50); 
        }

        string newFile = fileName + ".enc";
        await File.WriteAllTextAsync(newFile, result.ToString());

        Console.WriteLine($"✅ Файл зашифровано: {newFile}");
    }
    static async Task DecryptFile(string fileName, string password, CancellationToken token)
    {
        if (!File.Exists(fileName))
        {
            Console.WriteLine("Файл не знайдено!");
            return;
        }

        string text = await File.ReadAllTextAsync(fileName);

        StringBuilder result = new StringBuilder();

        for (int i = 0; i < text.Length; i++)
        {
            token.ThrowIfCancellationRequested();

            char decrypted = (char)(text[i] - password[i % password.Length]);
            result.Append(decrypted);

            await Task.Delay(50);
        }

        string newFile = fileName + ".dec";
        await File.WriteAllTextAsync(newFile, result.ToString());

        Console.WriteLine($"✅ Файл розшифровано: {newFile}");
    }
}
