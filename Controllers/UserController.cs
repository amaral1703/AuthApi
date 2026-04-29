using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AuthApi.Data;
using AuthApi.Models;
using AuthApi.Services;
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
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _appDbContext.Users.ToListAsync();
            return Ok(users);
        }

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

        [HttpGet("{userId}")]
        public async Task<ActionResult<User>> GetUser(int userId)
        {
            // _appDbContext.Users.ExecuteDeleteAsync(userId);
            var user = await _appDbContext.Users.FindAsync(userId);
            if (user == null)
                return NotFound("user not found!");

            return Ok(user);
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUser(int userId, [FromBody] User newUser)
        {
            var user = await _appDbContext.Users.FindAsync(userId);
            if (user == null)
                return NotFound("user not found!");
        
            _appDbContext.Entry(user).CurrentValues.SetValues(newUser);
            await _appDbContext.SaveChangesAsync();
            
            return StatusCode(201, newUser);
        }

    }
}