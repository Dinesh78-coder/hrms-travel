using System.ComponentModel.DataAnnotations;

namespace vendor_approval.Models
{
    public class travel_request_details
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string travel_request_detail_id { get; set; }
        public string? travel_request_id { get; set; }
        public string travel_starting_location { get; set; }
        public string travel_ending_location { get; set; }
        public DateTime travel_start_date { get; set; }
        public TimeOnly travel_preferred_start_time { get; set; }
        public TimeOnly travel_preferred_end_time { get; set; }
        public string? travel_mode { get; set; }
        public bool? attendance_status { get; set; }
     
    }
}
