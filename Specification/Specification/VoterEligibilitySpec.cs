using Specification.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Specification.Specification
{
    public class VoterEligibilitySpec:ISpecification<Person>
    {
       
         public Expression<Func<Person, bool>>  ToExpression()
        {
            return p => p.Age >= 18 && p.IsCitizen;
        }
    }
}
