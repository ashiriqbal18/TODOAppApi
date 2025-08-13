using Dapper;
using System.Data;
using ToDoApi.Models;

namespace ToDoApi.Repositories
{
    public class TasksRepository : ITasksRepository
    {
        private readonly IDbConnection _db;

        public TasksRepository(IDbConnection db)
        {
            _db = db;
        }

        // Get all tasks for a specific user
        public async Task<List<Tasks>> GetAllAsync(int userId)
        {
            string sql = "SELECT * FROM Tasks WHERE UserId = @UserId ORDER BY Id DESC";
            var tasks = await _db.QueryAsync<Tasks>(sql, new { UserId = userId });
            return tasks.ToList();
        }

        // Get a single task by Id
        public async Task<Tasks?> GetByIdAsync(int id)
        {
            string sql = "SELECT * FROM Tasks WHERE Id = @Id";
            return await _db.QueryFirstOrDefaultAsync<Tasks>(sql, new { Id = id });
        }

        // Add a new task
        public async Task<int> AddAsync(Tasks task)
        {
            string sql = @"INSERT INTO Tasks (Text, IsCompleted, UserId) 
                           VALUES (@Text, @IsCompleted, @UserId);
                           SELECT CAST(SCOPE_IDENTITY() as int);";
            int newId = await _db.ExecuteScalarAsync<int>(sql, task);
            return newId;
        }

        // Update task
        public async Task<bool> UpdateAsync(Tasks task)
        {
            string sql = @"UPDATE Tasks SET Text = @Text, IsCompleted = @IsCompleted 
                           WHERE Id = @Id";
            int rows = await _db.ExecuteAsync(sql, task);
            return rows > 0;
        }

        // Delete task
        public async Task<bool> DeleteAsync(int id)
        {
            string sql = "DELETE FROM Tasks WHERE Id = @Id";
            int rows = await _db.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }
    }
}
