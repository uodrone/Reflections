using Reflections.TestClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflections
{
    public class ResultPrinter
    {
        public static void PrintTestHeader(string className, object testObject, int iterations)
        {
            Console.WriteLine($"Сериализуемый класс: {className}");
            Console.WriteLine($"Тестовый объект: {testObject}");
            Console.WriteLine($"Количество итераций: {iterations:N0}");
            Console.WriteLine();
        }

        public static void PrintBenchmarkResults(BenchmarkResult csvResult, BenchmarkResult jsonResult, long consoleOutputTime, int iterations)
        {
            Console.WriteLine($"CSV результат сериализации: {csvResult.SerializedData}");
            Console.WriteLine($"JSON результат сериализации: {jsonResult.SerializedData}");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("РЕЗУЛЬТАТЫ ТЕСТИРОВАНИЯ");
            Console.ResetColor();

            Console.WriteLine($"Количество замеров: {iterations:N0} итераций");
            Console.WriteLine();
            Console.WriteLine($"Мой CSV рефлекшен:");
            Console.WriteLine($"Время на сериализацию = {csvResult.SerializationTime} мс");
            Console.WriteLine($"Время на десериализацию = {csvResult.DeserializationTime} мс");
            Console.WriteLine();
            Console.WriteLine($"Стандартный механизм (Newtonsoft.Json):");
            Console.WriteLine($"Время на сериализацию = {jsonResult.SerializationTime} мс");
            Console.WriteLine($"Время на десериализацию = {jsonResult.DeserializationTime} мс");
            Console.WriteLine();
            Console.WriteLine($"Время вывода в консоль = {consoleOutputTime} мс");

            PrintPerformanceComparison(csvResult, jsonResult);
        }

        private static void PrintPerformanceComparison(BenchmarkResult csvResult, BenchmarkResult jsonResult)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("СРАВНЕНИЕ ПРОИЗВОДИТЕЛЬНОСТИ");
            Console.ResetColor();

            if (csvResult.SerializationTime > 0)
            {
                double serializationRatio = (double)jsonResult.SerializationTime / csvResult.SerializationTime;
                if (serializationRatio < 1)
                {
                    Console.WriteLine($"CSV медленнее JSON в сериализации в {serializationRatio:F2} раз");
                }
                else
                {
                    Console.WriteLine($"CSV быстрее JSON в сериализации в {serializationRatio:F2} раз");
                }   
            }

            if (csvResult.DeserializationTime > 0)
            {
                double deserializationRatio = (double)jsonResult.DeserializationTime / csvResult.DeserializationTime;
                if (deserializationRatio < 1)
                    Console.WriteLine($"CSV медленнее JSON в десериализации в {deserializationRatio:F2} раз");
                else
                {
                    Console.WriteLine($"CSV быстрее JSON в десериализации в {deserializationRatio:F2} раз");
                }   
            }
        }

        public static void PrintObjectDetails(object obj, string title)
        {
            Console.WriteLine($"\n{title}:");

            if (obj is F f)
            {
                Console.WriteLine($"i1={f.i1}, i2={f.i2}, i3={f.i3}, i4={f.i4}, i5={f.i5}");
            }
            else if (obj is TestClass tc)
            {
                Console.WriteLine($"ID: {tc.Id}");
                Console.WriteLine($"Name: {tc.Name}");
                Console.WriteLine($"Price: {tc.Price}");
                Console.WriteLine($"Created Date: {tc.CreatedDate}");
                Console.WriteLine($"Not Serializable: {tc.NotSerializable ?? "null"}");
            }
        }
    }
}
