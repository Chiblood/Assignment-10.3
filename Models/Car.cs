using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment_10._3.Models
{
    public class Car
    {
        [Key] // Primary Key, use this annotation if property is not named "Id" or "ClassNameId"
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string VIN { get; set; }

        [Required]
        [StringLength(100)]
        public string Make { get; set; }

        [Required]
        [StringLength(100)]
        public string Model { get; set; }

        [Range(1886, 2100)]
        public int Year { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
