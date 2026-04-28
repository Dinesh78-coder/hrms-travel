using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vendor_approval.Application_db_context;
using vendor_approval.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting.Internal;
using System.Diagnostics.Metrics;

namespace vendor_approval.Controllers
{
    public class VendorController : Controller
    {
        private readonly Applicationdbcontext _Dbcontext;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public VendorController(Applicationdbcontext applicationDbContext, IWebHostEnvironment hostingEnvironment)
        {
            _Dbcontext = applicationDbContext;
            _hostingEnvironment = hostingEnvironment;
        }


        // FIRST PROJECT
        [HttpGet]
        public async Task<IActionResult> Index(string travel_request_detail_id, string emp)
        
        
        {
            var travelMaster = await _Dbcontext.travel_request_master.ToListAsync();
            var vendorDetails = await _Dbcontext.travel_vendor_details.ToListAsync();
            var vendorMaster = await _Dbcontext.travel_vendor_master.ToListAsync();
            var employeeList = await _Dbcontext.emp_list_active.ToListAsync();
            var travelDetails = await _Dbcontext.travel_request_details.ToListAsync();

            var query = travelMaster.Where(x => x.emp_id == 2887);

            emp = "2887";

            if (string.IsNullOrEmpty(emp) || emp != "2887")
            {
                return Redirect("http://hrms.sunnetwork.in/Home?travel=0");
            }
            if (emp == "2887")
            {
                var groupedDetails = from detail in vendorDetails
                                     join master in travelMaster on detail.travel_request_id equals master.travel_request_id
                                     // join master in travelmaster on detail.travel_vendor_id equals master.travel_vendor_id
                                     join emp_list_active in employeeList on master.emp_id equals emp_list_active.emp_id
                                     join requestdetail in travelDetails on detail.travel_request_detail_id equals requestdetail.travel_request_detail_id
                                     orderby master.travel_request_id descending
                                     group new { detail, emp_list_active,master,requestdetail } by new 
                                     {
                                         detail.travel_request_detail_id,
                                         master.travel_request_id,
                                         master.emp_id,
                                         emp_list_active.name,
                                         emp_list_active.designation,
                                         emp_list_active.department,
                                        
                                         // 
                                         requestdetail.travel_starting_location,
                                         requestdetail.travel_ending_location,
                                        
                                         requestdetail.travel_preferred_start_time,
                                         requestdetail.travel_preferred_end_time,
                                         //TravelPreferredStartTime = requestdetails.Where(x => x.travel_request_id == master.travel_request_id)
                                         //                         .OrderBy(x => x.travel_start_date)
                                         //                         .FirstOrDefault()?.travel_preferred_start_time,
                                         //// Get last travel request detail for ending location and time
                                         //TravelPreferredEndTime = requestdetails.Where(x => x.travel_request_id == master.travel_request_id)
                                         //                       .OrderByDescending(x => x.travel_start_date)
                                         //                       .FirstOrDefault()?.travel_preferred_end_time,
                                         //TravelEndingLocation = requestdetail.Where(x => x.travel_request_detail_id == demo.travel_request_detail_id)
                                         //                      .OrderByDescending(x => x.travel_start_date)
                                         //                      .FirstOrDefault()?.travel_starting_location + " » " +
                                         //                      requestdetail.Where(x => x.travel_request_detail_id == demo.travel_request_detail_id)
                                         //                      .OrderByDescending(x => x.travel_start_date)
                                         //                      .FirstOrDefault()?.travel_ending_location,

                                         //TravelStartingLocation = requestdetail.Where(x => x.travel_request_detail_id == demo.travel_request_detail_id)
                                         //                      .OrderBy(x => x.travel_start_date)
                                         //                      .FirstOrDefault()?.travel_starting_location + " » " +
                                         //                      requestdetail.Where(x => x.travel_request_detail_id == demo.travel_request_detail_id)
                                         //                      .OrderBy(x => x.travel_start_date)
                                         //                      .FirstOrDefault()?.travel_ending_location,

                                         requestdetail.travel_start_date,
                                         // requestdetail.travel_preferred_start_time,
                                         // requestdetail.travel_preferred_end_time,
                                         // requestdetail.travel_starting_location,
                                         // requestdetail.travel_ending_location,
                                        
                                         master.vendor_approval,
                                    
                                        

                                     } into grouped

                                     select new Combinedviewmodel
                                     {
                                         travel_request_detail_id = grouped.Key.travel_request_detail_id,
                                         emp_id = grouped.Key.emp_id,
                                         Name = grouped.Key.name,
                                         Designation = grouped.Key.designation,
                                         Department = grouped.Key.department,
                                         //sub_department = grouped.Key.sub_department,
                                         Date_of_travel = (TimeOnly)grouped.Key.travel_preferred_start_time,
                                    
                                         Date_of_retuen = (TimeOnly)grouped.Key.travel_preferred_end_time,
                                         Arrival = grouped.Key.travel_starting_location,
                                         Departure = grouped.Key.travel_ending_location,
                                         vendor_approval = (bool)grouped.Key.vendor_approval,
                                         // travel_vendor_id = (int)grouped.FirstOrDefault().detail.travel_vendor_id,
                                         Vendor1Amount = (decimal)(grouped.ElementAtOrDefault(0)?.detail.amount_quoted),
                                         Vendor2Amount = (decimal)(grouped.ElementAtOrDefault(1)?.detail.amount_quoted),
                                         Vendor3Amount = (decimal)(grouped.ElementAtOrDefault(2)?.detail.amount_quoted),
                                         Travel_date = (DateTime)grouped.Key.travel_start_date,
                                         Radiorecommend1= ((bool)(grouped.ElementAtOrDefault(0)?.detail.travel_recommendation)),
                                         Radiorecommend2 = ((bool)(grouped.ElementAtOrDefault(1)?.detail.travel_recommendation)),
                                         Radiorecommend3 = ((bool)(grouped.ElementAtOrDefault(2)?.detail.travel_recommendation)),

                                     };

                var filteredDetails = groupedDetails.Where((vm => vm.Vendor1Amount == 0 && vm.Vendor2Amount == 0 && vm.Vendor3Amount == 0 && vm.vendor_approval==false)).ToList();
            //    var filteredDetails = groupedDetails.Where((vm => vm.Vendor1Amount == 0 && vm.Vendor2Amount == 0 && vm.Vendor3Amount == 0 && vm.vendor_approval == false)).ToList();



                if (filteredDetails.Count == 0)
                {
                    return Redirect("http://hrms.sunnetwork.in/Home?travel=0");
                }

                if (filteredDetails.Count >= 1)
                {
                    return View(filteredDetails.ToList());
                }
               // return View(groupedDetails.ToList());
            }
            return Redirect("http://hrms.sunnetwork.in/Home?travel=0");
        }
        //[HttpPost]
        //public async Task<IActionResult> Index(string travel_request_detail_id, List<Combinedviewmodel> model, string selectedVendor )
        //{
        //    var travelDemo = await _Dbcontext.travel_request_master.ToListAsync();
        //    var travelDetails = await _Dbcontext.travel_vendor_details.ToListAsync();
        //    var travelmaster = await _Dbcontext.travel_vendor_master.ToListAsync();
        //    int emp = 2887;
        //    DateTime today= DateTime.Now;
        //    var travelDemoRecord = await _Dbcontext.travel_request_details
        //        .FirstOrDefaultAsync(d => d.travel_request_detail_id == travel_request_detail_id);

