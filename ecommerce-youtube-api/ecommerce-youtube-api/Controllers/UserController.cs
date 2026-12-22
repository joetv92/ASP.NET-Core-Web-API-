using System.Collections.Generic;
using COMMON.ENUMS;
using DTO;
using Microsoft.AspNetCore.Mvc;
using SIZE.SERVICE;
using USER.SERVICE;

namespace ecommerce_youtube_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {

        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers([FromQuery] int page = 1, [FromQuery] int take = 10)
        {
            var result = await _userService.GetAllUsersAsync(page, take);

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUser(UserDto user)
        {
            var result = await _userService.CreateUserAsync(user);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpPut("")]
        public async Task<IActionResult> UpdateUser( UserDto user)
        {
            var result = await _userService.UpdateUserAsync(user);

            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (result.StatusCode == ResponseStatusCode.Success)
                return Ok(result);

            if (result.StatusCode == ResponseStatusCode.InternalServerError)
                return StatusCode((int)result.StatusCode, result.Message);

            return StatusCode((int)result.StatusCode, result.Message);
        }
    }
}
