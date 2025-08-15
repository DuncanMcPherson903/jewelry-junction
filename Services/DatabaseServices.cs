using Npgsql;
using JewelryJunction.Models;
using System.Data;

namespace JewelryJunction.Services
{
  public class DatabaseService
  {
    private readonly string _connectionString;

    public DatabaseService(IConfiguration configuration)
    {
      _connectionString = configuration.GetConnectionString("JewelryJunctionConnectionString") ??
          throw new InvalidOperationException("Connection string 'JewelryJunctionConnectionString' not found.");
    }

    public NpgsqlConnection CreateConnection()
    {
      return new NpgsqlConnection(_connectionString);
    }

    public async Task ExecuteNonQueryAsync(string sql, Dictionary<string, object>? parameters = null)
    {
      using var connection = CreateConnection();
      await connection.OpenAsync();

      using var command = new NpgsqlCommand(sql, connection);
      if (parameters != null)
      {
        foreach (var param in parameters)
        {
          command.Parameters.AddWithValue(param.Key, param.Value);
        }
      }

      await command.ExecuteNonQueryAsync();
    }

    public async Task InitializeDatabaseAsync()
    {
      // First, create the database if it doesn't exist
      using var connection = new NpgsqlConnection(_connectionString.Replace("Database=jewelryjunction", "Database=postgres"));
      await connection.OpenAsync();

      // Check if database exists
      using var checkCommand = new NpgsqlCommand(
          "SELECT 1 FROM pg_database WHERE datname = 'jewelryjunction'",
          connection);
      var exists = await checkCommand.ExecuteScalarAsync();

      if (exists == null)
      {
        // Create the database
        using var createDbCommand = new NpgsqlCommand(
            "CREATE DATABASE jewelryjunction",
            connection);
        await createDbCommand.ExecuteNonQueryAsync();
      }

      // Now connect to the jewelryjunction database and create tables
      string sql = File.ReadAllText("jewelry-database-setup.sql");
      await ExecuteNonQueryAsync(sql);
    }

