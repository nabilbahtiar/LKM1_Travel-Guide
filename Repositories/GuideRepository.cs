using Dapper;
using TugasLKM1.Helpers;
using TugasLKM1.Models;

namespace TugasLKM1.Repositories
{
    public class GuideRepository
    {
        private readonly DbConnection _db;

        public GuideRepository(DbConnection db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<IEnumerable<Guide>> GetAll()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Guide>("SELECT * FROM guides");
        }

        // GET BY ID
        public async Task<Guide?> GetById(int id)
        {
            using var conn = _db.CreateConnection();

            var sql = "SELECT * FROM guides WHERE id = @Id";

            return await conn.QueryFirstOrDefaultAsync<Guide>(sql, new { Id = id });
        }

        // CREATE
        public async Task<int> Create(Guide g)
        {
            using var conn = _db.CreateConnection();

            var sql = @"INSERT INTO guides (user_id,experience_years,language,price_per_day)
                        VALUES (@User_Id,@Experience_Years,@Language,@Price_Per_Day)
                        RETURNING id";

            return await conn.ExecuteScalarAsync<int>(sql, g);
        }

        // UPDATE
        public async Task<bool> Update(int id, Guide g)
        {
            using var conn = _db.CreateConnection();

            var sql = @"UPDATE guides SET
                        user_id=@User_Id,
                        experience_years=@Experience_Years,
                        language=@Language,
                        price_per_day=@Price_Per_Day,
                        updated_at=CURRENT_TIMESTAMP
                        WHERE id=@Id";

            return await conn.ExecuteAsync(sql, new
            {
                g.User_Id,
                g.Experience_Years,
                g.Language,
                g.Price_Per_Day,
                Id = id
            }) > 0;
        }

        // DELETE
        public async Task<bool> Delete(int id)
        {
            using var conn = _db.CreateConnection();

            return await conn.ExecuteAsync(
                "DELETE FROM guides WHERE id=@Id",
                new { Id = id }
            ) > 0;
        }
    }
}