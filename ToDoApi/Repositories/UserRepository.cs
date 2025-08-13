using Dapper;
using System.Data;
using ToDoApi.Models;

namespace ToDoApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnection _db;

        public UserRepository(IDbConnection db)
        {
            _db = db;
        }
        // Signup: Insert new user
        public async Task<int> SignupAsync(User user)
        {
            string sql = @"INSERT INTO Users (Username, Email, Password) 
                   VALUES (@Username, @Email, @Password);
                   SELECT CAST(SCOPE_IDENTITY() as int);";

            int newUserId = await _db.ExecuteScalarAsync<int>(sql, user);
            return newUserId;
        }

        // Login: Validate username/email and password
        public async Task<User?> LoginAsync(string usernameOrEmail, string password)
        {
            string sql = @"SELECT * FROM Users 
                   WHERE (Username = @User OR Email = @User) 
                   AND Password = @Password";

            var user = await _db.QueryFirstOrDefaultAsync<User>(
                sql, new { User = usernameOrEmail, Password = password }
            );
            return user;
        }

    }
}
