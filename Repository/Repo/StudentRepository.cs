using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repo
{
    public class StudentRepository : IStudentRepository
    {
        public AppDbContext Context;

        public StudentRepository(AppDbContext context) {
            Context = context;
        }
        public void AddStudent(Student student)
        {
           Context.students.Add(student);
            Context.SaveChanges();
        }

        public void DeleteStudent(int id)
        {
            var student = Context.students.Find(id);
            if (student != null)
            {
                Context.students.Remove(student);
                Context.SaveChanges();
            }

        }

        public List<Student> GetAll()
        {
            var students = Context.students.ToList();
            return students;
        }

        public Student GetByid(int id)
        {
            var student = Context.students.Find(id);
            return student;
        }

        public void UpdateStudent(Student student)
        {
            Context.students.Update(student);
            Context.SaveChangesAsync();
        }
    }
}