        //    if (travelDemoRecord != null)
        //    {
        //        var vendorDetailsRecords = await _Dbcontext.travel_vendor_details
        //            .Where(x => x.travel_request_detail_id == travelDemoRecord.travel_request_detail_id)
        //            .OrderBy(x => x.travel_vendor_id)
        //            .ToListAsync();

        //        //if (model != null && model.Count > 0)
        //        //{
        //        //    var item = model[0];
        //            foreach (var item in model)
        //            {

        //                if (vendorDetailsRecords.Count >= 2)
        //                {

        //                    var vendor1Record = vendorDetailsRecords.ElementAtOrDefault(0);
        //                    if (vendor1Record != null && vendor1Record.amount_quoted == 0)
        //                    {
        //                        vendor1Record.amount_quoted = (float)item.Vendor1Amount;
        //                        vendor1Record.remarks = $"{item.Vendor1FlightName}{Environment.NewLine}   {item.Vendor1StartTime}{Environment.NewLine}   {item.Vendor1recomend}{Environment.NewLine} ".Trim();
        //                        vendor1Record.updated_by = emp;       // Set the approver/emp who updated the record
        //                        vendor1Record.updated_on = today;     // Set the current date and time

        //                        if (selectedVendor == 1.ToString())
        //                        {
        //                            vendor1Record.travel_recommendation = true;


