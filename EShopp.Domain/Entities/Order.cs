namespace EShopp.Domain.Entities;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public decimal TotalPrice { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
