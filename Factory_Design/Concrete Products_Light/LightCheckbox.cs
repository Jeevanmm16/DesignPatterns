using Factory_Design.Abstract_Products;

namespace Factory_Design.Concrete_Products_Light
{
    public class LightCheckbox : ICheckbox
    {
        public void Render() => Console.WriteLine("Light Checkbox Rendered");
    }

}
