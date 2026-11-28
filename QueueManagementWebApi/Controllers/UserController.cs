using Microsoft.AspNetCore.Mvc;
using Entities;
using BLL;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace QueueManagementWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // GET: api/<UserController>
        [HttpGet]
        public ActionResult<List<User>> Get()
        {
            using(QueueManagement ctx = new QueueManagement())
            { 
                return ctx.Users.ToList(); 
            }
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public ActionResult<User> Get(int id)
        {
            using(QueueManagement ctx = new QueueManagement())
            {
                User? user=ctx.Users.Find(id);
                if (user == null)
                {
                    return NotFound();
                }
                return user;
            }
        }

        // POST api/<UserController>
        [HttpPost]
        public ActionResult<User> Post([FromBody] User user)
        {
            using(QueueManagement ctx = new QueueManagement())
            {
                ctx.Users.Add(user);
                ctx.SaveChanges();
                return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
            }
        }

        // PUT api/<UserController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] User user)
        {
            using(QueueManagement ctx = new QueueManagement())
            {
                User? existingUser = ctx.Users.Find(id);
                if (existingUser == null)
                {
                    return NotFound();
                }
                existingUser.Name = user.Name;
                existingUser.Email = user.Email;
                existingUser.Phone = user.Phone;
                ctx.SaveChanges();
                return NoContent();
            }
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using (QueueManagement ctx = new QueueManagement())
            {
                User? exiting = ctx.Users.Find(id);
                if (exiting == null)
                {
                    return NotFound();
                }
                ctx.Users.Remove(exiting);
                ctx.SaveChanges();
                return NoContent();
            }
        }
    }
}
