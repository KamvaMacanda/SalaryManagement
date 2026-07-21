using System.ComponentModel.DataAnnotations;

namespace SalaryManagement.Models
{
    public class Salary
    {

        [Key]

        public int SalaryId { get; set; } 

        public int BasicSalary { get; set; }
        public bool SignBouns { get; set; }

        public int HousingAllowance { get; set; }

        public  int Overtime { get; set; } 

        public int TaxPercentage { get; set; }

        public int PensionPercentage { get; set; }


        //FK for employees  
        [Display (Name = "Employee")]
        public int? EmployeeID { get; set; } 
        public Employee ? Employee { get; set; }




    }
}
