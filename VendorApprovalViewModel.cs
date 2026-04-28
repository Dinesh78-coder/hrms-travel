namespace vendor_approval.Models
{
    public class VendorApprovalViewModel
    {
        public List<travel_request_master> TravelMasters { get; set; }
        public List<travel_vendor_details> VendorDetails { get; set; }
        public List<travel_vendor_master> VendorMasters { get; set; }
        public List<emp_list_active_active> Employees { get; set; }
        public List<travel_request_details> TravelDetails { get; set; }
    }
}
