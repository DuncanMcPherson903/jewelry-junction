namespace JewelryJunction.Models
{
  public class Gemstone
  {
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal PricePerGem { get; set; }
  }
}
