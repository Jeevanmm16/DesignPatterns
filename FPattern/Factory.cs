using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FPattern
{
    public class Factory
    {
        public static IShape Create(string shape)
        {
            return shape switch
            {
                "circle" => new Circle(),
                "square" => new Square(),
                _=> throw new ArgumentException("Invalid shape type (circle/square)")
            };
        }
    }
}
