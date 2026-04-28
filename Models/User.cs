using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AuthApi.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required (ErrorMessage = "name is a required field")]
        [MaxLength(100, ErrorMessage ="name is too long - max 100 characters")]
        [MinLength(3, ErrorMessage ="name must be at least 3 characters")]
        public string Name { get; set; }
        [Required (ErrorMessage = "email is a required field")]
        [MaxLength(100, ErrorMessage ="email is too long - max 100 characters")]
        [EmailAddress(ErrorMessage ="invalid email adress")]
        public string Email { get; set; }
        [Required (ErrorMessage = "password is a required field")]
        [MaxLength(100, ErrorMessage ="password is too long - max 100 characters")]
        [MinLength(6, ErrorMessage ="passemail must be at least 6 characters")]
        public string Password { get; set; }
    }
}