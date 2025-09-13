using Newtonsoft.Json;
using Reflections.Testers;
using System.Diagnostics;

namespace Reflections
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Тестированием производительности кастомного сериализатора\n");

            // Тест с классом F
            ClassFTester.RunTest();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // Тест с более сложным классом
            ComplexClassTester.RunTest();
        }
    }
}
