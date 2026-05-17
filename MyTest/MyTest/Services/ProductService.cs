using Microsoft.Data.SqlClient;
using MyTest.Models;

namespace MyTest.Services
{
    public class ProductService : IProductService
    {
        private readonly string _connectionString;
        public ProductService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("SELECT Id, Title, Price, Category FROM Product", connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                products.Add(new Product
                {
                    Id       = reader.GetInt32(0),
                    Title    = reader.GetString(1),
                    Price    = reader.GetDecimal(2),
                    Category = reader.GetString(3)
                });
            }

            return products;
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("SELECT Id, Title, Price, Category FROM Product WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);  // never concatenate strings — this prevents SQL injection

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Product
                {
                    Id       = reader.GetInt32(0),
                    Title    = reader.GetString(1),
                    Price    = reader.GetDecimal(2),
                    Category = reader.GetString(3)
                };
            }

            return null;
        }
    }
}
