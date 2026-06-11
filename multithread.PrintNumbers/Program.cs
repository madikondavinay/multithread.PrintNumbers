using System;
using System.Threading;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace multithread.PrintNumbers
{
    class MyClass
    {
     public static void PrintNumbers()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(i);

            }
        }
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();
            Thread t1 = new Thread(MyClass.PrintNumbers);
                t1.Start();
                
        }
    }
}
