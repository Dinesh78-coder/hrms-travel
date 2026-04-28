using vendor_approval.Models;
namespace vendor_approval.Models
{
    public class VendorReportViewModel
    {
        public IEnumerable<travel_request_master> TravelDemos { get; set; }
        public IEnumerable<travel_vendor_details> TravelVendorDetails { get; set; }
        public IEnumerable<travel_vendor_master> TravelVendorMasters { get; set; }
    }

}
