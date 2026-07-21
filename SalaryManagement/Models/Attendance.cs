using System.ComponentModel.DataAnnotations;

namespace SalaryManagement.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        [DataType(DataType.Date)]
        public DateTime AttendanceDate { get; set; }

        public bool status { get; set; }

        //FK for employees 

        [Display(Name = "Employee")]

        public int? EmployeeID { get; set; }
        public Employee? Employee { get; set; }

    }
}
