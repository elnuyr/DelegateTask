namespace Delegate.Models
{
    public class Product : Base
    {
        public static int _count = 0;

        public Product(string name, int weight, int price, string color, string description,DateTime date)
        {
            Id  = ++_count;
            Name = name;
            Weight = weight;
            Price = price;
            Color = color;
            Description = description;
            CreatedDate = date;
        }

        public string Name { get; set; }
        public int Weight { get; set; }
        public int Price { get; set; }
        public string Color { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return $"Id:{Id}\nName:{Name}\nWeight:{Weight}\nPrice:{Price}\nDescription:{Description}\nColor:{Color}\nDate:{CreatedDate}";
        }
    }
}
