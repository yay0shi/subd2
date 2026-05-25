using System.ComponentModel.DataAnnotations;

namespace subd2.Models
{
    public class Role
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; } 
        public string Label { get; set; } 
    }
}