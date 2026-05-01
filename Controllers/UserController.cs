using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AuthApi.Data;
using AuthApi.Dtos.User;
using AuthApi.Models;
using AuthApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly PasswordHasher _passwordHasher;
        public UserController(AppDbContext appDbContext, PasswordHasher passwordHasher)
        {
            _appDbContext = appDbContext;
            _passwordHasher = passwordHasher;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(User user)
        {
            user.Password = _passwordHasher.HashPassword(user.Password);
            _appDbContext.Users.Add(user);
            await _appDbContext.SaveChangesAsync();

            return Ok(user);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _appDbContext.Users.ToListAsync();
            return Ok(users);
        }

        [Authorize]
        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            // _appDbContext.Users.ExecuteDeleteAsync(userId);
            var user = await _appDbContext.Users.FindAsync(userId);
            if (user == null)
                return NotFound("user not found!");

            _appDbContext.Users.Remove(user);
            await _appDbContext.SaveChangesAsync();
            return Ok(userId);
        }

        [Authorize]
        [HttpGet("{userId}")]
        public async Task<ActionResult<User>> GetUser(int userId)
        {
            
            var user = await _appDbContext.Users.FindAsync(userId);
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
            var user = await _appDbContext.Users.FindAsync(userId);
            if (user == null)
                return NotFound("user not found!");

            if (!_passwordHasher.VerifyPassword(updateUserDto.CurrentPassword, user.Password))
                return BadRequest("Current password is incorrect");

            if(!string.IsNullOrEmpty(updateUserDto.Password))
                user.Password = _passwordHasher.HashPassword(updateUserDto.Password);

            if(!string.IsNullOrEmpty(updateUserDto.Name))
                user.Name = updateUserDto.Name;

            if(!string.IsNullOrEmpty(updateUserDto.Email))
                user.Email = updateUserDto.Email;
            
            await _appDbContext.SaveChangesAsync();
            
            return StatusCode(201, user);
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
            var user = await _appDbContext.Users.FindAsync(userId);
            if(user == null)
                return NotFound("User not found!");
            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email
            });
        }

    }
}