using Factory_Design.Abstract_Factory;
using Factory_Design.Abstract_Products;
using Factory_Design.Concrete_Factories;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Choose theme: light / dark");
        string choice = Console.ReadLine()?.ToLower();

        IUIFactory factory = choice == "dark"
            ? new DarkThemeFactory()
            : new LightThemeFactory();

        IButton button = factory.CreateButton();
        ICheckbox checkbox = factory.CreateCheckbox();

        button.Render();
        checkbox.Render();

        // Output depends on selected theme
    }
}
