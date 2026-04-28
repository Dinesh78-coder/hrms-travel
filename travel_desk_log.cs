using System.Security.Principal;

namespace vendor_Approval.Models
{
    public class travel_desk_log
    {

        public int id { get; set; } 
        public string? requisition_id { get; set; }
        public int emp_id { get; set; }
        public DateTime? created_on { get; set; } 
        public byte ?phase {  get; set; }
        public byte ?level { get; set; }

    }
}

