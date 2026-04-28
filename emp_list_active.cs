using System.ComponentModel.DataAnnotations;

namespace vendor_approval.Models
{
    public class emp_list_active_active
    {

        // public int id { get; set; }
        [Key]
        public int emp_id { get; set; }
        [Required]
        public string name { get; set; }
        public string? gender { get; set; }
        public DateTime? date_of_birth { get; set; }
        public DateTime date_of_joining { get; set; }
        public string designation { get; set; }
        public string department { get; set; }
       // public string sub_department { get; set; }
        public string location { get; set; }
        public DateTime? updated_on { get; set; }

        public bool? shift { get; set; }

        public DateTime? date_of_resignation { get; set; }

        public string? state { get; set; }
        public bool? status { get; set; }
        public string? company_classification { get; set; }
         public string? mail_id { get; set; }
         public string? extn { get; set; }
        public string? mobile_number { get; set; }
        public string encryp_emp_id  { get; set; }
    }
    //  public DateTime created_on { get; set; }
    // public string channel { get; set; }
    // public string cluster { get; set; }
    // public string work_location { get; set; }
    // public string payroll_location { get; set; }

}
