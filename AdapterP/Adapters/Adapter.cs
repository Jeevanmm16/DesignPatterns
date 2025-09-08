using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterP.Adapters
{
    public class Adapter : IMarksService    
    {
        private readonly SchoolAMarks _schoolMarks;
        private readonly SchoolBScore _schoolScore;

        // Overloaded constructors
        public Adapter(SchoolAMarks schoolMarks)
        {
            _schoolMarks = schoolMarks;
        }

        public Adapter(SchoolBScore schoolScore)
        {
            _schoolScore = schoolScore;
        }

        public void DisplayMarks()
        {
            if (_schoolMarks != null)
                Console.WriteLine($"Student scored {_schoolMarks.Marks}");
            else if (_schoolScore != null)
                Console.WriteLine($"Student scored {_schoolScore.Score}");
            else
                Console.WriteLine("No valid marks data found.");
        }
    }
}
