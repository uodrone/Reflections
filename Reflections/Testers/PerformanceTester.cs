using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflections.Testers
{
    public class PerformanceTester
    {
        // Класс для тестирования производительности сериализаторов
        public static BenchmarkResult TestCsvSerializer<T>(T testObject, int iterations) where T : new()
        {
            var csvSerializer = new CsvSerializer<T>();

            // Сериализация - CSV
            var sw = Stopwatch.StartNew();
            string csvResult = null;
            for (int i = 0; i < iterations; i++)
            {
                csvResult = csvSerializer.Serialize(testObject);
            }
            sw.Stop();
            var csvSerializeTime = sw.ElapsedMilliseconds;

            // Десериализация - CSV
            sw.Restart();
            T csvDeserializedObject = default;
            for (int i = 0; i < iterations; i++)
            {
                csvDeserializedObject = csvSerializer.Deserialize(csvResult);
            }
            sw.Stop();
            var csvDeserializeTime = sw.ElapsedMilliseconds;

            return new BenchmarkResult
            {
                SerializerName = "CSV (Custom Reflection)",
                SerializationTime = csvSerializeTime,
                DeserializationTime = csvDeserializeTime,
                SerializedData = csvResult,
                DeserializedObject = csvDeserializedObject
            };
        }

        public static BenchmarkResult TestJsonSerializer<T>(T testObject, int iterations)
        {
            // Сериализация - JSON
            var sw = Stopwatch.StartNew();
            string jsonResult = null;
            for (int i = 0; i < iterations; i++)
            {
                jsonResult = JsonConvert.SerializeObject(testObject);
            }
            sw.Stop();
            var jsonSerializeTime = sw.ElapsedMilliseconds;

            // Десериализация - JSON
            sw.Restart();
            T jsonDeserializedObject = default;
            for (int i = 0; i < iterations; i++)
            {
                jsonDeserializedObject = JsonConvert.DeserializeObject<T>(jsonResult);
            }
            sw.Stop();
            var jsonDeserializeTime = sw.ElapsedMilliseconds;

            return new BenchmarkResult
            {
                SerializerName = "JSON (Newtonsoft.Json)",
                SerializationTime = jsonSerializeTime,
                DeserializationTime = jsonDeserializeTime,
                SerializedData = jsonResult,
                DeserializedObject = jsonDeserializedObject
            };
        }

        public static long MeasureConsoleOutputTime()
        {
            var sw = Stopwatch.StartNew();
            Console.WriteLine($"Измерение времени вывода в консоль:");
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }
    }
}
