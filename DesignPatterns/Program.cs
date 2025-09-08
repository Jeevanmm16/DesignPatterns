using DesignPatterns;
    internal class Program
{
    private static void Main(string[] args)
    {



        Parallel.Invoke(()=>PrintEmployee(),
            ()=>PrintStudents());
       
    }

    private static void PrintStudents()
    {
        Singleton fromstudent = Singleton.GetInstance;
        fromstudent.getmessage("Dhanush");
    }

    private static void PrintEmployee()
    {
        Singleton fromemp = Singleton.GetInstance;
        fromemp.getmessage("Jeevan");
    }
}