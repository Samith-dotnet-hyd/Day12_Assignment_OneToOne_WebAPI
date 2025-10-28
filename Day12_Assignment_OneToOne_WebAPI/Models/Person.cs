using System.ComponentModel.DataAnnotations;

namespace Day12_Assignment_OneToOne_WebAPI.Models
{
    public class Person
    {
        [Key]
        public int PersonId { get; set; }

        [Required]
        public string Name { get; set; }

        
        public Passport Passport { get; set; }
    }
}
