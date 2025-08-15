using JewelryJunction.Models;
using JewelryJunction.Services;

namespace JewelryJunction.Endpoints
{
  public static class OrderEndpoints
  {
    public static void MapOrderEndpoints(this WebApplication app)
    {
      app.MapPost("/orders", async (OrderQuery orderQuery, DatabaseService db) =>
      {
        var orderResponseWithoutId = await db.CreateOrderAsync(orderQuery);
        var orderResponse = await db.GetOrderIdForResponseAsync(orderResponseWithoutId);
        await db.CreateOrderItemAsync(orderResponse, orderQuery);
        return orderResponse;
      });

      app.MapDelete("/orders/{id}", async (int id, DatabaseService db) =>
      {
        bool deleted = await db.DeleteOrderAndItemsAsync(id);

        if (deleted)
        {
          // Return a 204 No Content response
          return Results.NoContent();
        }
        else
        {
          // Return a 404 Not Found response
          return Results.NotFound();
        }
      });
    }
  }
}