        //                        }

        //                        //vendor1Record.vendorimage1 = await SaveFile(item.Vendor1Fileimg); // Save file and get the path

        //                        _Dbcontext.travel_vendor_details.Update(vendor1Record);

        //                    }

        //                    var vendor2Record = vendorDetailsRecords.ElementAtOrDefault(1);
        //                    if (vendor2Record != null && vendor2Record.amount_quoted == 0)
        //                    {
        //                        vendor2Record.amount_quoted = (float)item.Vendor2Amount;
        //                        vendor2Record.remarks = $"{item.Vendor2FlightName}{Environment.NewLine}  {item.Vendor2StartTime}{Environment.NewLine}  {item.Vendor2recomend}{Environment.NewLine}".Trim();
        //                        vendor2Record.updated_by = emp;       // Set the approver/emp who updated the record
        //                        vendor2Record.updated_on = today;     // Set the current date and time
        //                        if (selectedVendor == 2.ToString())
        //                        {
        //                            vendor2Record.travel_recommendation = true;


        //                        }
        //                        _Dbcontext.travel_vendor_details.Update(vendor2Record);

        //                    }

        //                    var vendor3Record = vendorDetailsRecords.ElementAtOrDefault(2); // Handle Vendor 3
        //                    if (vendor3Record != null && vendor3Record.amount_quoted == 0)
        //                    {
        //                        vendor3Record.amount_quoted = (float)item.Vendor3Amount;
        //                        vendor3Record.remarks = $"{item.Vendor3FlightName}{Environment.NewLine}  {item.Vendor3StartTime}{Environment.NewLine} {item.Vendor3recomend}{Environment.NewLine}".Trim();
        //                        vendor3Record.updated_by = emp;       // Set the approver/emp who updated the record
        //                        vendor3Record.updated_on = today;     // Set the current date and time


        //                        if (selectedVendor == 3.ToString())
        //                        {
        //                            vendor3Record.travel_recommendation = true;
        //                        }

        //                        // vendor3Record.vendorimage3 = await SaveFile(item.Vendor3Fileimg); // Save file and get the path
        //                        _Dbcontext.travel_vendor_details.Update(vendor3Record);
        //                    }
        //                    // var vendor = vendorDetailsRecords.Any(x => x.amount_quoted == 0);

        //                    //if (vendor == true)
        //                    //{
        //                    //    continue;

        //                    //}

        //                    await _Dbcontext.SaveChangesAsync();
        //                }
        //            //}

        //        }
        //    }

        //    return RedirectToAction("Index");
        //}

        //private string ParseToHtml(string vendor1FlightName, string vendor1StartTime, string vendor1recomend)
        //{
        //    throw new NotImplementedException();
        //}

