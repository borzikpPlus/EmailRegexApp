using System;
using System.Text;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string text = "Пишіть нам на alex@gmail.com або john.doe@yahoo.com. " +
            "Старий контакт alexgmail.com вже не працює, адреса john@ неповна, " +
            "а @gmail.com взагалі без імені. Резервна пошта maria_123@outlook.com, " +
            "тестова адреса alex@gmail без доменної зони, ще одна alex@gmail.c з короткою зоною. " +
            "Відділ продажів: test-user@company.ua, адміністратор: admin123@mail.co.uk.";

        string pattern = @"[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,6}\b";
        Regex regex = new Regex(pattern);

        MatchCollection matches = regex.Matches(text);
        Console.WriteLine("Знайдені email-адреси:");
        foreach (Match match in matches)
        {
            Console.WriteLine(match.Value);
        }
        Console.WriteLine($"Всього знайдено: {matches.Count}");

        string[] emails =
        {
            "alex@gmail.com",
            "john.doe@yahoo.com",
            "maria_123@outlook.com",
            "test-user@company.ua",
            "admin123@mail.co.uk",
            "alexgmail.com",
            "john@",
            "@gmail.com",
            "alex@gmail",
            "alex@gmail.c"
        };

        Regex fullRegex = new Regex(@"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,6}$");

        Console.WriteLine("\nПеревірка прикладів:");
        foreach (string email in emails)
        {
            if (fullRegex.IsMatch(email))
            {
                Console.WriteLine($"{email} - валідний");
            }
            else
            {
                Console.WriteLine($"{email} - невалідний");
            }
        }
    }
}
