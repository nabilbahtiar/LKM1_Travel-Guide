using Dapper;
using TugasLKM1.Helpers;
using TugasLKM1.Models;

namespace TugasLKM1.Repositories
{
    public class ReviewRepository
    {
        private readonly DbConnection _db;

        public ReviewRepository(DbConnection db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<IEnumerable<Review>> GetAll()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Review>("SELECT * FROM reviews");
        }

        //GET BY ID
        public async Task<Review?> GetById(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Review>(
                "SELECT * FROM reviews WHERE id=@Id",
                new { Id = id });
        }

        // CREATE
        public async Task<int> Create(Review r)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO reviews (booking_id,rating,comment)
                  VALUES (@Booking_Id,@Rating,@Comment)
                  RETURNING id", r);
        }

        // UPDATE
        public async Task<bool> Update(int id, Review r)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                @"UPDATE reviews SET
                  booking_id=@Booking_Id,
                  rating=@Rating,
                  comment=@Comment,
                  updated_at=CURRENT_TIMESTAMP
                  WHERE id=@Id",
                new { r.Booking_Id, r.Rating, r.Comment, Id = id }) > 0;
        }

        // DELETE
        public async Task<bool> Delete(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                "DELETE FROM reviews WHERE id=@Id",
                new { Id = id }) > 0;
        }
    }
}