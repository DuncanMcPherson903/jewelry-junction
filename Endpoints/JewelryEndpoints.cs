using JewelryJunction.Models;
using JewelryJunction.Services;

namespace JewelryJunction.Endpoints
{
  public static class JewelryEndpoints
  {
    public static void MapJewelryEndpoints(this WebApplication app)
    {
      app.MapGet("/jewelry", async (DatabaseService db, string sortBy = null, string sortDirection = null) =>
      {
        var jewelry = await db.GetAllJewelryAsync(sortBy, sortDirection);
        return Results.Ok(jewelry);
      });


      app.MapGet("/jewelry/{id}", async (int id, DatabaseService db) =>
      {
        try
        {
          var jewelry = await db.GetJewelryByIdAsync(id);
          return jewelry != null ? Results.Ok(jewelry) : Results.NotFound("Item not found.");
        }
        catch (Exception ex)
        {
          return Results.Problem($"An error occurred while finding jewelry: {ex.Message}");
        }
      });

      app.MapPut("/jewelry/{id}", async (int id, Jewelry updatedJewelry, DatabaseService db) =>
      {
          updatedJewelry.Id = id;
          return await db.UpdateJewelryAsync(updatedJewelry);
      });
    }
  }
}
