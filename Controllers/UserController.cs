using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // In-memory store with fast lookup
        private static readonly Dictionary<int, User> Users = new();
        private static int _nextId = 1;

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            return Ok(Users.Values);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetUserById(int id)
        {
            if (!Users.TryGetValue(id, out var user))
                return NotFound(new { message = $"User with ID {id} not found." });

            return Ok(user);
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] User newUser)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            newUser.Id = _nextId++;
            Users[newUser.Id] = newUser;

            return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!Users.TryGetValue(id, out var existing))
                return NotFound(new { message = $"User with ID {id} not found." });

            existing.Name = updatedUser.Name;
            existing.Email = updatedUser.Email;

            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteUser(int id)
        {
            if (!Users.ContainsKey(id))
                return NotFound(new { message = $"User with ID {id} not found." });

            Users.Remove(id);
            return NoContent();
        }
    }
}