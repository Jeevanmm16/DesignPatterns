using AdapterP;
using AdapterP.Adapters;
using System;

class Program
{
    private static void Main(string[] args)
    {
        // Input from School A
        SchoolAMarks schoolAData = new SchoolAMarks { Marks = 90.5 };
        var adapterA = new Adapter(schoolAData);
        adapterA.DisplayMarks();

        // Input from School B
        SchoolBScore schoolBData = new SchoolBScore { Score = 85.25 };
        var adapterB = new Adapter(schoolBData);
        adapterB.DisplayMarks();
    }
}
