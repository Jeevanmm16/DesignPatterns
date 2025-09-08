using Repositoryy.Data;
using Repositoryy.Models;
using Repositoryy.Repo;
using Repositoryy.Service;

public class Program
{
    private static void Main(string[] args)
    {
        using var context = new AppDbContext();
        IProductRepository repo=new ProductRepository(context);
        ProductService service =new ProductService(repo);

        service.GetAll();
        Console.WriteLine("----------------");
        Console.WriteLine("Get Product by id");
        service.GetByid(1);

    }
}