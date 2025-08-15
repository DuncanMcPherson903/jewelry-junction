namespace JewelryJunction.Models
{
  public class Jewelry
  {
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public required int MetalId { get; set; }
    public required int StyleId { get; set; }
    public required int GemstoneId { get; set; }

  }
}
