using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string? Title { get; set; }

        [Required]
        [StringLength(100)]
        public string? Author { get; set; }

        [StringLength(20)]
        public string? ISBN { get; set; }

        [Range(0, 9999)]
        public int PublishedYear { get; set; }

        [Range(0, 1000)]
        public int AvailableCopies { get; set; } = 1;
    }
}
