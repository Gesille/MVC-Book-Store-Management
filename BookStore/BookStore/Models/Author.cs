using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        public string? FullName { get; set; }
    }
}
