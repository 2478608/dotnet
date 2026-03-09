using System.ComponentModel.DataAnnotations;

namespace major.Models
{
    public class Assignment
    {
        [Key]
        public int AssignmentId { get; set; }

        public string Title { get; set; }

        public int CourseId { get; set; }

        public Course Course { get; set; }

        public ICollection<Grade> Grades { get; set; }
    }
}
