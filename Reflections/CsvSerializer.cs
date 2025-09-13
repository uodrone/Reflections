using Reflections.Formatters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflections
{
    //собственно сериализатор и десериализатор CSV, да еще и с поддержкой женериков, а не хрен собачий!
    public class CsvSerializer<T> where T : new()
    {
        private readonly ReflectionHelper<T> _reflectionHelper;

        public CsvSerializer()
        {
            _reflectionHelper = new ReflectionHelper<T>();
        }

        public string Serialize(T obj)
        {
            if (obj == null) return string.Empty;

            var values = new List<string>();

            foreach (var member in _reflectionHelper.SerializableMembers)
            {
                object value = _reflectionHelper.GetMemberValue(member, obj);
                string stringValue = TypeConverter.FormatValue(value);
                values.Add(CsvFormatter.EscapeCsvValue(stringValue));
            }

            return string.Join(",", values);
        }

        public string SerializeWithHeaders(T obj)
        {
            var headers = GetHeaders();
            var data = Serialize(obj);
            return $"{headers}\n{data}";
        }

        public string GetHeaders()
        {
            var headers = new List<string>();

            foreach (var member in _reflectionHelper.SerializableMembers)
            {
                string headerName = _reflectionHelper.GetMemberDisplayName(member);
                headers.Add(CsvFormatter.EscapeCsvValue(headerName));
            }

            return string.Join(",", headers);
        }

        public T Deserialize(string csvLine)
        {
            if (string.IsNullOrWhiteSpace(csvLine)) return default(T);

            var values = CsvFormatter.ParseCsvLine(csvLine);
            var obj = new T();

            for (int i = 0; i < Math.Min(values.Length, _reflectionHelper.SerializableMembers.Length); i++)
            {
                var member = _reflectionHelper.SerializableMembers[i];
                var stringValue = values[i];

                try
                {
                    object convertedValue = TypeConverter.ConvertFromString(stringValue, _reflectionHelper.GetMemberType(member));
                    _reflectionHelper.SetMemberValue(member, obj, convertedValue);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: Failed to set {member.Name} = {stringValue}: {ex.Message}");
                }
            }

            return obj;
        }
    }
}
