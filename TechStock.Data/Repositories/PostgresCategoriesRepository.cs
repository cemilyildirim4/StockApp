using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStock.Core.Entities;
using TechStock.Core.Interfaces;
using Dapper;
using Npgsql;
using System.Data;

namespace TechStock.Data.Repositories
{
    public class PostgresCategoriesRepository : ICategoriesRepository
    {
        private readonly string _connectionString; 

        public PostgresCategoriesRepository(string connectionString)
        {
            _connectionString = connectionString;
        } 

        private IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            using var connection = CreateConnection();
            var sql = "SELECT * FROM Categories";
            return await connection.QueryAsync<Category>(sql);
        }
        public async Task<int> AddCategoryAsync(Category entity)
        {
            using var connection = CreateConnection();
            var sql = "INSERT INTO Categories (Name, Description) VALUES (@Name, @Description) RETURNING Id";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }
        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            const string sql = "SELECT * FROM Categories WHERE Id = @Id";
            using var connection = CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Category>(sql, new { Id = id });
        }
        public async Task<int> DeleteCategoryAsync(int id)
        {
            const string sql = "DELETE FROM Categories WHERE Id = @Id";
            using var connection = CreateConnection();
            return await connection.ExecuteAsync(sql, new { Id = id });
        }
        public async Task<int> UpdateCategoryAsync(Category entity)
        {
            const string sql = "UPDATE Categories SET Name = @Name, Description = @Description WHERE Id = @Id";
            using var connection = CreateConnection();
            return await connection.ExecuteAsync(sql, entity);
        }
    }
}
