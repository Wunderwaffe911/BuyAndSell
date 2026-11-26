using BuyAndSell.Models;
using Microsoft.Data.SqlClient;

namespace BuyAndSell.Repositories
{
    public class ItemRepository
    {
        private readonly string _connectionString;

        public ItemRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public List<Item> GetTop(int count)
        {
            var items = new List<Item>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                @"SELECT TOP (@Count) i.Id, i.Title, i.Category, i.Platform, i.Price, i.Description, i.ImageUrl, i.CreatedAt, i.UserId, u.Name
                  FROM Items i
                  INNER JOIN Users u ON i.UserId = u.Id
                  ORDER BY i.CreatedAt DESC", conn);
            cmd.Parameters.AddWithValue("@Count", count);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapItem(reader));
            }
            return items;
        }

        public List<Item> GetAll(string? category = null)
        {
            var items = new List<Item>();
            using var conn = new SqlConnection(_connectionString);
            var sql = @"SELECT i.Id, i.Title, i.Category, i.Platform, i.Price, i.Description, i.ImageUrl, i.CreatedAt, i.UserId, u.Name
                        FROM Items i
                        INNER JOIN Users u ON i.UserId = u.Id";

            if (!string.IsNullOrWhiteSpace(category))
            {
                sql += " WHERE i.Category = @Category";
            }
            sql += " ORDER BY i.CreatedAt DESC";

            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(category))
            {
                cmd.Parameters.AddWithValue("@Category", category);
            }

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapItem(reader));
            }
            return items;
        }

        public Item? GetById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                @"SELECT i.Id, i.Title, i.Category, i.Platform, i.Price, i.Description, i.ImageUrl, i.CreatedAt, i.UserId, u.Name
                  FROM Items i
                  INNER JOIN Users u ON i.UserId = u.Id
                  WHERE i.Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapItem(reader);
            }
            return null;
        }

        public List<Item> GetByUserId(int userId)
        {
            var items = new List<Item>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                @"SELECT i.Id, i.Title, i.Category, i.Platform, i.Price, i.Description, i.ImageUrl, i.CreatedAt, i.UserId, u.Name
                  FROM Items i
                  INNER JOIN Users u ON i.UserId = u.Id
                  WHERE i.UserId = @UserId
                  ORDER BY i.CreatedAt DESC", conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add(MapItem(reader));
            }
            return items;
        }

        public Item? GetByIdAndUserId(int id, int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                @"SELECT i.Id, i.Title, i.Category, i.Platform, i.Price, i.Description, i.ImageUrl, i.CreatedAt, i.UserId, u.Name
                  FROM Items i
                  INNER JOIN Users u ON i.UserId = u.Id
                  WHERE i.Id = @Id AND i.UserId = @UserId", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapItem(reader);
            }
            return null;
        }

        public int CountByUserId(int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM Items WHERE UserId = @UserId", conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public void Create(Item item)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                @"INSERT INTO Items (Title, Category, Platform, Price, Description, ImageUrl, UserId)
                  VALUES (@Title, @Category, @Platform, @Price, @Description, @ImageUrl, @UserId)", conn);
            cmd.Parameters.AddWithValue("@Title", item.Title);
            cmd.Parameters.AddWithValue("@Category", item.Category);
            cmd.Parameters.AddWithValue("@Platform", item.Platform);
            cmd.Parameters.AddWithValue("@Price", item.Price);
            cmd.Parameters.AddWithValue("@Description", item.Description);
            cmd.Parameters.AddWithValue("@ImageUrl", (object?)item.ImageUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UserId", item.UserId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Item item, int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                @"UPDATE Items
                  SET Title = @Title, Category = @Category, Platform = @Platform,
                      Price = @Price, Description = @Description, ImageUrl = @ImageUrl
                  WHERE Id = @Id AND UserId = @UserId", conn);
            cmd.Parameters.AddWithValue("@Title", item.Title);
            cmd.Parameters.AddWithValue("@Category", item.Category);
            cmd.Parameters.AddWithValue("@Platform", item.Platform);
            cmd.Parameters.AddWithValue("@Price", item.Price);
            cmd.Parameters.AddWithValue("@Description", item.Description);
            cmd.Parameters.AddWithValue("@ImageUrl", (object?)item.ImageUrl ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Id", item.Id);
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id, int userId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM Items WHERE Id = @Id AND UserId = @UserId", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteByAdmin(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM Items WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        private Item MapItem(SqlDataReader reader)
        {
            return new Item
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Category = reader.GetString(2),
                Platform = reader.GetString(3),
                Price = reader.GetDecimal(4),
                Description = reader.GetString(5),
                ImageUrl = reader.IsDBNull(6) ? null : reader.GetString(6),
                CreatedAt = reader.GetDateTime(7),
                UserId = reader.GetInt32(8),
                SellerName = reader.GetString(9)
            };
        }
    }
}