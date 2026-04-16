using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ThreadDemo
{
    class SingleThread
    {
        static void Test1()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Test1: " + i);
            }
        }
        static void Test2()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Test2: " + i);
                if (i == 2)
                {
                    Console.WriteLine("Test2 is sleeping for 5 seconds...");
                    Thread.Sleep(5000);
                    Console.WriteLine("Test2 woke up!");
                }
            }
        }
        static void Test3()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Test3: " + i);
            }
        }
        static void Main(string[] args)
        {
            Test1();
            Test2();
            Test3();
        }
    }
}

