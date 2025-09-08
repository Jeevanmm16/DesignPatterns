using Factory_Design.Abstract_Factory;
using Factory_Design.Abstract_Products;
using Factory_Design.Concrete_Products_Dark;

namespace Factory_Design.Concrete_Factories
{
    public class DarkThemeFactory : IUIFactory
    {
        public IButton CreateButton() => new DarkButton();
        public ICheckbox CreateCheckbox() => new DarkCheckbox();
    }

}
