using Microsoft.AspNetCore.Mvc;
using TugasLKM1.Models;
using TugasLKM1.Repositories;

namespace TugasLKM1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DestinationController : ControllerBase
    {
        private readonly DestinationRepository _repo;

        public DestinationController(DestinationRepository repo)
        {
            _repo = repo;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(new { success = true, data = await _repo.GetAll() });
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _repo.GetById(id);

            if (data == null)
                return NotFound(new { success = false });

            return Ok(new { success = true, data });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Destination d)
        {
            var id = await _repo.Create(d);
            return Ok(new { success = true, data = id });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Destination d)
        {
            var ok = await _repo.Update(id, d);

            if (!ok)
                return NotFound(new { success = false });

            return Ok(new { success = true });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _repo.Delete(id);

            if (!ok)
                return NotFound(new { success = false });

            return Ok(new { success = true });
        }
    }
}