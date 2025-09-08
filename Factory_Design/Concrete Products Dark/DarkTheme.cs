using Factory_Design.Abstract_Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Design.Concrete_Products_Dark
{
    public class DarkButton : IButton
    {
        public void Render() => Console.WriteLine("Dark Button Rendered");
    }

}
