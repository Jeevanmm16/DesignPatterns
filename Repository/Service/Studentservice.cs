using Repository.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Repository.Models;

namespace Repository.Service
{
    public class Studentservice
    {
        private readonly IStudentRepository repository;

        public Studentservice(IStudentRepository Repository)
        {
            repository = Repository;
        }

        public void PrintAllStudents()
        {
            var students = repository.GetAll();
            foreach (var s in students)
            {
                Console.WriteLine($"{s.Id}: {s.StudentName} ");
            }
        }
        public void Delete(int id)
        {
            repository.DeleteStudent(id);
        }
        public void UpdateStudents(int id)
        {
            var student=repository.GetByid(id);
            if (student == null)
            {
                Console.WriteLine($"Student {id} not found.");
                return;
            }

            Console.WriteLine($"Editing: {student.Id} | Name: {student.StudentName} | Email: {student.StudentEmail}");
            Console.WriteLine("What do you want to update?");
            Console.WriteLine("  1) Name");
            Console.WriteLine("  2) Email");
            Console.Write("Choose 1 or 2: ");
            var choice = (Console.ReadLine() ?? "").Trim();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter new name: ");
                    var newName = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(newName))
                    {
                        Console.WriteLine("Name cannot be empty. Update cancelled.");
                        return;
                    }
                    if (newName == student.StudentName)
                    {
                        Console.WriteLine("No change detected. Update skipped.");
                        return;
                    }
                    student.StudentName = newName;
                    break;

                case "2":
                    Console.Write("Enter new email: ");
                    var newEmail = (Console.ReadLine() ?? "").Trim();
                    if (!IsValidEmail(newEmail))
                    {
                        Console.WriteLine("Invalid email format. Update cancelled.");
                        return;
                    }
                    if (newEmail == student.StudentEmail)
                    {
                        Console.WriteLine("No change detected. Update skipped.");
                        return;
                    }
                    student.StudentEmail = newEmail;
                    break;

                default:
                    Console.WriteLine("Invalid choice. Update cancelled.");
                    return;
            }

            repository.UpdateStudent(student);   // sync update call
            Console.WriteLine("Student updated successfully.");
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try { _ = new MailAddress(email); return true; }
            catch { return false; }
        }

        public void Add(string name,string email)
        {
            var student = new Student { StudentName = name, StudentEmail = email };
            repository.AddStudent(student);
            Console.WriteLine($"user {name} Added Successfully");

        }
    }

    
}
