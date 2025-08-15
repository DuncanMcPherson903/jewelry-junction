namespace JewelryJunction.Models
{
  public class Order
  {
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public required string CustomerName { get; set; }
    public required string Status { get; set; }
  }
}
