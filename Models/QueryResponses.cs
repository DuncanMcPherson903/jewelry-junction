namespace JewelryJunction.Models
{
  public class JewelryResponse
  {
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Metal { get; set; }
    public required string Style { get; set; }
    public required string Gemstone { get; set; }
    public decimal Price { get; set; }

  }

  public class JewelryByIdResponse
  {
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required Metal metal { get; set; }
    public required Style style { get; set; }
    public required Gemstone gemstone { get; set; }
    public decimal Price { get; set; }
    public decimal MaterialPrice { get; set; }

  }

  public class OrderResponse
  {
    public required int OrderId { get; set; }
    public required DateTime OrderDate { get; set; }
    public required string Status { get; set; }
    public required string JewelryName { get; set; }
    public required string Metal { get; set; }
    public required string Style { get; set; }
    public required string Gemstone { get; set; }
    public required int Quantity { get; set; }
    public required decimal UnitPrice { get; set; }
    public required decimal TotalAmount { get; set; }
  }
}
