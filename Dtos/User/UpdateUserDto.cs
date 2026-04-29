using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace AuthApi.Dtos.User
{
    public class UpdateUserDto
    {
        
        [MaxLength(100)]
        [MinLength(3)]
        public string? Name { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(100)]
        [MinLength(6)]
        public string? Password { get; set; }

        [Required]
        public string CurrentPassword { get; set; }
    }
}