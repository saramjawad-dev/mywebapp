using System.ComponentModel.DataAnnotations;

namespace mywebapp.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string password { get; set; } = null!;
    }
}
