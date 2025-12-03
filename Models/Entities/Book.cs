using System.ComponentModel.DataAnnotations;

namespace Library.Models.Entities
{
    public class Book
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string ISBN { get; set; } = null!;
        public int PublicationYear { get; set; }

        
    }
}
