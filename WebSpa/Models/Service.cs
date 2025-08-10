using System.ComponentModel.DataAnnotations;

namespace WebSpa.Models
{
    public class Service
    {
        public int Id { get; set; }


        [Required]
        [StringLength(50)]
        public string Name { get; set; } 

        [Required]
        [StringLength(500)]
        public string Description { get; set; } 


        public decimal Price { get; set; }
       
    }
}
