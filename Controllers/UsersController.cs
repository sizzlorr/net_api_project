using Microsoft.AspNetCore.Mvc;
using Simple_API_net.Models;
using System.Collections.Generic;
using System.Linq;

namespace Simple_API_net.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> users = new List<User>();
        private static int nextId = 1;

        [HttpGet]
        public ActionResult<IEnumerable<User>> Get() => Ok(users);

        [HttpGet("{id}")]
        public ActionResult<User> Get(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        [ServiceFilter(typeof(ValidateModelAttribute))]
        public ActionResult<User> Post([FromBody] User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
                return BadRequest("Invalid user data.");
            user.Id = nextId++;
            users.Add(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        [ServiceFilter(typeof(ValidateModelAttribute))]
        public ActionResult Put(int id, [FromBody] User user)
        {
            var existing = users.FirstOrDefault(u => u.Id == id);
            if (existing == null) return NotFound();
            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
                return BadRequest("Invalid user data.");
            existing.Name = user.Name;
            existing.Email = user.Email;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            users.Remove(user);
            return NoContent();
        }
    }
}
