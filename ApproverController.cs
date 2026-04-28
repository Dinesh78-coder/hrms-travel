using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Server;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;
using System.Threading.Tasks.Dataflow;
using vendor_approval.Application_db_context;
using vendor_approval.Models;

namespace vendor_approval.Controllers
{
    public class ApproverController : Controller
    {
        private readonly Applicationdbcontext _Dbcontext;

        public ApproverController(Applicationdbcontext applicationDbContext)
        {
            this._Dbcontext = applicationDbContext;
        }
        [HttpGet]
        public async Task<IActionResult> Index(int travel,string emp)
        {
            var travelMaster = await _Dbcontext.travel_request_master.ToListAsync();
            var vendorDetails = await _Dbcontext.travel_vendor_details.ToListAsync();
            var vendorMaster = await _Dbcontext.travel_vendor_master.ToListAsync();
            var employeeList = await _Dbcontext.emp_list_active.ToListAsync();
            var travelDetails = await _Dbcontext.travel_request_details.ToListAsync();

            var query = travelMaster.Where(x => x.emp_id == 4285);
            emp = "4285";
            if (string.IsNullOrEmpty(emp) || emp != "4285")
            {
                return Redirect("http://hrms.sunnetwork.in/Home?travel=0");
            }
            if (emp=="4285")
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

                                         // Getting details for each vendor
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

                var filteredDetails = groupedDetails.Where(vm => vm.vendor_approval == false && (vm.Vendor2Amount > 0 || vm.Vendor1Amount > 0 || vm.Vendor3Amount > 0) && ((vm.approval_status1 == false && vm.approval_status2 == false && vm.approval_status3 == false)));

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


               // var travel = await _Dbcontext.travel_request_master.FirstAsync();
               // var detail = await _Dbcontext.travel_vendor_details.FirstAsync();
               // var master = await _Dbcontext.travel_vendor_master.FirstAsync();

                var vendorMasterRecord = await _Dbcontext.travel_vendor_details
                    .FirstOrDefaultAsync(v => v.travel_request_detail_id == travel_request_detail_id.ToString());

                if (vendorMasterRecord != null)
                {


                    var vendorMasterRecords = await _Dbcontext.travel_vendor_details.FirstOrDefaultAsync(x => x.travel_request_detail_id == travel_request_detail_id.ToString() && x.travel_vendor_id == Convert.ToInt32(selectedVendor.Replace("Vendor", "")));
                    vendorMasterRecords.approval_status = true;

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
                        .Where(x => x.travel_request_detail_id == vendorMasterRecord.travel_request_detail_id)
                          .OrderBy(x => x.travel_vendor_id)
                        .ToListAsync();


                    //if (vendorDetailsRecords.Any())
                    //{
                    //    foreach (var vendorDetail in vendorDetailsRecords)
                    //    {
                    //        if (selectedVendor == "Vendor1" || selectedVendor == "Vendor2" || selectedVendor == "Vendor3")
                    //        {
                    //            var vendorMasterRecds = await _Dbcontext.travel_request_master
                    //                                    .FirstOrDefaultAsync(v => v.travel_request_detail_id == vendorMasterRecord.travel_request_detail_id);
                    //            //var vendorMasterRecords = await _Dbcontext.travel_vendor_details.FirstOrDefaultAsync(x => x.travel_vendor_id == 1);
                    //            vendorMasterRecds.vendor_approval = true;
                    //            //vendorDetail.status = true;
                    //            //break;
                    //        }
                    //    }
                    //}
                    _Dbcontext.travel_vendor_details.UpdateRange(vendorMasterRecords);
                    await _Dbcontext.SaveChangesAsync();
                    return Ok();
                }
            }
            catch (Exception ex)
            {
               Console.WriteLine(ex.Message) ;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeclineVendor(int travel_request_detail_id )
        {
            //var travel = await _Dbcontext.travel_request_master.FirstAsync();
            //var detail = await _Dbcontext.travel_vendor_details.FirstAsync();
            //var master = await _Dbcontext.travel_vendor_master.FirstAsync();

            var vendorMasterRecord = await _Dbcontext.travel_vendor_details
                .FirstOrDefaultAsync(v => v.travel_request_detail_id == travel_request_detail_id.ToString() );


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
            if (vendorDetailsRecords.Any())
            {
                foreach (var vendorDetail in vendorDetailsRecords)
                {

                    var vendorMasterRecords = await _Dbcontext.travel_request_master
                                             .FirstOrDefaultAsync(v => v.travel_request_id == vendorMasterRecord.travel_request_id);

                    vendorMasterRecords.vendor_approval = false;
                    vendorDetail.status = false;
                    //break;

                }
            }
            _Dbcontext.travel_vendor_details.UpdateRange(vendorDetailsRecords);
            await _Dbcontext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
     
   




        //[HttpPost]
        //public async Task<IActionResult> DeclineVendor(int travel_vendor_id, string selectedVendor)
        //{
        //    var travel = await _Dbcontext.travel_request_master.FirstAsync();
        //    var detail = await _Dbcontext.travel_vendor_details.FirstAsync();
        //    var master = await _Dbcontext.travel_vendor_master.FirstAsync();


        //    var vendorMasterRecord = await _Dbcontext.travel_vendor_details
        //        .FirstOrDefaultAsync(v => v.travel_vendor_id == travel_vendor_id);

        //    var vendorDetailsRecords = await _Dbcontext.travel_vendor_details
        //            .Where(x => x.travel_request_detail_id == travel.travel_request_detail_id)
        //            .OrderBy(x => x.travel_vendor_id)
        //            .ToListAsync();

        //        if (vendorDetailsRecords.Any())
        //        {
        //            foreach (var vendorDetail in vendorDetailsRecords)
        //            {
        //                if (travel_vendor_id == 1 || travel_vendor_id == 2)
        //                {
        //                    vendorDetail.status = 0;
        //                    vendorDetail.amount_quoted=0;
        //                vendorDetail.approval_status = 0;
        //                }
        //            }

        //            _Dbcontext.travel_vendor_details.Update(vendorMasterRecord);
        //            await _Dbcontext.SaveChangesAsync();
        //        }




        //    return RedirectToAction("Index");
        //}
    }
}






//-------------------------------------------------------------------------------------------------------------------------------------
//[HttpPost]
//public async Task<IActionResult> Approve(string travel_request_detail_id, string selectedVendor)
//{
//    // Fetch travel details for the given travel_request_detail_id
//    var travelDetails = await _Dbcontext.travel_vendor_details
//        .Where(d => d.travel_request_detail_id == travel_request_detail_id)
//        .ToListAsync();

//    if (travelDetails == null || !travelDetails.Any())
//    {
//        return NotFound();
//    }

//    // Determine the selected vendor and update status
//    foreach (var detail in travelDetails)
//    {
//        if (selectedVendor == "Vendor1")
//        {
//            detail.status = 1;
//        }
//        else if (selectedVendor == "Vendor2")
//        {
//            detail.status = 1;
//        }
//        else
//        {
//            detail.status = 0; // Set to 0 for the other vendor
//        }

//        _Dbcontext.travel_vendor_details.Update(detail);
//    }

//    // Save changes to the database
//    await _Dbcontext.SaveChangesAsync();

//    return RedirectToAction("Index");
//}


//[HttpPost]
//public async Task<IActionResult> Reject(int id)
//{
//    var traveldesc = await _Dbcontext.travel_request_master.ToListAsync();
//    var master = await _Dbcontext.travel_vendor_master.FindAsync(id);
//    var details = await _Dbcontext.travel_vendor_details.Where(d => d.travel_vendor_id == id).ToListAsync();

//    if (master != null && details != null)
//    {
//        foreach (var detail in details)
//        {
//            detail.status = 0;
//            detail.travel_vendor_id = master.travel_vendor_id;
//            detail.travel_vendor_id = master.travel_vendor_id;
//        }

//        master.status = 0;

//        await _Dbcontext.SaveChangesAsync();
//    }

//    return RedirectToAction(nameof(Index));
//}
//[HttpGet]
//public async Task<IActionResult> UpdateVendorStatus()
//{
//    return View();
//}


//        //[HttpPost]
//        //public async Task<IActionResult> UpdateVendorStatus(int travel_vendor_id, string[] SelectedVendor)
//        //{
//        //    // Get the selected vendor from the form data
//        //    var selectedVendor = SelectedVendor.FirstOrDefault();

//        //    if (!string.IsNullOrEmpty(selectedVendor))
//        //    {
//        //        var travelMaster = await _Dbcontext.travel_vendor_master
//        //            .FirstOrDefaultAsync(x => x.travel_vendor_id == travel_vendor_id);

//        //        if (travelMaster != null)
//        //        {
//        //            // If Vendor 1 is selected
//        //            if (selectedVendor == "Vendor1")
//        //            {
//        //                // Update Vendor 1 status to 1
//        //                travelMaster.status = 1;

//        //                // Update in the travel_vendor_details table as well
//        //                var travelDetail = await _Dbcontext.travel_vendor_details
//        //                    .FirstOrDefaultAsync(x => x.travel_vendor_id == travel_vendor_id);

//        //                if (travelDetail != null)
//        //                {
//        //                   // travelDetail.status = 1;
//        //                    travelDetail.approval_status = 1;
//        //                }

//        //            }
//        //            // If Vendor 2 is selected
//        //            else if (selectedVendor == "Vendor2")
//        //            {
//        //                // Update Vendor 2 status to 1
//        //                travelMaster.status = 1;

//        //                // Update in the travel_vendor_details table as well
//        //                var travelDetail = await _Dbcontext.travel_vendor_details
//        //                    .FirstOrDefaultAsync(x => x.travel_vendor_id == travel_vendor_id);

//        //                if (travelDetail != null)
//        //                {
//        //                   // travelDetail.status = 1;
//        //                    travelDetail.approval_status = 1;
//        //                }
//        //            }
//        //            else if ((selectedVendor == "Vendor1") || (selectedVendor == "Vendor2"))
//        //            {
//        //                var travelDetail = await _Dbcontext.travel_vendor_details
//        //                      .FirstOrDefaultAsync(x => x.travel_vendor_id == travel_vendor_id);
//        //                travelDetail.status=1;
//        //            }

//        //            // Save changes to the database
//        //            await _Dbcontext.SaveChangesAsync();
//        //        }
//        //    }

//        //    // Redirect back to Index view to reflect changes
//        //    return RedirectToAction("Index");
//        //}

       

//        //[HttpGet]
//        //public async Task<IActionResult> Index()
//        //{
//        //    var traveldesc = await _Dbcontext.travel_request_master.ToListAsync();
//        //    var travelmaster = await _Dbcontext.travel_vendor_master.ToListAsync();
//        //    var traveldetail = await _Dbcontext.travel_vendor_details.ToListAsync();

//        //    var travel = from detail in traveldetail

//        //                 join master in travelmaster on detail.travel_vendor_id equals master.travel_vendor_id into detailsGroup
//        //                 from master in detailsGroup.DefaultIfEmpty()

//        //                 join desc in traveldesc on detail.travel_request_detail_id equals desc.travel_request_detail_id into descgroup
//        //                 from desc in descgroup.DefaultIfEmpty()
//        //                 select new Combinedviewmodel
//        //                 {
//        //                     travel_vendor_id = master.travel_vendor_id,
//        //                     amount_quoted = detail.amount_quoted,
//        //                     created_by = detail.created_by,
//        //                     created_on = master.created_on,
//        //                     status = detail.status,
//        //                     travel_request_detail_id = detail.travel_request_detail_id,
//        //                     travel_vendor_detail_id = detail.travel_vendor_detail_id,
//        //                     updated_by = detail.updated_by,
//        //                     updated_on = detail.updated_on,
//        //                     vendor_details = master.vendor_details,
//        //                     vendor_name = master.vendor_name,

//        //                     //Additional employee details
//        //                     emp_id = desc.emp_id,
//        //                     Name = desc.Name,
//        //                     Designation = desc.Designation,
//        //                     Department = desc.Department,
//        //                     sub_department = desc.sub_department,
//        //                     Date_of_travel = desc.Date_of_travel,
//        //                     Date_of_retuen = desc.Date_of_retuen,
//        //                     Arrival = desc.Arrival,
//        //                     Departure = desc.Departure,

//        //                     // Vendor 1 and Vendor 2 Amounts
//        //                     Vendor1Amount = master.vendor1,
//        //                     Vendor2Amount = master.vendor2
//        //                 };

//        //    return View(travel);
//    }
////[HttpPost]
////public async Task<IActionResult> Index(List<Combinedviewmodel> model, List<string> SelectedVendor)
////{

////    for (int i = 0; i < model.Count; i++)
////    {

////        var selectedVendor = SelectedVendor[i];
////        var item = model[i];

////        if (selectedVendor == "1")
////        {

////            var vendorDetail = new travel_vendor_details
////            {
////                travel_vendor_id = item.travel_vendor_id,

////                amount_quoted = item.amount_quoted,

////            };

////            _Dbcontext.travel_vendor_details.Add(vendorDetail);
////            await _Dbcontext.SaveChangesAsync();

////            return RedirectToAction("Index");
////        }
////        else if (selectedVendor == "2")
////        {

////            var vendorDetail = new travel_vendor_details
////            {
////                travel_vendor_id = item.travel_vendor_id,

////                amount_quoted = item.amount_quoted
////            };
////            _Dbcontext.travel_vendor_details.Add(vendorDetail);
////            await _Dbcontext.SaveChangesAsync();

////            return RedirectToAction("Index");
////        }


////        var travelMaster = await _Dbcontext.travel_vendor_master
////            .FirstOrDefaultAsync(x => x.travel_vendor_id == item.travel_vendor_id);
////        if (travelMaster != null)
////        {
////            travelMaster.vendor1 = item.Vendor1Amount;
////            travelMaster.vendor2 = item.Vendor2Amount;

////            _Dbcontext.travel_vendor_master.Update(travelMaster);
////        }
////    }


////    await _Dbcontext.SaveChangesAsync();

////    return RedirectToAction("Index");
////}

////[HttpPost]
////public async Task<IActionResult> Index(List<Combinedviewmodel> model)
////{
////    foreach (var item in model)
////    {
////        // Find the matching record in travel_vendor_master using travel_vendor_id
////        var travelMaster = await _Dbcontext.travel_vendor_master
////            .FirstOrDefaultAsync(x => x.travel_vendor_id == item.travel_vendor_id);

////        if (travelMaster != null)
////        {
////            // Update Vendor 1 and Vendor 2 amounts
////            travelMaster.vendor1 = item.Vendor1Amount;
////            travelMaster.vendor2 = item.Vendor2Amount;

////            // Update the record in the database
////            _Dbcontext.travel_vendor_master.Update(travelMaster);
////        }
////    }

////    // Save changes to the database
////    await _Dbcontext.SaveChangesAsync();

////    // Redirect back to the index page to show updated data
////    return RedirectToAction("Index");


////    // If model state is invalid, return the same view with the data
////    // return View(model);
////}