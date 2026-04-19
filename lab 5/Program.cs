using System;
using StringLibrary;

namespace ConsoleApp
{
    class Program
    {
        // Метод для демонстрації поліморфізму
        static void DemonstratePolymorphism(StringBase obj)
        {
            Console.WriteLine($"Довжина рядка: {obj.GetLength()}");
            Console.WriteLine($"Відсортований рядок: {obj.Sort()}");
        }
        static void Main()
        {
            UpperCaseString upper = new UpperCaseString("hello world");
            LowerCaseString lower = new LowerCaseString("HELLO WORLD");

            Console.WriteLine("=== UpperCaseString ===");
            DemonstratePolymorphism(upper);

            Console.WriteLine("\n=== LowerCaseString ===");
            DemonstratePolymorphism(lower);
        }
    }
}