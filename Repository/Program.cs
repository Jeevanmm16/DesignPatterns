using System;
using System.Net.Mail;
using Repository.Data;
using Repository.Repo;
using Repository.Service;

internal class Program
{
    private static void Main(string[] args)
    {
        using var context = new AppDbContext();
        IStudentRepository repo = new StudentRepository(context);
        var service = new Studentservice(repo);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Student Management ===");
            Console.WriteLine("1) Add student");
            Console.WriteLine("2) Update student (Name/Email)");
            Console.WriteLine("3) Delete student");
            Console.WriteLine("4) List all students");
            Console.WriteLine("0) Exit");
            Console.Write("Choose an option: ");

            var choice = (Console.ReadLine() ?? "").Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1": // Add
                    {
                        var name = ReadRequired("Enter name: ");
                        var email = ReadEmail("Enter email: ");
                        service.Add(name, email);
                        Console.WriteLine("Student added.");
                        break;
                    }
                case "2": // Update (service prompts for name/email inside)
                    {
                        var id = ReadInt("Enter Student Id to update: ");
                        service.UpdateStudents(id);
                        break;
                    }
                case "3": // Delete
                    {
                        var id = ReadInt("Enter Student Id to delete: ");
                        if (Confirm($"Are you sure you want to delete Student #{id}? (y/n): "))
                        {
                            service.Delete(id);
                            Console.WriteLine("Deleted (if existed).");
                        }
                        else
                        {
                            Console.WriteLine("Cancelled.");
                        }
                        break;
                    }
                case "4": // List all
                    {
                        service.PrintAllStudents();
                        break;
                    }
               
                case "0":
                    return; // Exit
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    // ---- Helpers ----

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = (Console.ReadLine() ?? "").Trim();
            if (int.TryParse(s, out var n) && n >= 0) return n;
            Console.WriteLine("Please enter a valid non-negative integer.");
        }
    }

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(s)) return s;
            Console.WriteLine("Value cannot be empty.");
        }
    }

    private static string ReadEmail(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var email = (Console.ReadLine() ?? "").Trim();
            if (IsValidEmail(email)) return email;
            Console.WriteLine("Invalid email format. Try again.");
        }
    }

    private static bool Confirm(string prompt)
    {
        Console.Write(prompt);
        var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        return s is "y" or "yes";
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        try { _ = new MailAddress(email); return true; }
        catch { return false; }
    }
}
