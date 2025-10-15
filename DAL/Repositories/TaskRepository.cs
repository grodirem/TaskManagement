using DAL.Interfaces;
using DAL.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly string? _connectionString;

        public TaskRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task Create(Tasks entity)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var sql = @"
                    INSERT INTO Tasks (Title, Description, IsCompleted, CreatedAt)
                    VALUES (@Title, @Description, @IsCompleted, @CreatedAt);
                    SELECT CAST(SCOPE_IDENTITY() as int)";

                var id = await db.QuerySingleAsync<int>(sql, entity);
                entity.Id = id;
            }
        }

        public async Task Delete(int id)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Tasks WHERE Id = @Id";
                int affectedRows = await db.ExecuteAsync(sql, new { Id = id });

                if (affectedRows == 0)
                    throw new KeyNotFoundException($"Task with ID {id} not found");
            }
        }

        public async Task<List<Tasks>> GetAll()
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var tasks = await db.QueryAsync<Tasks>(
                    "SELECT * FROM Tasks ORDER BY CreatedAt DESC");

                return tasks.AsList();
            }
        }

        public async Task<Tasks> GetById(int id)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var task = await db.QueryFirstOrDefaultAsync<Tasks>(
                    "SELECT * FROM Tasks WHERE Id = @Id",
                    new { Id = id });

                if (task == null)
                    throw new KeyNotFoundException($"Task with ID {id} not found");

                return task;
            }
        }

        public async Task Update(Tasks entity)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var sql = @"
                    UPDATE Tasks
                    SET Title = @Title,
                        Description = @Description,
                        IsCompleted = @IsCompleted
                    WHERE Id = @Id";

                int affectedRows = await db.ExecuteAsync(sql, entity);

                if (affectedRows == 0)
                    throw new KeyNotFoundException($"Task with ID {entity.Id} not found");
            }
        }
    }
}
