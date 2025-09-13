using Reflections.TestClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflections.Testers
{
    public class ComplexClassTester
    {
        public static void RunTest()
        {
            Console.WriteLine("=== Тест сложного класса с атрибутами ===\n");

            var testObject = new TestClass
            {
                Id = 123,
                Name = "Test Product, \"Special\" Edition",
                Price = 99.99m,
                CreatedDate = DateTime.Now,
                NotSerializable = "This won't be serialized"
            };

            var serializer = new CsvSerializer<TestClass>();

            // Демонстрация работы сериализатора
            string headers = serializer.GetHeaders();
            Console.WriteLine($"CSV Headers: {headers}");

            string csvData = serializer.Serialize(testObject);
            Console.WriteLine($"CSV Data: {csvData}");

            string fullCsv = serializer.SerializeWithHeaders(testObject);
            Console.WriteLine($"Full CSV:\n{fullCsv}");

            // Десериализация и вывод результата
            var deserializedObject = serializer.Deserialize(csvData);
            ResultPrinter.PrintObjectDetails(deserializedObject, "Deserialized Object");
        }
    }
}
