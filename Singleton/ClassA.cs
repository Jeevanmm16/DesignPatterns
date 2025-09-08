using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
    public class ClassA
    {
        public void PrintAppName()
        {
            Console.WriteLine("App Name: " + AppConfig.Instance.AppName);//+" "+ AppConfig.count);
        }
    }

}