        [HttpPost]
        public async Task<IActionResult> Index(string travel_request_detail_id, List<Combinedviewmodel> model, string selectedVendor)
        {
            //var travelDemo = await _Dbcontext.travel_request_master.ToListAsync();
            //var travelDetails = await _Dbcontext.travel_vendor_details.ToListAsync();
            //var travelmaster = await _Dbcontext.travel_vendor_master.ToListAsync();
            int emp = 2887;
            DateTime today = DateTime.Now;
            var travelDemoRecord = await _Dbcontext.travel_request_details
                .FirstOrDefaultAsync(d => d.travel_request_detail_id == travel_request_detail_id);

            if (travelDemoRecord == null)
            {
                return RedirectToAction("Index");
            }
            var vendorDetailsRecords = await _Dbcontext.travel_vendor_details
                .Where(x => x.travel_request_detail_id == travelDemoRecord.travel_request_detail_id)
                .OrderBy(x => x.travel_vendor_id)
                .ToListAsync();

           
            foreach (var item in model)
            {

                if (vendorDetailsRecords.Count >= 2)
                {

                    var vendor1Record = vendorDetailsRecords.ElementAtOrDefault(0);
                    if (vendor1Record != null && vendor1Record.amount_quoted == 0)
                    {
                        vendor1Record.amount_quoted = (float)item.Vendor1Amount;
                        vendor1Record.remarks = $"{item.Vendor1FlightName}{Environment.NewLine}   {item.Vendor1StartTime}{Environment.NewLine}   {item.Vendor1recomend}{Environment.NewLine} ".Trim();
                        vendor1Record.updated_by = emp;       // Set the approver/emp who updated the record
                        vendor1Record.updated_on = today;     // Set the current date and time

                        if (selectedVendor == 1.ToString())
                        {
                            vendor1Record.travel_recommendation = true;


                        }

                        //vendor1Record.vendorimage1 = await SaveFile(item.Vendor1Fileimg); // Save file and get the path

                        _Dbcontext.travel_vendor_details.Update(vendor1Record);

                    }

                    var vendor2Record = vendorDetailsRecords.ElementAtOrDefault(1);
                    if (vendor2Record != null && vendor2Record.amount_quoted == 0)
                    {
                        vendor2Record.amount_quoted = (float)item.Vendor2Amount;
                        vendor2Record.remarks = $"{item.Vendor2FlightName}{Environment.NewLine}  {item.Vendor2StartTime}{Environment.NewLine}  {item.Vendor2recomend}{Environment.NewLine}".Trim();
                        vendor2Record.updated_by = emp;       // Set the approver/emp who updated the record
                        vendor2Record.updated_on = today;     // Set the current date and time
                        if (selectedVendor == 2.ToString())
                        {
                            vendor2Record.travel_recommendation = true;


                        }
                        _Dbcontext.travel_vendor_details.Update(vendor2Record);

                    }

                    var vendor3Record = vendorDetailsRecords.ElementAtOrDefault(2); // Handle Vendor 3
                    if (vendor3Record != null && vendor3Record.amount_quoted == 0)
                    {
                        vendor3Record.amount_quoted = (float)item.Vendor3Amount;
                        vendor3Record.remarks = $"{item.Vendor3FlightName}{Environment.NewLine}  {item.Vendor3StartTime}{Environment.NewLine} {item.Vendor3recomend}{Environment.NewLine}".Trim();
                        vendor3Record.updated_by = emp;       // Set the approver/emp who updated the record
                        vendor3Record.updated_on = today;     // Set the current date and time


                        if (selectedVendor == 3.ToString())
                        {
                            vendor3Record.travel_recommendation = true;
                        }

                        // vendor3Record.vendorimage3 = await SaveFile(item.Vendor3Fileimg); // Save file and get the path
                        _Dbcontext.travel_vendor_details.Update(vendor3Record);
                    }
                    // var vendor = vendorDetailsRecords.Any(x => x.amount_quoted == 0);

                    //if (vendor == true)
                    //{
                    //    continue;

                    //}

                    await _Dbcontext.SaveChangesAsync();
                }
                //}

            }

            return RedirectToAction("Index");
        }

