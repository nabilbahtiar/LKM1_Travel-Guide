using Microsoft.AspNetCore.Mvc;
using TugasLKM1.Models;
using TugasLKM1.Repositories;

namespace TugasLKM1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserRepository _repo;

        public UserController(UserRepository repo)
        {
            _repo = repo;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _repo.GetAll();

            return Ok(new
            {
                success = true,
                message = "Success",
                data
            });
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _repo.GetById(id);

            if (user == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "User not found"
                });
            }

            return Ok(new
            {
                success = true,
                message = "Success",
                data = user
            });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(User u)
        {
            var id = await _repo.Create(u);

            return Ok(new
            {
                success = true,
                message = "User created",
                data = id
            });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, User u)
        {
            var ok = await _repo.Update(id, u);

            if (!ok)
            {
                return NotFound(new
                {
                    success = false,
                    message = "User not found"
                });
            }

            return Ok(new
            {
                success = true,
                message = "User updated"
            });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _repo.Delete(id);

            if (!ok)
            {
                return NotFound(new
                {
                    success = false,
                    message = "User not found"
                });
            }

            return Ok(new
            {
                success = true,
                message = "User deleted"
            });
        }
    }
}