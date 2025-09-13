using Reflections.TestClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflections.Testers
{
    public class ClassFTester
    {
        public static void RunTest()
        {
            const int iterations = 100000;
            var testObject = F.Get();

            ResultPrinter.PrintTestHeader(
                "class F { int i1, i2, i3, i4, i5; }",
                $"i1={testObject.i1}, i2={testObject.i2}, i3={testObject.i3}, i4={testObject.i4}, i5={testObject.i5}",
                iterations);

            // Тестирование сериализаторов
            var csvResult = PerformanceTester.TestCsvSerializer(testObject, iterations);
            var jsonResult = PerformanceTester.TestJsonSerializer(testObject, iterations);
            var consoleOutputTime = PerformanceTester.MeasureConsoleOutputTime();

            // Вывод результатов десериализации
            ResultPrinter.PrintObjectDetails(csvResult.DeserializedObject, "CSV десериализация результат");

            // Вывод результатов тестирования
            ResultPrinter.PrintBenchmarkResults(csvResult, jsonResult, consoleOutputTime, iterations);
        }
    }
}
