namespace vendor_Approval.Models
{
    public class DetailViewModel
    {
        public int empid { get; set; }
        public string Name { get; set; }
        public string designation    { get; set; }
        public string department { get; set; }
        public string TravelRequestId { get; set; }
        public DateTime TravelRequestDate { get; set; }
        public string TravelDescription { get; set; }
        public string TravelStartingLocation { get; set; }
        public string TravelEndingLocation { get; set; }
        public double? AmountQuoted { get; set; }
        public string? VendorRemarks { get; set; }
    }
}