        private string ParseToHtml(string vendor1FlightName, string vendor1StartTime, string vendor1recomend)
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string travel_request_detail_id)
        {
            {

                //var travel = await _Dbcontext.travel_request_master.FirstAsync();
                //var detail = await _Dbcontext.travel_vendor_details.FirstAsync();
                //var master = await _Dbcontext.travel_vendor_master.FirstAsync();

                var vendorMasterRecord = await _Dbcontext.travel_vendor_details
                    .FirstOrDefaultAsync(v => v.travel_request_detail_id == travel_request_detail_id.ToString());

                if (vendorMasterRecord != null)
                {

                    var vendorDetailsRecords = await _Dbcontext.travel_vendor_details
                        .Where(x => x.travel_request_id == vendorMasterRecord.travel_request_id && x.travel_request_detail_id == travel_request_detail_id)
                          .OrderBy(x => x.travel_vendor_id)
                        .ToListAsync();


                    if (vendorDetailsRecords.Any())
                    {
                        foreach (var vendorDetail in vendorDetailsRecords)
                        {

                            var vendorMasterRecds = await _Dbcontext.travel_request_master
                                                    .FirstOrDefaultAsync(v => v.travel_request_id == vendorMasterRecord.travel_request_id);

                            vendorMasterRecds.vendor_approval = true;


                        }
                    }
                    _Dbcontext.travel_vendor_details.UpdateRange(vendorDetailsRecords);
                    await _Dbcontext.SaveChangesAsync();
                }

                return Json(new { success = false });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Reset(int travel, string emp)
        {
            var travelMaster = await _Dbcontext.travel_request_master.ToListAsync();
            var vendorDetails = await _Dbcontext.travel_vendor_details.ToListAsync();
            var vendorMaster = await _Dbcontext.travel_vendor_master.ToListAsync();
            var employeeList = await _Dbcontext.emp_list_active.ToListAsync();
            var travelDetails = await _Dbcontext.travel_request_details.ToListAsync();
            DateTime today= DateTime.Now;
            DateTime yesterday = today.AddDays(-2);

            var query = travelMaster.Where(x => x.emp_id == 4285);
            emp = "4285";
            if (string.IsNullOrEmpty(emp) || emp != "4285")
            {
                return Redirect("  http://hrms.sunnetwork.in/Home?travel=0");
            }
            if (emp == "4285")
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
                                         // detail.updated_on,
                                         TravelStartDate = requestdetail.travel_start_date,
                                         //  updated_on = detail.updated_on,
                                         TravelPreferredStartTime = requestdetail.travel_preferred_start_time,

                                         TravelPreferredEndTime = requestdetail.travel_preferred_end_time,
                                         TravelEndingLocation = requestdetail.travel_ending_location,
                                         TravelStartingLocation = requestdetail.travel_starting_location,




                                         // demo.vendor_approval,
                                         //detail.approval_status,

                                     } into grouped

                                     select new Combinedviewmodel
                                     {
                                         travel_request_detail_id = grouped.Key.travel_request_detail_id,

                                         travel_request_id = grouped.Key.travel_request_id,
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

                                         // Getting details for each vendor+
                                         Vendor1Amount = (decimal)(grouped.ElementAtOrDefault(0)?.detail.amount_quoted),
                                         Vendor2Amount = (decimal)(grouped.ElementAtOrDefault(1)?.detail.amount_quoted),
                                         Vendor3Amount = (decimal)(grouped.ElementAtOrDefault(2)?.detail.amount_quoted),


                                         Vendor1FlightName = grouped.ElementAtOrDefault(0)?.detail.remarks,
                                         Vendor2FlightName = grouped.ElementAtOrDefault(1)?.detail.remarks,
                                         Vendor3FlightName = grouped.ElementAtOrDefault(2)?.detail.remarks,

                                         // Setting which vendor has the approval status as 1 (checked)
                                         approval_status1 = grouped.ElementAtOrDefault(0)?.detail.approval_status == true,
                                         approval_status2 = grouped.ElementAtOrDefault(1)?.detail.approval_status == true,
                                         approval_status3 = grouped.ElementAtOrDefault(2)?.detail.approval_status == true,

                                         Vendor1Status = grouped.ElementAtOrDefault(0)?.detail.approval_status == true,
                                         Vendor2Status = grouped.ElementAtOrDefault(1)?.detail.approval_status == true,
                                         Vendor3Status = grouped.ElementAtOrDefault(2)?.detail.approval_status == true,

                                         Vendor1recomend = grouped.ElementAtOrDefault(0)?.detail.remarks,
                                         Vendor2recomend = grouped.ElementAtOrDefault(1)?.detail.remarks,
                                         Vendor3recomend = grouped.ElementAtOrDefault(2)?.detail.remarks,

                                         Radiorecommend1 = ((bool)(grouped.ElementAtOrDefault(0)?.detail.travel_recommendation)),
                                         Radiorecommend2 = ((bool)(grouped.ElementAtOrDefault(1)?.detail.travel_recommendation)),
                                         Radiorecommend3 = ((bool)(grouped.ElementAtOrDefault(2)?.detail.travel_recommendation)),
                                         Travel_date = (DateTime)grouped.Key.TravelStartDate,

                                         LastUpdatedon1 = grouped.ElementAtOrDefault(0)?.detail.updated_on ?? DateTime.MinValue,
                                         LastUpdatedon2 = grouped.ElementAtOrDefault(1)?.detail.updated_on ?? DateTime.MinValue,
                                         LastUpdatedon3 = grouped.ElementAtOrDefault(2)?.detail.updated_on ?? DateTime.MinValue,

                                         lastupatedempid1 = grouped.ElementAtOrDefault(0)?.detail.updated_by ?? 0,
                                         lastupatedempid2 = grouped.ElementAtOrDefault(1)?.detail.updated_by ?? 0,
                                         lastupatedempid3 = grouped.ElementAtOrDefault(2)?.detail.updated_by ?? 0,
                                     };
               
                var filteredDetails = groupedDetails.Where(vm => (vm.Vendor2Amount > 0 || vm.Vendor1Amount > 0 || vm.Vendor3Amount > 0) && vm.Travel_date>=yesterday);


                //if (filteredDetails.Count() == 0)
                //{

                //    return Redirect("http://hrms.sunnetwork.in/Home?travel=0");

                //}
                //if (filteredDetails.Count() >= 1)
                //{
                //    return View(filteredDetails.ToList());
                //}

                return View(groupedDetails.ToList());
            }

            return Redirect("http://hrms.sunnetwork.in/Home?travel=0");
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
                
                vendorDetail.amount_quoted = 0;
                vendorDetail.status = false;
                vendorDetail.approval_status = false;
                vendorDetail.remarks = null;
                vendorDetail.approval_acknowledgement = false;
                vendorDetail.travel_recommendation = false;

              
            }
            if (vendorDetailsRecords.Any())
            {
                foreach (var vendorDetail in vendorDetailsRecords)
                {

                    var vendorMasterRecords = await _Dbcontext.travel_request_master
                                             .FirstOrDefaultAsync(v => v.travel_request_id == vendorMasterRecord.travel_request_id);

                    vendorMasterRecords.vendor_approval = false;
                    vendorDetail.status = false;
                 

                }
            }
            _Dbcontext.travel_vendor_details.UpdateRange(vendorDetailsRecords);
            await _Dbcontext.SaveChangesAsync();
            return RedirectToAction("Index");
        }




    }
}






















