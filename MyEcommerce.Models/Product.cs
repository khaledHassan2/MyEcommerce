
namespace MyEcommerce.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int UnitOfStock { get; set; }
        public double UnitOfPrice { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public override string ToString()
        {
            return $"Id: {Id} , Name: {Name} , Description: {Description} , UnitOfStock: {UnitOfStock} , UnitOfPrice: {UnitOfPrice}";
        }
    }
}
