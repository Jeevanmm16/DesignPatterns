using Factory_Design.Abstract_Factory;
using Factory_Design.Abstract_Products;
using Factory_Design.Concrete_Products_Light;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Design.Concrete_Factories
{
    public class LightThemeFactory : IUIFactory
    {
        public IButton CreateButton() => new LightButton();
        public ICheckbox CreateCheckbox() => new LightCheckbox();
    }

}
