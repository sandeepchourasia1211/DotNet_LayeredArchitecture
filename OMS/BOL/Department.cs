using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BOL
{
    [Table("Department")]
    public class Department
    {
        [Key]
        public int Did { get; set; }
        public string? DName { get; set; }
        public string? Description { get; set; }
        public virtual IEnumerable<Employee>? Employees { get; set; }
    }
}
