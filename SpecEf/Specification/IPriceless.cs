using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SpecEf.Specification
{
    internal interface IPriceless<T>
    {
        Expression<Func<T, bool>> IsPriceless(double price);
       
    }
}
