namespace EfCore.Enteties;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public Category Category { get; set; }
    public int CategoryId { get; set; }
    public List<Order> Orders { get; set; }
}
