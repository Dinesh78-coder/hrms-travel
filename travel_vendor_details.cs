using System.ComponentModel.DataAnnotations;

namespace vendor_approval.Models
{
    public class travel_vendor_details
    {
        [Key]
        public int travel_vendor_detail_id { get; set; }
        [Required]
        public string travel_request_id { get; set; }
        public int? travel_vendor_id { get; set; }
        public double? amount_quoted { get; set; }
        public bool? status { get; set; }
        public bool approval_status { get; set; }
        public int? created_by { get; set; }
        public DateTime? created_on { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_on { get; set; }
        public string? remarks { get; set; }
        public bool? approval_acknowledgement { get; set; }
        public string? travel_request_detail_id { get; set; }
        public string? comments { get; set; }
        public bool? travel_recommendation { get; set; }



    }
}
