using Factory_Design.Abstract_Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factory_Design.Concrete_Products_Light
{
    public class LightButton : IButton
    {
        public void Render() => Console.WriteLine("Light Button Rendered");
    }

}
