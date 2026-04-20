using Dapper;
using TugasLKM1.Helpers;
using TugasLKM1.Models;

namespace TugasLKM1.Repositories
{
    public class BookingRepository
    {
        private readonly DbConnection _db;

        public BookingRepository(DbConnection db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<IEnumerable<Booking>> GetAll()
        {
            using var conn = _db.CreateConnection();

            var sql = @"SELECT id, user_id, guide_id, destination_id,
                        booking_date, total_price, status
                        FROM bookings";

            return await conn.QueryAsync<Booking>(sql);
        }

        // GET BY ID
        public async Task<Booking?> GetById(int id)
        {
            using var conn = _db.CreateConnection();

            var sql = @"SELECT id, user_id, guide_id, destination_id,
                        booking_date, total_price, status
                        FROM bookings
                        WHERE id=@Id";

            return await conn.QueryFirstOrDefaultAsync<Booking>(sql, new { Id = id });
        }

        // CREATE
        public async Task<int> Create(Booking b)
        {
            using var conn = _db.CreateConnection();

            var sql = @"INSERT INTO bookings 
                        (user_id,guide_id,destination_id,booking_date,total_price,status)
                        VALUES (@User_Id,@Guide_Id,@Destination_Id,@Booking_Date,@Total_Price,@Status)
                        RETURNING id";

            return await conn.ExecuteScalarAsync<int>(sql, b);
        }

        // UPDATE
        public async Task<bool> Update(int id, Booking b)
        {
            using var conn = _db.CreateConnection();

            var sql = @"UPDATE bookings SET
                        user_id=@User_Id,
                        guide_id=@Guide_Id,
                        destination_id=@Destination_Id,
                        booking_date=@Booking_Date,
                        total_price=@Total_Price,
                        status=@Status,
                        updated_at=CURRENT_TIMESTAMP
                        WHERE id=@Id";

            return await conn.ExecuteAsync(sql, new
            {
                b.User_Id,
                b.Guide_Id,
                b.Destination_Id,
                b.Booking_Date,
                b.Total_Price,
                b.Status,
                Id = id
            }) > 0;
        }

        // DELETE
        public async Task<bool> Delete(int id)
        {
            using var conn = _db.CreateConnection();

            return await conn.ExecuteAsync(
                "DELETE FROM bookings WHERE id=@Id",
                new { Id = id }
            ) > 0;
        }
    }
}