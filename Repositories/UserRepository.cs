using Dapper;
using TugasLKM1.Helpers;
using TugasLKM1.Models;

namespace TugasLKM1.Repositories
{
    public class UserRepository
    {
        private readonly DbConnection _db;

        public UserRepository(DbConnection db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<IEnumerable<User>> GetAll()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<User>("SELECT * FROM users");
        }

        // GET BY ID
        public async Task<User?> GetById(int id)
        {
            using var conn = _db.CreateConnection();

            var sql = "SELECT * FROM users WHERE id = @Id";

            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }

        // CREATE
        public async Task<int> Create(User user)
        {
            using var conn = _db.CreateConnection();

            var sql = @"INSERT INTO users (name,email,password,role)
                        VALUES (@Name,@Email,@Password,@Role)
                        RETURNING id";

            return await conn.ExecuteScalarAsync<int>(sql, user);
        }

        // UPDATE
        public async Task<bool> Update(int id, User user)
        {
            using var conn = _db.CreateConnection();

            var sql = @"UPDATE users SET 
                        name=@Name,
                        email=@Email,
                        password=@Password,
                        role=@Role,
                        updated_at=CURRENT_TIMESTAMP
                        WHERE id=@Id";

            return await conn.ExecuteAsync(sql, new
            {
                user.Name,
                user.Email,
                user.Password,
                user.Role,
                Id = id
            }) > 0;
        }

        // DELETE
        public async Task<bool> Delete(int id)
        {
            using var conn = _db.CreateConnection();

            return await conn.ExecuteAsync(
                "DELETE FROM users WHERE id=@Id",
                new { Id = id }
            ) > 0;
        }
    }
}