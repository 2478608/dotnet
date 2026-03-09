using System.ComponentModel.DataAnnotations;

namespace major.Models
{
    public class Grade
    {
        [Key]
        public int GradeId { get; set; }

        public int Score { get; set; }

        public int AssignmentId { get; set; }

        public Assignment Assignment { get; set; }
    }
}
