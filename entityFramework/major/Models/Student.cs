using System.ComponentModel.DataAnnotations;

namespace major.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public string Email { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
    }
}