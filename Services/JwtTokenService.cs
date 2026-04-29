using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AuthApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace AuthApi.Services
{
    public class JwtTokenService
    {
        public string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
              new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),  
              new Claim(JwtRegisteredClaimNames.Email , user.Email),  
              new Claim(JwtRegisteredClaimNames.UniqueName, user.Name)  
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("5da487a182eec34f693eb1766431446bf04eacfe52bd9a132bde1772e01f4469"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.Now.AddHours(1);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);


        }
        
    }
}