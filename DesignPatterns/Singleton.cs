using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns
{
    public sealed  class Singleton
    {

        private int counter;

        private static Lazy<Singleton> instance = new Lazy<Singleton>(()=>new Singleton());
        private static readonly Object obj=new Object();
        public static Singleton GetInstance
        {
            get
            {
             
                return instance.Value; 

            }
        }
       


        private Singleton()
        {
            counter++;
            Console.WriteLine(counter);
        }

        public void getmessage(string message)
        {
            Console.WriteLine(message); 
        }
    }
}
//public interface IMessageService
//{
//    void GetMessage(string message);
//}

//public class Singleton : IMessageService
//{
//    private static readonly Lazy<Singleton> instance =
//        new Lazy<Singleton>(() => new Singleton());

//    public static Singleton GetInstance => instance.Value;

//    private Singleton() { }

//    public void GetMessage(string message)
//    {
//        Console.WriteLine(message);
//    }
//}
