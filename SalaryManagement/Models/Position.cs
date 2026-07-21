using System.ComponentModel.DataAnnotations;

namespace SalaryManagement.Models
{
    public class Position
    {
        [Key]
        public int PositionId { get; set; } 
        public string Title { get; set; }
         


        public ICollection<Employee> Employees { get; set; }
    }
}
