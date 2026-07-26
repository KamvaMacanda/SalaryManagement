using System.ComponentModel.DataAnnotations;

namespace SalaryManagement.Models
{
    public class AuditLog
    {


        // Capture the people login and records thier actions  
        //Aufit log visble to manager 

        [Key]
        public int AuditLogId { get; set; }

        public string Action { get; set; } 
       

        public string EntityName { get; set; } 

        public int RecordID { get; set; } 

        public string Description { get; set; } 

        public string PerformedBy { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime ActionDate { get; set; }
    }
}
