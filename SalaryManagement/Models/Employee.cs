using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace SalaryManagement.Models
{
    public class Employee
    {
        [Key] 
        public int EmployeeID { get; set; }

  

        public string Name { get; set; } 
       
        public string LastName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [DataType(DataType.Date)]
        public string HireDate { get; set; }

        [Required , StringLength(10)]
        public int AccountNumber { get; set; } 

        [Required , StringLength(10)]
        public int TaxNumber { get; set; }
         
        public bool isActive { get; set; }


        // FKs 

        [Display(Name = "Department")]
        public int? DepartmentID { get; set; }
        public Department? Department { get; set; }

        [Display(Name = "Position")]
        public int? PositionID { get; set; }
        public Position? Position { get; set; }


        //lists 
        public ICollection<Attendance> Attendances { get; set; }

        public ICollection<LeaveRequest> LeaveRequests { get; set; }
        public ICollection<Payroll> Payrolls { get; set; }
        public ICollection<Benefit> Benefits { get; set; }
        public ICollection<AuditLog> AuditLogs { get; set; } 

        public ICollection<Salary> SalarySlips { get; set; } 
        public ICollection<Deductions> Deductions { get; set; }

    }
}
