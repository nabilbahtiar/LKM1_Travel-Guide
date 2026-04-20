using Microsoft.AspNetCore.Mvc;
using TugasLKM1.Models;
using TugasLKM1.Repositories;

namespace TugasLKM1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewRepository _repo;

        public ReviewController(ReviewRepository repo)
        {
            _repo = repo;
        }

        //GET ALL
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
        public async Task<IActionResult> Create(Review r)
        {
            var id = await _repo.Create(r);
            return Ok(new { success = true, data = id });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Review r)
        {
            var ok = await _repo.Update(id, r);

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