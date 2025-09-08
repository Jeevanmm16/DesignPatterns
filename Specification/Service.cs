using Specification.Data;
using Specification.Model;
using Specification.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Specification
{
    public class Service
    {
        public AppDbContext Context;
        public Service(AppDbContext db)
        {
            Context = db;
        }
        public void GetAll()
        {
            var persons = Context.Persons.ToList();
            foreach (var person in persons)
            {
                Console.WriteLine(person.Name + " " + person.Age);
            }
        }
        public void validdata()
        {
            var spec = new VoterEligibilitySpec();
            var persons=Context.Persons.Where(spec.ToExpression()).ToList();
            foreach (var p in persons)
            {
                Console.WriteLine($"{p.Name} is eligible to vote.");
            }
            //WTHOUT SPECIFICATION PATTERN  
            //        var eligibleVoters = people
            //.Where(p => p.Age >= 18 && p.IsCitizen == true)
            //.ToList();
        }
        public void AddPerson(string name, int age, bool isCitizen)
        {
            var person = new Person
            {
                Name = name,
                Age = age,
                IsCitizen = isCitizen
            };

            Context.Persons.Add(person);
            Context.SaveChanges();

            Console.WriteLine($"Person '{name}' added successfully!");
        }
    }
}
