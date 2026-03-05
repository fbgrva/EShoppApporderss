namespace EShopp.Domain.Entities;

public class Product:BaseEntity
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    public int Quantity { get; set; }



    //Foreign Key
    public int CategoryId { get; set; }
    //Navigation Property
    public Category Category { get; set; }


    public ICollection<Order> Orders { get; set; } = new List<Order>();

}
