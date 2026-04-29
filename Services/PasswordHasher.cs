using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuthApi.Services
{
    public class PasswordHasher
    {
        public string HashPassword(string password)
        {
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            return hashedPassword;
        }
        
        public bool VerifyPassword(string password, string hash)
        {
            var isValid = BCrypt.Net.BCrypt.Verify(password, hash);
            return isValid;
        }
    }
}