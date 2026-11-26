using BuyAndSell.Models;
using Microsoft.Data.SqlClient;

namespace BuyAndSell.Repositories
{
    public class ContactRepository
    {
        private readonly string _connectionString;

        public ContactRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public void Create(ContactMessage message)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO ContactMessages (Name, Email, Message) VALUES (@Name, @Email, @Message)", conn);
            cmd.Parameters.AddWithValue("@Name", message.Name);
            cmd.Parameters.AddWithValue("@Email", message.Email);
            cmd.Parameters.AddWithValue("@Message", message.Message);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}