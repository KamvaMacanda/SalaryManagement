using System.ComponentModel.DataAnnotations;

namespace SalaryManagement.Models
{
    public class Benefit
    {
        [Key]
        public int BenefitId { get; set; } 

        public string BenefitName { get; set; }

        public string BenefitDescription { get; set; }


        //FK for employees  
        [Display(Name = "Employee")]
        public int? EmployeeID { get; set; }
        public Employee? Employee { get; set; }
    }
}
