using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ThreadDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Thread t= Thread.CurrentThread;
            t.Name="Main Thread";   
            Console.WriteLine("Current Thread Name: "+Thread.CurrentThread.Name);

        }
    }
}
