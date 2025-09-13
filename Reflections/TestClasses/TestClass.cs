using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reflections.TestClasses
{
    public class TestClass
    {
        [CsvSerializable("ID")]
        public int Id { get; set; }

        [CsvSerializable("Full Name")]
        public string Name { get; set; }

        [CsvSerializable("Price")]
        public decimal Price { get; set; }

        [CsvSerializable("Created Date")]
        public DateTime CreatedDate { get; set; }

        public string NotSerializable { get; set; }
    }
}
