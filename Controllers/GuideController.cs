using Microsoft.AspNetCore.Mvc;
using TugasLKM1.Models;
using TugasLKM1.Repositories;

namespace TugasLKM1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuideController : ControllerBase
    {
        private readonly GuideRepository _repo;

        public GuideController(GuideRepository repo)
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
                return NotFound(new { success = false, message = "Guide not found" });

            return Ok(new { success = true, message = "Success", data });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(Guide g)
        {
            var id = await _repo.Create(g);

            return Ok(new { success = true, message = "Guide created", data = id });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Guide g)
        {
            var ok = await _repo.Update(id, g);

            if (!ok)
                return NotFound(new { success = false, message = "Guide not found" });

            return Ok(new { success = true, message = "Guide updated" });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _repo.Delete(id);

            if (!ok)
                return NotFound(new { success = false, message = "Guide not found" });

            return Ok(new { success = true, message = "Guide deleted" });
        }
    }
}