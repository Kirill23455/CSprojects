using System;

namespace helloworld
{
    class Program
    {
        static void Main(string[] args)
        {
            string name = Console.ReadLine();
            Console.WriteLine($"Welcome, {name.ToUpper()}");
        }
    }
}