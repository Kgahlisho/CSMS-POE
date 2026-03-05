using System.ComponentModel.DataAnnotations;

namespace Part1ex.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Password { get; set; }


        [Required]
        public string? Role { get; set; }
    }
}
