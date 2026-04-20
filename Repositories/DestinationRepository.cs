using Dapper;
using TugasLKM1.Helpers;
using TugasLKM1.Models;

namespace TugasLKM1.Repositories
{
    public class DestinationRepository
    {
        private readonly DbConnection _db;

        public DestinationRepository(DbConnection db)
        {
            _db = db;
        }

        // GET ALL
        public async Task<IEnumerable<Destination>> GetAll()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Destination>("SELECT * FROM destinations");
        }
        
        // GET BY ID
        public async Task<Destination?> GetById(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Destination>(
                "SELECT * FROM destinations WHERE id=@Id",
                new { Id = id });
        }

        //CREATE
        public async Task<int> Create(Destination d)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO destinations (name,location,description)
                  VALUES (@Name,@Location,@Description)
                  RETURNING id", d);
        }

        //UPDATE
        public async Task<bool> Update(int id, Destination d)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                @"UPDATE destinations SET
                  name=@Name,
                  location=@Location,
                  description=@Description,
                  updated_at=CURRENT_TIMESTAMP
                  WHERE id=@Id",
                new { d.Name, d.Location, d.Description, Id = id }) > 0;
        }

        //DELETE
        public async Task<bool> Delete(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                "DELETE FROM destinations WHERE id=@Id",
                new { Id = id }) > 0;
        }
    }
}