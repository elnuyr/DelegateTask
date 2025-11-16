using System.Diagnostics;
using System.Drawing;

namespace Delegate.Models
{
    public class Category : Base
    {
        public string Name { get; set; }
        private static int _count = 0;

        public Category(string name, DateTime date)
        {
            Id = ++_count;
            Name = name;
            CreatedDate = date;
        }

        public override string ToString()
        {
            return $"Id:{Id}\nName:{Name}\nCreateDate:{CreatedDate}";
        }
    }
}
