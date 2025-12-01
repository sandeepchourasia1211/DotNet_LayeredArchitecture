using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BOL
{
    [Table("Employee")]
    public class Employee
    {
        [Key]
        public int Eid { get; set; }
        public string? EName { get; set; }
        public string? Gender { get; set; }
        public string? Email { get; set; }
        public double Salary { get; set; }
        public DateTime DOB { get; set; }
        
        [ForeignKey("Department")]
        public int? Did { get; set; }
        public  Department? Department { get; set; }

       
    }

}