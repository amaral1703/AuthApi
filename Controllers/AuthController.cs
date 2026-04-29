using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AuthApi.Data;
using AuthApi.Dtos.Auth;
using AuthApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/Auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly PasswordHasher _passwordHasher;
        private readonly JwtTokenService _jwtTokenService;

        public AuthController(AppDbContext appDbContext, PasswordHasher passwordHasher, JwtTokenService jwtTokenService)
        {
            _appDbContext = appDbContext;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto userLoginDto )
        {
            var user = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Email == userLoginDto.Email);
            
            if (user == null || !_passwordHasher.VerifyPassword(userLoginDto.Password, user.Password))
                return Unauthorized("invalid credentials");

            var token = _jwtTokenService.GenerateJwtToken(user);
            return Ok(new {token} );
        }
    }
}