    public async Task SeedDatabaseAsync()
    {
      // Check if data already exists
      using var connection = CreateConnection();
      await connection.OpenAsync();

      // Check if jewelry table has data
      using var command = new NpgsqlCommand("SELECT COUNT(*) FROM jewelry", connection);
      var count = Convert.ToInt32(await command.ExecuteScalarAsync());

      if (count > 0)
      {
        // Data already exists, no need to seed
        return;
      }

      // Seed data

      await ExecuteNonQueryAsync(@"
        INSERT INTO metals (name, price_per_carat) VALUES
        ('gold', 335.10),
        ('silver', 38.02),
        ('platinum', 135.25)
    ");
      await ExecuteNonQueryAsync(@"
        INSERT INTO styles (name) VALUES
        ('Classic'),
        ('Modern'),
        ('Art Deco'),
        ('Minimalist')
    ");
      await ExecuteNonQueryAsync(@"
        INSERT INTO gemstones (name, price_per_gem) VALUES
        ('Diamond', 825.23),
        ('Ruby', 425.36),
        ('Emerald', 195.22),
        ('Sapphire', 175.50)
    ");
      await ExecuteNonQueryAsync(@"
        INSERT INTO jewelry (name, description, price, metal_id, style_id, gemstone_id) VALUES
        ('Bracelet', 'A fancy bangle', 65.00, 1, 2, 3),
        ('Necklace', 'A gorgeous necklace', 85.00, 3, 2, 3),
        ('Ring', 'A stylish ring', 25.00, 1, 3, 2)
    ");
      await ExecuteNonQueryAsync(@"
        INSERT INTO orders (order_date, customer_name, status) VALUES
        (TO_DATE('08/12/2025', 'MM/DD/YYYY'), 'Hank', 'Active'),
        (TO_DATE('06/22/2025', 'MM/DD/YYYY'), 'Peggy', 'Active'),
        (TO_DATE('01/01/2025', 'MM/DD/YYYY'), 'Bobby', 'Complete')
    ");
      await ExecuteNonQueryAsync(@"
        INSERT INTO orderItems (order_id, jewelry_id, quantity, unit_price) VALUES
        (1, 1, 2, 510.60),
        (2, 2, 3, 310.75),
        (3, 3, 4, 760.46)
    ");
    }

    public async Task<List<Jewelry>> GetAllJewelryAsync(string sortBy, string sortDirection)
    {
      var response = new List<Jewelry>();
      var sortByInsert = new String("");
      var sortDirectionInsert = new String("");

      using var connection = CreateConnection();
      await connection.OpenAsync();

      if (sortBy != null)
      {
        sortByInsert = $"ORDER BY {sortBy}";
      }
      if (sortDirection != null)
      {
        sortDirectionInsert = sortDirection;
      }

      using var command = new NpgsqlCommand(
        $@"SELECT 
          id AS jewelry_id, 
          name AS jewelry_name, 
          description AS jewelry_description, 
          price AS jewelry_price, 
          metal_id AS jewelry_metal_id, 
          style_id AS jewelry_style_id, 
          gemstone_id AS jewelry_gemstone_id 
        FROM jewelry j
        {sortByInsert} {sortDirectionInsert};",
         connection);


      using var reader = await command.ExecuteReaderAsync();

      while (await reader.ReadAsync())
      {
        response.Add(new Jewelry
        {
          Id = reader.GetInt32("jewelry_id"),
          Name = reader.GetString("jewelry_name"),
          Description = reader.GetString("jewelry_description"),
          Price = reader.GetDecimal("jewelry_price"),
          MetalId = reader.GetInt32("jewelry_metal_id"),
          StyleId = reader.GetInt32("jewelry_style_id"),
          GemstoneId = reader.GetInt32("jewelry_gemstone_id")
        });
      }

      return response;
    }

    // Get jewelry by ID
    public async Task<JewelryByIdResponse?> GetJewelryByIdAsync(int id)
    {
      using var connection = CreateConnection();
      await connection.OpenAsync();

      using var command = new NpgsqlCommand(
          @"SELECT
            j.id AS jewelry_id,
            j.name AS jewelry_name,
            j.description AS jewelry_description,
            j.price AS jewelry_price,
            m.id AS metal_id,
            m.name AS metal_name,
            m.price_per_carat AS metal_price_per_carat,
            g.id AS gemstone_id,
            g.name AS gemstone_name,
            g.price_per_gem AS gemstone_price_per_gem,
            s.id AS style_id,
            s.name AS style_name,
            g.price_per_gem + m.price_per_carat AS material_price
          FROM jewelry j
          LEFT JOIN metals m ON j.metal_id = m.id
          LEFT JOIN gemstones g ON j.gemstone_id = g.id
          LEFT JOIN styles s ON j.style_id = s.id
          WHERE j.id = @jewelryId;",
        connection);
      command.Parameters.AddWithValue("@jewelryId", id);

      using var reader = await command.ExecuteReaderAsync();

      if (await reader.ReadAsync())
      {
        var localMetal = new Metal
        {
          Id = reader.GetInt32("metal_id"),
          Name = reader.GetString("metal_name"),
          PricePerCarat = reader.GetDecimal("metal_price_per_carat")
        };

        var localStyle = new Style
        {
          Id = reader.GetInt32("style_id"),
          Name = reader.GetString("style_name")
        };

        var localGemstone = new Gemstone
        {
          Id = reader.GetInt32("gemstone_id"),
          Name = reader.GetString("gemstone_name"),
          PricePerGem = reader.GetDecimal("gemstone_price_per_gem")
        };

        return new JewelryByIdResponse
        {
          Name = reader.GetString("jewelry_name"),
          Description = reader.GetString("jewelry_description"),
          Price = reader.GetDecimal("jewelry_price"),
          metal = localMetal,
          style = localStyle,
          gemstone = localGemstone,
          MaterialPrice = reader.GetDecimal("material_price")
        };
      }

      return null;
    }

    // Update a product
    public async Task<Jewelry?> UpdateJewelryAsync(Jewelry jewelry)
    {
      var response = new Jewelry
      {
        Id = 0,
        Name = "",
        Description = "",
        Price = 0,
        MetalId = 0,
        StyleId = 0,
        GemstoneId = 0
      };

      using var connection = CreateConnection();
      await connection.OpenAsync();

      using var command = new NpgsqlCommand(
          @"UPDATE Jewelry
          SET name = @name,
          description = @description,
          price = @price,
          metal_id = @metal_id,
          style_id = @style_id,
          gemstone_id = @gemstone_id
          WHERE id = @id",
          connection);
      command.Parameters.AddWithValue("@id", jewelry.Id);
      command.Parameters.AddWithValue("@name", jewelry.Name);
      command.Parameters.AddWithValue("@description", jewelry.Description);
      command.Parameters.AddWithValue("@price", jewelry.Price);
      command.Parameters.AddWithValue("@metal_id", jewelry.MetalId);
      command.Parameters.AddWithValue("@style_id", jewelry.StyleId);
      command.Parameters.AddWithValue("@gemstone_id", jewelry.GemstoneId);

      using var reader = await command.ExecuteReaderAsync();

      while (await reader.ReadAsync())
      {
        response = new Jewelry
        {
          Id = reader.GetInt32("jewelry_id"),
          Name = reader.GetString("jewelry_name"),
          Description = reader.GetString("jewelry_description"),
          Price = reader.GetDecimal("jewelry_price"),
          MetalId = reader.GetInt32("jewelry_metal_id"),
          StyleId = reader.GetInt32("jewelry_style_id"),
          GemstoneId = reader.GetInt32("jewelry_gemstone_id")
        };
      }
      return response;

    }
    public async Task<OrderResponse?> CreateOrderAsync(OrderQuery orderQuery)
    {

      using var connection = CreateConnection();
      await connection.OpenAsync();

      using var command = new NpgsqlCommand(
          @"SELECT
            j.id AS jewelry_id,
            j.name AS jewelry_name,
            j.description AS jewelry_description,
            j.price AS jewelry_price,
            m.id AS metal_id,
            m.name AS metal_name,
            m.price_per_carat AS metal_price_per_carat,
            g.id AS gemstone_id,
            g.name AS gemstone_name,
            g.price_per_gem AS gemstone_price_per_gem,
            s.id AS style_id,
            s.name AS style_name,
            g.price_per_gem + m.price_per_carat + j.price AS total_price
          FROM jewelry j
          LEFT JOIN metals m ON j.metal_id = m.id
          LEFT JOIN gemstones g ON j.gemstone_id = g.id
          LEFT JOIN styles s ON j.style_id = s.id
          WHERE j.id = @jewelryId;
          INSERT INTO orders (order_date, customer_name, status)
          VALUES (@order_date, @customer_name, @status);",
        connection);
      command.Parameters.AddWithValue("@jewelryId", orderQuery.JewelryId);
      command.Parameters.AddWithValue("@order_date", DateTime.Now);
      command.Parameters.AddWithValue("@customer_name", orderQuery.CustomerName);
      command.Parameters.AddWithValue("@status", orderQuery.Status);

      using var reader = await command.ExecuteReaderAsync();

      if (await reader.ReadAsync())
      {
        var orderInfo = new OrderResponse
        {
          OrderId = 0,
          OrderDate = DateTime.Now,
          Status = orderQuery.Status,
          JewelryName = reader.GetString("jewelry_name"),
          Metal = reader.GetString("metal_name"),
          Style = reader.GetString("style_name"),
          Gemstone = reader.GetString("gemstone_name"),
          Quantity = orderQuery.Quantity,
          UnitPrice = reader.GetDecimal("total_price"),
          TotalAmount = reader.GetDecimal("total_price") * orderQuery.Quantity
        };

        return orderInfo;
      }
      return null;
    }

    public async Task<OrderResponse> GetOrderIdForResponseAsync(OrderResponse orderResponse)
    {
      var orderInfo = orderResponse;
      using var connection = CreateConnection();
      await connection.OpenAsync();

      using var command = new NpgsqlCommand(
          @"SELECT MAX(id) AS current_order
          FROM orders;",
        connection);

      using var reader = await command.ExecuteReaderAsync();

      while (await reader.ReadAsync())
      {
        orderInfo.OrderId = reader.GetInt32("current_order");
      }
      return orderInfo;
    }

    public async Task CreateOrderItemAsync(OrderResponse orderResponse, OrderQuery orderQuery)
    {
      var orderInfo = orderResponse;
      using var connection = CreateConnection();
      await connection.OpenAsync();

      using var command = new NpgsqlCommand(
          @"INSERT INTO orderItems (order_id, jewelry_id, quantity, unit_price)
          VALUES (@order_id, @jewelry_id, @quantity, @unit_price);",
        connection);
      command.Parameters.AddWithValue("@order_id", orderResponse.OrderId);
      command.Parameters.AddWithValue("@jewelry_id", orderQuery.JewelryId);
      command.Parameters.AddWithValue("@quantity", orderQuery.Quantity);
      command.Parameters.AddWithValue("@unit_price", orderResponse.TotalAmount / orderQuery.Quantity);

      using var reader = await command.ExecuteReaderAsync();

    }

    public async Task<bool> DeleteOrderAndItemsAsync(int id)
    {
      using var connection = CreateConnection();
      await connection.OpenAsync();

      using var command = new NpgsqlCommand(
          @"DELETE FROM orderItems WHERE order_id = @id;
          DELETE FROM orders WHERE id = @id;",
          connection);

      command.Parameters.AddWithValue("@id", id);

      int rowsAffected = await command.ExecuteNonQueryAsync();

      return rowsAffected > 0;
    }
  }
}
