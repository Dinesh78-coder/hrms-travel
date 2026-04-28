using System.ComponentModel.DataAnnotations;
using vendor_Approval.Models;

namespace vendor_approval.Models
{
    public class Combinedviewmodel
    {
        [Key]
        public int travel_vendor_id { get; set; }

        
        [Required]
        public string? travel_request_id { get; set; }
        public int travel_vendor_detail_id { get; set; }
        public string travel_request_detail_id { get; set; }
  
        public float amount_quoted { get; set; }
        public bool? status { get; set; }
        public int created_by { get; set; }
        public DateTime created_on { get; set; }
        public int updated_by { get; set; }
        public DateTime updated_on { get; set; }
     //   public int travel_vendor_id { get; set; }
        public string vendor_name { get; set; }
        public string vendor_details { get; set; }
        // public int status { get; set; }
        //  public DateTime created_on { get; set; }
        public string travel_request_detail_id2 { get; set; } // Second travel request ID
        public float amount_quoted2 { get; set; }
        public int Id { get; set; }

        public int emp_id { get; set; }
      //  public string travel_request_detail_id { get; set; }

        public DateTime travel_request_date { get; set; }
        public string travel_reason_id { get; set; }
        public string travel_contact_number { get; set; }
        public string travel_description { get; set; }
        public int travel_request_type { get; set; }

        public DateTime reporting1 { get; set; }
        public DateTime reporting2 { get; set; }
        public DateTime reporting3 { get; set; }

       // public DateTime updated_on { get; set; }
       // public DateTime created_on { get; set; }
        public DateTime initiator_level { get; set; }
        public int initiator_type { get; set; }
        public string initiator_id { get; set; }
        public string travel_advance { get; set; }
        public int travel_advance_status { get; set; }

        public string travel_payment { get; set; }
        public string currency_type { get; set; }
        public string travel_advance_reason { get; set; }
        public int Requisition_id { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public string Mobile_Number { get; set; }
        public string Extension { get; set; }
        public string Email_id { get; set; }
        public TimeOnly Date_of_travel { get; set; }
        public TimeOnly Date_of_retuen { get; set; }
        public string Tour_advance { get; set; }
        public string Mode_of_pay { get; set; }
        public string travel_mode { get; set; }
        public string Tour_description { get; set; }
        public bool approval_status { get; set; }
        public int vendor_priority { get; set; }
        public string Mode_of_Travel { get; set; }
        public string Departure { get; set; }
        public string Arrival { get; set; }
        public DateTime Travel_date { get; set; }
        public DateTime End_date { get; set; }
        public TimeOnly Start_time { get; set; }
        public TimeOnly end_time { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
        public bool IsApproved { get; internal set; }
        public string approved_by { get; set; }
      
        public string approval_level { get; set; }
        public string tour_adv { get; set; }
        public string activities { get; set; }
        public string sub_department { get; set; }
        public decimal? Vendor1Amount { get; set; }
        public decimal? Vendor2Amount { get; set; }
        public decimal? Vendor3Amount { get; set; }
        public bool vendor_approval { get; set; }
        public IEnumerable<travel_vendor_details> travel_Vendor_Details { get; set; }
        public string Vendor1FlightName { get; set; }
        public string Vendor2FlightName { get; set; }
        public string Vendor3FlightName { get; set; }
        public string Vendor1StartTime {  get; set; }
        public string Vendor2StartTime { get;set; }
        public string Vendor3StartTime { get;set;}
        public string Vendor1recomend { get; set; }
        public string Vendor2recomend { get; set; }
        public string Vendor3recomend { get; set; }
        public string remarks { get; set; }
        public bool Vendor1Status { get;  set; }
        public bool Vendor2Status { get;  set; }
        public bool Vendor3Status { get;  set; }
        public bool approval_acknowledgement { get; set; }
        public bool approval_status1 { get; set; }
        public bool approval_status2 { get; set; }
        public bool approval_status3 { get; set; }
        public string recommendation { get; set; }
        public bool Radiorecommend1 { get; set; }
        public bool Radiorecommend2 { get; set; }
        public bool Radiorecommend3 { get; set; }
        public decimal finalAmount1 { get; set; }
        public decimal finalAmount2 { get; set; }
        public decimal finalAmount3 { get; set; }
        public bool recommend {  get; set; }
        public decimal? FirstLevelrecommendAmount { get; set; }
        public decimal? SecondLevelrecommendAmount { get; set; }
        public decimal? thirdLevelrecommendAmount { get; set; }
        public decimal? FirstLevelApprovalAmount {  get; set; }
        public decimal? SecondLevelApprovalAmount { get;set; }
        public decimal? thirdLevelApprovalAmount { get; set; }
        public decimal? Amount1 {  get; set; }
        public decimal? Amount2 { get; set; }
        public decimal? Amount3 { get; set; }
        public bool report1Amount { get; set; }
        public bool report2Amount { get; set; }
        public bool report3Amount { get; set; }
        public float TotalAmount { get; set; }
        public DateTime? LastUpdatedon1 { get; set; }
        public DateTime? LastUpdatedon2 { get; set; }
        public DateTime? LastUpdatedon3 { get; set; }
        public int lastupatedempid1 {  get; set; }
        public int lastupatedempid2 { get; set; }
        public int lastupatedempid3 { get; set; }
        public List<DetailViewModel> TravelDetails { get; set; }
        public int NumberOfTrips { get; set; }
        //  public IFormFile Vendor1Fileimg { get; set; }  
        // public IFormFile Vendor2Fileimg { get; set; }  
        // public IFormFile Vendor3Fileimg { get; set; }  



    }
}
