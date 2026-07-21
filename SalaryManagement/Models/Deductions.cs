using System.ComponentModel.DataAnnotations;

namespace SalaryManagement.Models
{
    public class Deductions
    {

        [Key]
        public int DeductionID { get; set; } 

        public string DeductionName { get; set; } 

        public int DeductionAmount { get; set; }

        [Display(Name = "Employee")]
        public int? EmployeeID { get; set; }
        public Employee? Employee { get; set; }
    }
}
