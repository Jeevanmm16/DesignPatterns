using Factory_Design.Abstract_Products;

namespace Factory_Design.Concrete_Products_Dark
{
    public class DarkCheckbox : ICheckbox
    {
        public void Render() => Console.WriteLine("Dark Checkbox Rendered");
    }

}
