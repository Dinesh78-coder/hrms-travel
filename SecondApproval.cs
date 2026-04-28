using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vendor_approval.Application_db_context;
using vendor_approval.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Azure;

namespace vendor_approval.Controllers
{
    public class SecondApprovalController : Controller
    {
        private readonly Applicationdbcontext _Dbcontext;

        public SecondApprovalController(Applicationdbcontext applicationDbContext)
        {
            this._Dbcontext = applicationDbContext;
        }
        [HttpGet]
        public async Task<IActionResult> Index(int travel, string emp)
        {
            var travelMaster = await _Dbcontext.travel_request_master.ToListAsync();
            var vendorDetails = await _Dbcontext.travel_vendor_details.ToListAsync();
            var vendorMaster = await _Dbcontext.travel_vendor_master.ToListAsync();
            var employeeList = await _Dbcontext.emp_list_active.ToListAsync();
            var travelDetails = await _Dbcontext.travel_request_details.ToListAsync();

            var query = travelMaster.Where(x => x.emp_id == 901767);
            emp = "901767";
            if (string.IsNullOrEmpty(emp) || emp != "901767")
            {
                return Redirect("http://hrms.sunnetwork.in/Home?travel=0"); 
            }
            if (emp == "901767")
            {
                var groupedDetails = from detail in vendorDetails
                                     join master in travelMaster on detail.travel_request_id equals master.travel_request_id
                                     // join master in travelmaster on detail.travel_vendor_id equals master.travel_vendor_id
                                     join emp_list_active in employeeList on master.emp_id equals emp_list_active.emp_id
                                     join requestdetail in travelDetails on detail.travel_request_detail_id equals requestdetail.travel_request_detail_id
                                     orderby master.travel_request_id descending
                                     group new { detail, emp_list_active, master, requestdetail } by new
                                     {
                                         detail.travel_request_detail_id,
                                      
                                         master.travel_request_id,
                                         master.emp_id,
                                         emp_list_active.name,
                                         emp_list_active.designation,
                                         emp_list_active.department,
                                         detail.status,
                                         TravelStartDate = requestdetail.travel_start_date,
                                         TravelPreferredStartTime = requestdetail.travel_preferred_start_time,
                                        
                                         TravelPreferredEndTime = requestdetail.travel_preferred_end_time,
                                         TravelEndingLocation = requestdetail.travel_ending_location,
                                         TravelStartingLocation = requestdetail.travel_starting_location,
                                           // updatedon = detail.updated_on

                                         // demo.vendor_approval,
                                         //detail.approval_status,

                                     } into grouped

                                     select new Combinedviewmodel
                                     {
                                         travel_request_detail_id = grouped.Key.travel_request_detail_id,
                                         emp_id = grouped.Key.emp_id,
                                         Name = grouped.Key.name,
                                         Designation = grouped.Key.designation,
                                         Department = grouped.Key.department,
                                      
                                         //  vendor_approval = (bool)grouped.Key.vendor_approval,
                                         status = (bool)grouped.Key.status,
                                         Date_of_travel = (TimeOnly)grouped.Key.TravelPreferredStartTime,
                                         Date_of_retuen = (TimeOnly)grouped.Key.TravelPreferredEndTime,
                                         Arrival = grouped.Key.TravelStartingLocation,
                                         Departure = grouped.Key.TravelEndingLocation,
                                         // Getting details for each vendor
                                         Vendor1Amount = (decimal)(grouped.ElementAtOrDefault(0)?.detail.amount_quoted),
                                         Vendor2Amount = (decimal)(grouped.ElementAtOrDefault(1)?.detail.amount_quoted),
                                         Vendor3Amount = (decimal)(grouped.ElementAtOrDefault(2)?.detail.amount_quoted),

                                         Vendor1FlightName = grouped.ElementAtOrDefault(0)?.detail.remarks,
                                         Vendor2FlightName = grouped.ElementAtOrDefault(1)?.detail.remarks,
                                         Vendor3FlightName = grouped.ElementAtOrDefault(2)?.detail.remarks,

                                         Vendor1Status = grouped.ElementAtOrDefault(0)?.detail.approval_status == true,
                                         Vendor2Status = grouped.ElementAtOrDefault(1)?.detail.approval_status == true,
                                         Vendor3Status = grouped.ElementAtOrDefault(2)?.detail.approval_status == true,

                                         LastUpdatedon1 = grouped.ElementAtOrDefault(0)?.detail.updated_on ?? DateTime.MinValue,
                                         LastUpdatedon2 = grouped.ElementAtOrDefault(1)?.detail.updated_on ?? DateTime.MinValue,
                                         LastUpdatedon3 = grouped.ElementAtOrDefault(2)?.detail.updated_on ?? DateTime.MinValue,

                                         lastupatedempid1 = grouped.ElementAtOrDefault(0)?.detail.updated_by ?? 0,
                                         lastupatedempid2 = grouped.ElementAtOrDefault(1)?.detail.updated_by ?? 0,
                                         lastupatedempid3 = grouped.ElementAtOrDefault(2)?.detail.updated_by ?? 0,

                                         Travel_date = (DateTime)grouped.Key.TravelStartDate,
                                        // updated_on = grouped.Key.updatedon ?? DateTime.MinValue

                                     };

                var filteredDetails = groupedDetails.Where(vm => (vm.Vendor1Status == true || vm.Vendor2Status == true || vm.Vendor3Status == true) && (vm.status == false) && (vm.vendor_approval == false)).ToList();
                if (filteredDetails.Count() == 0)
                {
                    return Redirect("http://hrms.sunnetwork.in/Home?travel=0");

                }
                if (filteredDetails.Count() >= 1)
                {
                    return View(filteredDetails.ToList());
                }
                //return View(groupedDetails.ToList());
        }

            return Redirect("http://hrms.sunnetwork.in/Home?travel=0");
        }
        [HttpPost]
        public async Task<IActionResult> Index(IEnumerable<Combinedviewmodel> model)
        {
            var travelVendorDetails = await _Dbcontext.travel_vendor_details.ToListAsync();
            var travelVendorMaster = await _Dbcontext.travel_vendor_master.ToListAsync();

            foreach (var item in model)
            {
                var vendorDetailsRecords = travelVendorDetails
                    .Where(x => x.travel_request_detail_id == item.travel_request_detail_id)
                    .OrderBy(x => x.travel_vendor_id)
                    .ToList();

                if (vendorDetailsRecords.Count >= 2)
                {
                    var vendor1Record = vendorDetailsRecords.ElementAtOrDefault(0);
                    var vendor2Record = vendorDetailsRecords.ElementAtOrDefault(1);
                    var vendor3Record = vendorDetailsRecords.ElementAtOrDefault(2);

                    if (vendor1Record != null && vendor1Record.amount_quoted == 0)
                    {
                        var masterRecord = travelVendorMaster
                            .FirstOrDefault(m => m.travel_vendor_id == vendor1Record.travel_vendor_id);

                        if (masterRecord != null && masterRecord.travel_vendor_id == vendor1Record.travel_vendor_id)
                        {
                            vendor1Record.amount_quoted = (float)item.Vendor1Amount;
                            _Dbcontext.travel_vendor_details.Update(vendor1Record);

                            masterRecord.status = true;
                            _Dbcontext.travel_vendor_master.Update(masterRecord);
                        }
                    }

                    if (vendor2Record != null && vendor2Record.amount_quoted == 0)
                    {
                        var masterRecord = travelVendorMaster
                            .FirstOrDefault(m => m.travel_vendor_id == vendor2Record.travel_vendor_id);

                        if (masterRecord != null && masterRecord.travel_vendor_id == vendor2Record.travel_vendor_id)
                        {
                            vendor2Record.amount_quoted = (float)item.Vendor2Amount;
                            _Dbcontext.travel_vendor_details.Update(vendor2Record);

                            masterRecord.status = true;
                            _Dbcontext.travel_vendor_master.Update(masterRecord);
                        }
                    }
                    if (vendor3Record != null && vendor3Record.amount_quoted == 0)
                    {
                        var masterRecord = travelVendorMaster
                            .FirstOrDefault(m => m.travel_vendor_id == vendor3Record.travel_vendor_id);

                        if (masterRecord != null && masterRecord.travel_vendor_id == vendor3Record.travel_vendor_id)
                        {
                            vendor3Record.amount_quoted = (float)item.Vendor3Amount;
                            _Dbcontext.travel_vendor_details.Update(vendor2Record);

                            masterRecord.status = true;
                            _Dbcontext.travel_vendor_master.Update(masterRecord);
                        }
                    }


                }

                await _Dbcontext.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateVendorStatus(int travel_request_detail_id, string selectedVendor)
        {
            try
            {
                //var travel = await _Dbcontext.travel_request_master.FirstAsync();
                //var detail = await _Dbcontext.travel_vendor_details.FirstAsync();
                //var master = await _Dbcontext.travel_vendor_master.FirstAsync();

                var vendorMasterRecord = await _Dbcontext.travel_vendor_details
                    .FirstOrDefaultAsync(v => v.travel_request_detail_id == travel_request_detail_id.ToString());

                if (vendorMasterRecord != null)
                {


                    var vendorMasterRecords = await _Dbcontext.travel_vendor_details.FirstOrDefaultAsync(x => x.travel_request_detail_id == travel_request_detail_id.ToString() && x.travel_vendor_id == Convert.ToInt32(selectedVendor.Replace("Vendor", "")));
                    //vendorMasterRecords.approval_status = true;
                    vendorMasterRecords.approval_acknowledgement = true;
                    /*
                    if (selectedVendor == "Vendor1")
                    {
                        // travel.vendor_approval = true;
                        var vendorMasterRecords = await _Dbcontext.travel_vendor_details.FirstOrDefaultAsync(x => x.travel_vendor_id == 1);
                        vendorMasterRecord.approval_status = true;
                    }
                    if (selectedVendor == "Vendor2")
                    {
                        var vendorMasterRecords = await _Dbcontext.travel_vendor_details.FirstOrDefaultAsync(x => x.travel_vendor_id ==  2);

                        // travel.vendor_approval = true;
                        vendorMasterRecords.approval_status = true;
                    }
                    if (selectedVendor == "Vendor3")
                    {

                        var vendorMasterRecords = await _Dbcontext.travel_vendor_details.FirstOrDefaultAsync(x => x.travel_vendor_id == vendorMasterRecord.travel_vendor_id + 2);

                        // travel.vendor_approval = true;
                        vendorMasterRecords.approval_status = true;
                    }
                    */
                    var vendorDetailsRecords = await _Dbcontext.travel_vendor_details
                        .Where(x => x.travel_request_id == vendorMasterRecord.travel_request_id && x.travel_request_detail_id == vendorMasterRecord.travel_request_detail_id)
                          .OrderBy(x => x.travel_vendor_id)
                        .ToListAsync();

                    foreach (var vendorDetail in vendorDetailsRecords)
                    {
                        if (vendorDetail.travel_request_detail_id == travel_request_detail_id.ToString())
                        {
                            if (selectedVendor == "Vendor1" || selectedVendor == "Vendor2" || selectedVendor == "Vendor3")
                            {
                                vendorDetail.status = true;
                            }
                        }
                    }
                    //if (vendorDetailsRecords.Any())
                    //{
                    //    foreach (var vendorDetail in vendorDetailsRecords)
                    //    {
                    //        if (selectedVendor == "Vendor1" || selectedVendor == "Vendor2" || selectedVendor == "Vendor3")
                    //        {
                    //            var vendorMasterRecds = await _Dbcontext.travel_request_master
                    //                                    .FirstOrDefaultAsync(v => v.travel_request_id == vendorMasterRecord.travel_request_detail_id);
                    //            //var vendorMasterRecords = await _Dbcontext.travel_vendor_details.FirstOrDefaultAsync(x => x.travel_vendor_id == 1);
                    //            vendorMasterRecds.vendor_approval = true;
                    //            //vendorDetail.status = true;
                    //            //break;
                    //        }
                    //    }
                    //}
                    //_Dbcontext.travel_vendor_details.UpdateRange(vendorDetailsRecords);
                    await _Dbcontext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeclineVendor(int travel_request_detail_id)
        {
            //var travel = await _Dbcontext.travel_request_master.FirstAsync();
            //var detail = await _Dbcontext.travel_vendor_details.FirstAsync();
            //var master = await _Dbcontext.travel_vendor_master.FirstAsync();

            var vendorMasterRecord = await _Dbcontext.travel_vendor_details
                .FirstOrDefaultAsync(v => v.travel_request_detail_id == travel_request_detail_id.ToString());


            var vendorDetailsRecords = await _Dbcontext.travel_vendor_details
                .Where(x => x.travel_request_detail_id == vendorMasterRecord.travel_request_detail_id)
                  .OrderBy(x => x.travel_vendor_id)
                .ToListAsync();

            foreach (var vendorDetail in vendorDetailsRecords)
            {
                //if (vendorDetail.travel_vendor_id == travel_vendor_id)
                //{
                vendorDetail.amount_quoted = 0;
                vendorDetail.status = false;
                vendorDetail.approval_status = false;
                vendorDetail.remarks = null;
                vendorDetail.approval_acknowledgement = false;
                vendorDetail.travel_recommendation = false;

                //}
            }
        
            _Dbcontext.travel_vendor_details.UpdateRange(vendorDetailsRecords);
            await _Dbcontext.SaveChangesAsync();
            return RedirectToAction("Index");
        }






    }
}
