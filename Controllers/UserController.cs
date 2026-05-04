using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AuthApi.Dtos.User;
using AuthApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _userService.CreateUserAsync(dto, HttpContext.RequestAborted);
            _logger.LogInformation("CreateUser completed for userId {UserId}", created.Id);
            return Ok(created);
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<UserResponseDto>>> GetUsers()
        {
            var users = await _userService.GetUsersAsync(HttpContext.RequestAborted);
            return Ok(users);
        }

        [Authorize]
        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            var deleted = await _userService.DeleteUserAsync(userId, HttpContext.RequestAborted);
            if (!deleted)
                return NotFound("user not found!");

            return Ok(userId);
        }

        [Authorize]
        [HttpGet("{userId}")]
        public async Task<ActionResult<UserResponseDto>> GetUser(int userId)
        {
            var user = await _userService.GetUserByIdAsync(userId, HttpContext.RequestAborted);
            if (user == null)
                return NotFound("user not found!");

            return Ok(user);
        }

        [Authorize]
        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUser(int userId, [FromBody] UpdateUserDto updateUserDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "sub");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedUserId))
                return Unauthorized();

            if (loggedUserId != userId)
                return Forbid();

            var updated = await _userService.UpdateUserAsync(userId, loggedUserId, updateUserDto, HttpContext.RequestAborted);
            if (updated == null)
                return NotFound("user not found!");

            return Ok(updated);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier || c.Type == "sub");
            if (userIdClaim == null)
                return Unauthorized();

            if(!int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized();

            var user = await _userService.GetUserByIdAsync(userId, HttpContext.RequestAborted);
            if(user == null)
                return NotFound("User not found!");

            return Ok(user);
        }

    }
}