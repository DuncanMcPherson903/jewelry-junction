namespace JewelryJunction.Models
{
  public class OrderQuery
  {
    public required string CustomerName { get; set; }
    public required string Status { get; set; }
    public int JewelryId { get; set; }
    public int Quantity { get; set; }
  }
}
