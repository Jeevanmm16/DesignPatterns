using Specification;
using Specification;
using Specification.Data;


 class Program
    {
        static void Main(string[] args)
        {
            using var db = new AppDbContext();
            var service = new Service(db);

            // Add new persons
            //service.AddPerson("Ravi", 25, true);
            //service.AddPerson("Anil", 16, true);
            //service.AddPerson("Sara", 30, false);

            // Show all persons
            service.GetAll();

        // Show only eligible voters
            service.validdata();
        }
    }

