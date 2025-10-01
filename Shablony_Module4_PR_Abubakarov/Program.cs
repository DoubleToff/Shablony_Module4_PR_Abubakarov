using System;
using System.Collections.Generic;

public interface IDocument
{
    void Open();
}

public class Report : IDocument
{
    public void Open() => Console.WriteLine("Открыт документ: Отчет");
}

public class Resume : IDocument
{
    public void Open() => Console.WriteLine("Открыт документ: Резюме");
}

public class Letter : IDocument
{
    public void Open() => Console.WriteLine("Открыт документ: Письмо");
}

public class Invoice : IDocument
{
    public void Open() => Console.WriteLine("Открыт документ: Счет-фактура");
}

public abstract class DocumentCreator
{
    public abstract IDocument CreateDocument();
}

public class ReportCreator : DocumentCreator
{
    public override IDocument CreateDocument() => new Report();
}

public class ResumeCreator : DocumentCreator
{
    public override IDocument CreateDocument() => new Resume();
}

public class LetterCreator : DocumentCreator
{
    public override IDocument CreateDocument() => new Letter();
}

public class InvoiceCreator : DocumentCreator
{
    public override IDocument CreateDocument() => new Invoice();
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var creators = new Dictionary<string, DocumentCreator>(StringComparer.OrdinalIgnoreCase)
        {
            { "report", new ReportCreator() },
            { "resume", new ResumeCreator() },
            { "letter", new LetterCreator() },
            { "invoice", new InvoiceCreator() }
        };

        Console.WriteLine("=== Фабричный метод: Документы ===");
        Console.WriteLine("Доступные типы: report, resume, letter, invoice");
        Console.WriteLine("Введите название типа документа (или 'exit' для выхода):");

        while (true)
        {
            Console.Write("> ");
            string choice = Console.ReadLine();

            if (choice.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            if (creators.ContainsKey(choice))
            {
                var document = creators[choice].CreateDocument();
                document.Open();
            }
            else
            {
                Console.WriteLine("Неизвестный тип документа. Попробуйте снова.");
            }
        }

        Console.WriteLine("Программа завершена.");
    }
}
