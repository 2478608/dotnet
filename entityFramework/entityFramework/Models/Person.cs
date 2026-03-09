using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace entityFramework.Models
{
    public class Person
    {

        [Key]
        public Guid PersonId {  get; set; }


        [Required] 
        public string PersonName { get; set; }


        [Required]
        public string Email { get; set; }


        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public int CountryId { get; set; }
        public string? Address { get; set; }
        public bool ReceiveNewsLetters { get; set; }
    }
}
