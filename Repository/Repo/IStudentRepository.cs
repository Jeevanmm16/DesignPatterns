using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repo
{
    public interface IStudentRepository
    {
        List<Student> GetAll();
        Student GetByid(int id);
         void AddStudent(Student student);   
        void UpdateStudent(Student student);
        void DeleteStudent(int id); 
    }
}
