using System.ComponentModel.DataAnnotations;

namespace SalaryManagement.Models
{
    public class LeaveRequest
    {
        [Key]
        public int LeaveRequestID { get; set; }
         
        public string LeaveType { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public int StartDate { get; set; } 
         

        public string Reason { get; set; } 

        //Appoved, pending , denied 
        public string Status { get; set; }


        [Display(Name = "Employee")]
        public int ? EmployeeID { get; set; } 
        public Employee ? Employee { get; set; }
    }
}
