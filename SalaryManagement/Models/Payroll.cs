using System.ComponentModel.DataAnnotations;

namespace SalaryManagement.Models
{
    public class Payroll
    {

        [Key]
        public int PayrollId { get; set; } 

        public int MonthlyPayroll { get; set; }  

        public int YearlyPayroll { get; set; }

        public int TotalDeductions { get; set; }

        public int GenneratedDate { get; set; }

        public int TotalSalary { get; set; } 

        public decimal Tax { get; set; }  



        //FK for employees  
        [Display(Name = "Employee")]
        public int? EmployeeID { get; set; }
        public Employee? Employee { get; set; } 


    }
}
