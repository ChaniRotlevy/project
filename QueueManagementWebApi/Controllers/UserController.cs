using BLL;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace QueueManagementWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserBll _userBll = new UserBll();

        // GET: api/User
        [HttpGet]
        public ActionResult<List<UserDto>> Get()
        {
            return Ok(_userBll.GetAllUsers());
        }

        // GET api/User/5
        [HttpGet("{id}")]
        public ActionResult<UserDto> Get(int id)
        {
            UserDto? user = _userBll.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        // POST api/User
        [HttpPost]
        public ActionResult<UserDto> Post([FromBody] UserDto userDto)
        {
            UserDto? created = _userBll.CreateUser(userDto);
            if (created == null)
            {
                return BadRequest();
            }
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT api/User/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UserDto userDto)
        {
            if (!_userBll.UpdateUser(id, userDto))
            {
                return NotFound();
            }
            return NoContent();
        }

        // DELETE api/User/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_userBll.DeleteUser(id))
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}