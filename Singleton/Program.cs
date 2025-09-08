using Singleton;

internal class Program
{
    private static void Main(string[] args)
    {
        ClassA a = new ClassA();
        ClassB b = new ClassB();

        a.PrintAppName();
        b.PrintAppName();
    }
}