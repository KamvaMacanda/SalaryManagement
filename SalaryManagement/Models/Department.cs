using System.ComponentModel.DataAnnotations;

namespace SalaryManagement.Models
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }

        [Required]
        public string DepartmentName { get; set; } 
        
        [Required]
        public string DepartmentDescription { get; set; } = string.Empty;

        [Required]
        public string DepartmentHead { get; set; } = string.Empty;


        public ICollection<Employee> Employees { get; set; }
    }
}
