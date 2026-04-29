using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AuthApi.Dtos.Auth
{
    public class UserLoginDto
    {
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set;}
        [MaxLength(100)]
        [MinLength(6)]
        public string Password { get; set; }
    }
}