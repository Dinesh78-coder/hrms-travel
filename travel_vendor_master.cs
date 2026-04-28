using System.ComponentModel.DataAnnotations;

namespace vendor_approval.Models
{
    public class travel_vendor_master
    {
        [Key]
        public int travel_vendor_id { get; set; }
        [Required]
       // public decimal vendor1 {  get; set; }
        //public decimal vendor2 { get; set; }    
        public string vendor_name { get; set; }
        public string vendor_details { get; set; }
        public bool status {  get; set; }
        public DateTime created_on {  get; set; }
      //  public travel_vendor_master travel_Vendor_Master {  get; set; }
    

    }
}
