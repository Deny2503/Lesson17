using System.ComponentModel.DataAnnotations;

namespace Lesson17.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        public string? Description { get; set; }

        public string? Author { get; set; }

        public int? Year { get; set; }
    }
}
