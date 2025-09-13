using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflections
{
    //Класс для преобразования типов данных в строки и обратно
    public static class TypeConverter
    {
        //преобразуем всякие данные в строки
        public static string FormatValue(object value)
        {
            if (value == null) return string.Empty;

            return value switch
            {
                DateTime dt => dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                decimal dec => dec.ToString(CultureInfo.InvariantCulture),
                double dbl => dbl.ToString(CultureInfo.InvariantCulture),
                float flt => flt.ToString(CultureInfo.InvariantCulture),
                _ => value.ToString()
            };
        }

        //преобразуем строки обратно во всякие данные
        public static object ConvertFromString(string value, Type targetType)
        {
            if (string.IsNullOrWhiteSpace(value)) return GetDefaultValue(targetType);

            if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                targetType = Nullable.GetUnderlyingType(targetType);
            }

            return targetType switch
            {
                _ when targetType == typeof(string) => value,
                _ when targetType == typeof(int) => int.Parse(value),
                _ when targetType == typeof(long) => long.Parse(value),
                _ when targetType == typeof(double) => double.Parse(value, CultureInfo.InvariantCulture),
                _ when targetType == typeof(float) => float.Parse(value, CultureInfo.InvariantCulture),
                _ when targetType == typeof(decimal) => decimal.Parse(value, CultureInfo.InvariantCulture),
                _ when targetType == typeof(bool) => bool.Parse(value),
                _ when targetType == typeof(DateTime) => DateTime.ParseExact(value, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                _ when targetType == typeof(Guid) => Guid.Parse(value),
                _ => Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture)
            };
        }

        public static object GetDefaultValue(Type type)
        {
            return type.IsValueType ? Activator.CreateInstance(type) : null;
        }
    }
}
