using System.ComponentModel.DataAnnotations;

namespace major.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public string Title { get; set; }

        public int Credits { get; set; }

        public int InstructorId { get; set; }

        public Instructor Instructor { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }

        public ICollection<Assignment> Assignments { get; set; }
    }
}
