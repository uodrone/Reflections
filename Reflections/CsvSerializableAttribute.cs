using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflections
{
    // создаем отдельный класс, через который будем задавать атрибут для пометки свойств и полей, которые нужно сериализовать в CSV и задать имя колонки
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class CsvSerializableAttribute : Attribute
    {
        public string ColumnName { get; }

        public CsvSerializableAttribute(string columnName = null)
        {
            ColumnName = columnName;
        }
    }
}
