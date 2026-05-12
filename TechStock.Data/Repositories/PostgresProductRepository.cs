using System.Data;
using Dapper;
using Npgsql;
using TechStock.Core.Entities;
using TechStock.Core.Interfaces;

namespace TechStock.Data.Repositories
{
    public class PostgresProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        //constructor injection
        public PostgresProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {   
            const string query = "SELECT p.*, c.name as CategoryName FROM products p INNER JOIN categories c ON p.category_id = c.id";
            using var connection = CreateConnection();
            return await connection.QueryAsync<Product>(query);
        }

        public async Task<int> AddProductAsync(Product entity)
        {
            const string query = @"
              INSERT INTO Products (name , barcode , price , stock_quantity , category_id)
              VALUES (@Name , @Barcode , @Price , @StockQuantity , @CategoryId)
            ";
            using var connection = CreateConnection();
            return await connection.ExecuteAsync(query, entity);
        }

        public async Task<int> DeleteProductAsync(int id)
        {
            const string query = "DELETE FROM Products WHERE id = @Id";
            using var connection = CreateConnection();
            return await connection.ExecuteAsync(query, new { Id = id });
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            const string query = "SELECT * FROM Products WHERE id = @Id";
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Product>(query, new { Id = id });
        }

        public async Task<int> UpdateProductAsync(Product entity)
        {
            const string query = @"
              UPDATE Products
              SET name = @Name , barcode = @Barcode , price = @Price , stock_quantity = @StockQuantity , category_id = @CategoryId
              WHERE id = @Id
            ";
            using var connection = CreateConnection();
            return await connection.ExecuteAsync(query, entity);

        }

        
    }
}
