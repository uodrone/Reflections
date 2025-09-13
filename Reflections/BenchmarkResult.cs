using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflections
{
    // Класс для хранения результатов тестирования
    public class BenchmarkResult
    {
        public string SerializerName { get; set; }
        public long SerializationTime { get; set; }
        public long DeserializationTime { get; set; }
        public string SerializedData { get; set; }
        public object DeserializedObject { get; set; }
    }
}
