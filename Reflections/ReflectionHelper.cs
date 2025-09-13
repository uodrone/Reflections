using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Reflections
{
    // Помечает свойства и поля для сериализации в CSV
    public class ReflectionHelper<T>
    {
        public MemberInfo[] SerializableMembers { get; }

        // Конструктор собирает информацию о свойствах и полях, помеченных атрибутом CsvSerializable
        public ReflectionHelper()
        {
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance);

            var allMembers = properties.Cast<MemberInfo>().Concat(fields.Cast<MemberInfo>()).ToArray();

            // Если есть атрибуты, используем только помеченные члены
            var attributedMembers = allMembers.Where(m => m.GetCustomAttribute<CsvSerializableAttribute>() != null).ToArray();

            SerializableMembers = attributedMembers.Length > 0 ? attributedMembers : allMembers;
        }

        public object GetMemberValue(MemberInfo member, object obj)
        {
            return member switch
            {
                PropertyInfo property => property.GetValue(obj),
                FieldInfo field => field.GetValue(obj),
                _ => null
            };
        }

        public void SetMemberValue(MemberInfo member, object obj, object value)
        {
            switch (member)
            {
                case PropertyInfo property when property.CanWrite:
                    property.SetValue(obj, value);
                    break;
                case FieldInfo field:
                    field.SetValue(obj, value);
                    break;
            }
        }

        public Type GetMemberType(MemberInfo member)
        {
            return member switch
            {
                PropertyInfo property => property.PropertyType,
                FieldInfo field => field.FieldType,
                _ => typeof(object)
            };
        }

        public string GetMemberDisplayName(MemberInfo member)
        {
            var attribute = member.GetCustomAttribute<CsvSerializableAttribute>();
            return attribute?.ColumnName ?? member.Name;
        }
    }
}
