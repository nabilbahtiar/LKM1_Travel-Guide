using Microsoft.AspNetCore.Mvc;
using TugasLKM1.Models;
using TugasLKM1.Repositories;

namespace TugasLKM1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly BookingRepository _repo;

        public BookingController(BookingRepository repo)
        {
            _repo = repo;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new
            {
                success = true,
                message = "Success",
                data = await _repo.GetAll()
            });
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _repo.GetById(id);

            if (data == null)
                return NotFound(new { success = false, message = "Booking not found" });

            return Ok(new { success = true, message = "Success", data });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Booking b)
        {
            var id = await _repo.Create(b);

            return Ok(new { success = true, message = "Booking created", data = id });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Booking b)
        {
            var ok = await _repo.Update(id, b);

            if (!ok)
                return NotFound(new { success = false, message = "Booking not found" });

            return Ok(new { success = true, message = "Booking updated" });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _repo.Delete(id);

            if (!ok)
                return NotFound(new { success = false, message = "Booking not found" });

            return Ok(new { success = true, message = "Booking deleted" });
        }
    }
}