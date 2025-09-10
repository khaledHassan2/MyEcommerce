

namespace MyEcommerce.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Descreption { get; set; }
        public List<Product>? Products { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Descreption: {Descreption}";
        }
    }
}
