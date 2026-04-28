using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using vendor_approval.Application_db_context;
using vendor_approval.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Linq.Expressions;


namespace vendor_approval.Controllers
{
    public class reportController : Controller
    {
        private readonly Applicationdbcontext _Dbcontext;

        public reportController(Applicationdbcontext applicationDbContext) 
        {
            _Dbcontext = applicationDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchString, int? month, int? year)
        {
            var travelMaster = await _Dbcontext.travel_request_master.ToListAsync();
            var vendorDetails = await _Dbcontext.travel_vendor_details.ToListAsync();
            var employeeList = await _Dbcontext.emp_list_active.ToListAsync();
            var travelDetails = await _Dbcontext.travel_request_details.ToListAsync();
            //  var travelDetls = await _Dbcontext.travel_desk_log.ToListAsync();


            var groupedDetails = from detail in vendorDetails
                                 join master in travelMaster on detail.travel_request_id equals master.travel_request_id
                                 join emp_list_active in employeeList on master.emp_id equals emp_list_active.emp_id
                                 join requestdetail in travelDetails on detail.travel_request_id equals requestdetail.travel_request_id
                                // orderby detail.travel_request_id descending
                                 group new { detail, emp_list_active, master, requestdetail } by master.travel_request_id into grouped
                                 select new Combinedviewmodel
                                 {
                                     travel_request_detail_id = grouped.FirstOrDefault().requestdetail.travel_request_detail_id,
                                     travel_request_id = grouped.Key,
                                     emp_id = grouped.FirstOrDefault().master.emp_id,
                                     Name = grouped.FirstOrDefault().emp_list_active.name,
                                     Designation = grouped.FirstOrDefault().emp_list_active.designation,
                                     Department = grouped.FirstOrDefault().emp_list_active.department,
                                     status = (bool)grouped.FirstOrDefault().detail.status,
                                     Arrival = grouped.FirstOrDefault().requestdetail.travel_starting_location,
                                     Departure = grouped.FirstOrDefault().requestdetail.travel_ending_location,
                                     Travel_date = (DateTime)grouped.FirstOrDefault().requestdetail.travel_start_date,
                                     End_date = (DateTime)grouped.LastOrDefault().requestdetail.travel_start_date,
                                     Extension = grouped.FirstOrDefault().emp_list_active.extn,
                                     Tour_description = grouped.FirstOrDefault().master.travel_description,
                                     travel_contact_number = grouped.FirstOrDefault().emp_list_active.mobile_number,
                                     Email_id = grouped.FirstOrDefault().emp_list_active.mail_id,

                                     travel_mode = grouped.FirstOrDefault().requestdetail.travel_mode,
                                     travel_description = grouped.FirstOrDefault().master.travel_description,
                                     tour_adv = grouped.FirstOrDefault().master.travel_advance,
                                     vendor_approval = (bool)grouped.FirstOrDefault().master.vendor_approval,
                                     Vendor1Status = grouped.ElementAtOrDefault(0)?.detail.approval_status == true,
                                     Vendor2Status = grouped.ElementAtOrDefault(1)?.detail.approval_status == true,
                                     Vendor3Status = grouped.ElementAtOrDefault(2)?.detail.approval_status == true,

                                     FirstLevelrecommendAmount = grouped.ElementAtOrDefault(0)?.detail.travel_recommendation == true ? (decimal)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
                                     SecondLevelrecommendAmount = grouped.ElementAtOrDefault(1)?.detail.travel_recommendation == true ? (decimal)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
                                     thirdLevelrecommendAmount = grouped.ElementAtOrDefault(2)?.detail.travel_recommendation == true ? (decimal)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,

                                     Vendor1FlightName = grouped.ElementAtOrDefault(0)?.detail.remarks,
                                     Vendor2FlightName = grouped.ElementAtOrDefault(1)?.detail.remarks,
                                     Vendor3FlightName = grouped.ElementAtOrDefault(2)?.detail.remarks,

                                     finalAmount1 = (decimal)(grouped.ElementAtOrDefault(0)?.detail.amount_quoted),
                                     finalAmount2 = (decimal)(grouped.ElementAtOrDefault(1)?.detail.amount_quoted),
                                     finalAmount3 = (decimal)(grouped.ElementAtOrDefault(2)?.detail.amount_quoted),

                                     // Approval and amount settings
                                     Vendor1Amount = grouped.ElementAtOrDefault(0)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
                                     Vendor2Amount = grouped.ElementAtOrDefault(1)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
                                     Vendor3Amount = grouped.ElementAtOrDefault(2)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,

                                     approval_status1 = grouped.ElementAtOrDefault(0)?.detail.approval_status == true,
                                     approval_status2 = grouped.ElementAtOrDefault(1)?.detail.approval_status == true,
                                     approval_status3 = grouped.ElementAtOrDefault(2)?.detail.approval_status == true,

                                     FirstLevelApprovalAmount = grouped.ElementAtOrDefault(0)?.detail.approval_acknowledgement == true ? (decimal)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
                                     SecondLevelApprovalAmount = grouped.ElementAtOrDefault(1)?.detail.approval_acknowledgement == true ? (decimal)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
                                     thirdLevelApprovalAmount = grouped.ElementAtOrDefault(2)?.detail.approval_acknowledgement == true ? (decimal)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,
                                 };

            var filteredDetails = groupedDetails
                //.Where(vm => vm.FirstLevelrecommendAmount.HasValue || vm.SecondLevelrecommendAmount.HasValue || vm.thirdLevelrecommendAmount.HasValue  /*vm.Vendor1Amount.HasValue || vm.Vendor2Amount.HasValue || vm.Vendor3Amount.HasValue ||*/
                //|| vm.FirstLevelApprovalAmount.HasValue || vm.SecondLevelApprovalAmount.HasValue || vm.thirdLevelApprovalAmount.HasValue)
                .Select(vm => new Combinedviewmodel
                {
                    emp_id = vm.emp_id,
                    Name = vm.Name,
                    Designation = vm.Designation,
                    Department = vm.Department,
                    Arrival = vm.Arrival,
                    Departure = vm.Departure,
                    Travel_date = vm.Travel_date,
                    Vendor1FlightName = vm.Vendor1FlightName,
                    Vendor2FlightName = vm.Vendor2FlightName,
                    Vendor3FlightName = vm.Vendor3FlightName,
                    FirstLevelrecommendAmount = vm.FirstLevelrecommendAmount,
                    SecondLevelrecommendAmount = vm.SecondLevelrecommendAmount,
                    thirdLevelrecommendAmount = vm.thirdLevelrecommendAmount,
                    FirstLevelApprovalAmount = vm.FirstLevelApprovalAmount,
                    SecondLevelApprovalAmount = vm.SecondLevelApprovalAmount,
                    thirdLevelApprovalAmount = vm.thirdLevelApprovalAmount,
                    End_date = vm.End_date,

                    Vendor1Amount = vm.Vendor1Amount,
                    Vendor2Amount = vm.Vendor2Amount,
                    Vendor3Amount = vm.Vendor3Amount,

                    finalAmount1 = vm.finalAmount1,
                    finalAmount2 = vm.finalAmount2,
                    finalAmount3 = vm.finalAmount3,
                    Tour_advance = vm.Tour_advance,
                    Mobile_Number = vm.Mobile_Number,
                    Extension = vm.Extension,
                    Tour_description = vm.Tour_description,
                    tour_adv = vm.tour_adv,
                    Email_id = vm.Email_id,
                    travel_mode = vm.travel_mode,
                    travel_request_id = vm.travel_request_id,
                    travel_request_detail_id = vm.travel_request_detail_id,
                    //Amount1 = vm.FirstLevelrecommendAmount.HasValue ? vm.FirstLevelrecommendAmount :
                    //         (vm.SecondLevelrecommendAmount.HasValue ? vm.SecondLevelrecommendAmount :
                    //         (vm.thirdLevelrecommendAmount.HasValue ? vm.thirdLevelrecommendAmount : null)),

                    //Amount2 = (decimal)(vm.approval_status1 ? vm.Vendor1Amount : (vm.approval_status2 ? vm.Vendor2Amount : (vm.approval_status3 ? vm.Vendor3Amount : null))),

                    //Amount3 = vm.FirstLevelApprovalAmount.HasValue ? vm.FirstLevelApprovalAmount :
                    //         (vm.SecondLevelApprovalAmount.HasValue ? vm.SecondLevelApprovalAmount :
                    //         (vm.thirdLevelApprovalAmount.HasValue ? vm.thirdLevelApprovalAmount : null)),



                }).OrderByDescending(x => x.travel_request_id)
                .ToList();
            //var filteredDetails = groupedDetails.ToList();


            if (!string.IsNullOrEmpty(searchString))
            {
                groupedDetails = groupedDetails.Where(g =>
                    g.emp_id.ToString().Contains(searchString) ||
                    g.Name.Contains(searchString) ||
                    g.Designation.Contains(searchString) ||
                    g.travel_request_id.Contains(searchString) ||
                    g.Department.Contains(searchString));
                return View(groupedDetails.ToList());
            }


            var travels = filteredDetails.AsQueryable();
            if ((month.HasValue) && (year.HasValue))
            {
                travels = travels.Where(t => t.Travel_date.Month == month);
                travels = travels.Where(t => t.Travel_date.Year == year);
                return View(travels.ToList());
            }

            if (!filteredDetails.Any())
            {
                return Redirect("http://hrms.sunnetwork.in/Home?travel=0");
            }

            return View(filteredDetails);


        }



        public async Task<ActionResult> Detail(string travel_request_id)
        {
            try
            {
                var vendorDetails = await _Dbcontext.travel_vendor_details
                    .Where(v => v.travel_request_id == travel_request_id)
                    .ToListAsync();

                var travelMaster = await _Dbcontext.travel_request_master
                    .Where(t => t.travel_request_id == travel_request_id)
                    .ToListAsync();

                var travelDetails = await _Dbcontext.travel_request_details
                    .Where(td => td.travel_request_id == travel_request_id)
                    .ToListAsync();

                var empId = travelMaster.FirstOrDefault()?.emp_id;

                var employeeList = await _Dbcontext.emp_list_active
                    .Where(e => e.emp_id == empId)
                    .ToListAsync();

                var reqlog = await _Dbcontext.travel_desk_log
                    .Where(l => l.requisition_id == travel_request_id)
                    .ToListAsync();

                var reqlogWithEmpDetails = reqlog
            .Join(_Dbcontext.emp_list_active,
                log => log.emp_id,
                emp => emp.emp_id,
              
                (log, emp) => new
                {
                    LogEntry = log,
                    EmployeeName = emp.name,
                    EmployeeDesignation = emp.designation,
                    EmployeeDepartment = emp.department,
                  
                   
                })
            .ToList();
          

                var groupedDetails = from master in travelMaster
                                     join detail in vendorDetails on master.travel_request_id equals detail.travel_request_id
                                     join emp in employeeList on master.emp_id equals emp.emp_id
                                     join requestDetail in travelDetails on detail.travel_request_detail_id equals requestDetail.travel_request_detail_id
                                     orderby master.travel_request_id descending
                                     group new { detail, emp, master, requestDetail } by detail.travel_request_detail_id into grouped
                                     select new Combinedviewmodel
                                     {
                                         travel_request_detail_id = grouped.Key,
                                         travel_request_id = grouped.FirstOrDefault().master.travel_request_id,
                                         emp_id = grouped.FirstOrDefault().emp.emp_id,
                                         Name = grouped.FirstOrDefault().emp.name,
                                         Designation = grouped.FirstOrDefault().emp.designation,
                                         Department = grouped.FirstOrDefault().emp.department,
                                         travel_contact_number = grouped.FirstOrDefault().master.travel_contact_number,
                                         End_date = (DateTime)grouped.LastOrDefault().requestDetail.travel_start_date,
                                         Extension = grouped.FirstOrDefault().emp.extn,
                                         Email_id = grouped.FirstOrDefault().emp.mail_id,
                                         Tour_advance = grouped.FirstOrDefault().master.travel_advance,
                                         tour_adv = grouped.FirstOrDefault().master.travel_payment,
                                         Mode_of_pay = grouped.FirstOrDefault().master.currency_type,
                                         Arrival = grouped.FirstOrDefault().requestDetail.travel_starting_location,
                                         Departure = grouped.FirstOrDefault().requestDetail.travel_ending_location,
                                         travel_mode = grouped.FirstOrDefault().requestDetail.travel_mode,
                                         currency_type = grouped.FirstOrDefault().master.currency_type,
                                         travel_advance = grouped.FirstOrDefault().master.travel_advance,
                                         travel_payment = grouped.FirstOrDefault().master.travel_payment,
                                         Tour_description = grouped.FirstOrDefault().master.travel_description,
                                         Travel_date = (DateTime)grouped.FirstOrDefault().requestDetail.travel_start_date,
                                         Date_of_travel = grouped.FirstOrDefault().requestDetail.travel_preferred_start_time,
                                         Date_of_retuen = grouped.FirstOrDefault().requestDetail.travel_preferred_end_time,
                                         Vendor1FlightName = grouped.ElementAtOrDefault(0)?.detail.remarks,
                                         Vendor2FlightName = grouped.ElementAtOrDefault(1)?.detail.remarks,
                                         Vendor3FlightName = grouped.ElementAtOrDefault(2)?.detail.remarks,
                                         finalAmount1 = (decimal)(grouped.ElementAtOrDefault(0)?.detail.amount_quoted),
                                         finalAmount2 = (decimal)(grouped.ElementAtOrDefault(1)?.detail.amount_quoted),
                                         finalAmount3 = (decimal)(grouped.ElementAtOrDefault(2)?.detail.amount_quoted),
                                         FirstLevelrecommendAmount = grouped.ElementAtOrDefault(0)?.detail.travel_recommendation == true ? (decimal)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
                                         SecondLevelrecommendAmount = grouped.ElementAtOrDefault(1)?.detail.travel_recommendation == true ? (decimal)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
                                         thirdLevelrecommendAmount = grouped.ElementAtOrDefault(2)?.detail.travel_recommendation == true ? (decimal)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,
                                         Vendor1Amount = grouped.ElementAtOrDefault(0)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
                                         Vendor2Amount = grouped.ElementAtOrDefault(1)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
                                         Vendor3Amount = grouped.ElementAtOrDefault(2)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,
                                         FirstLevelApprovalAmount = grouped.ElementAtOrDefault(0)?.detail.approval_acknowledgement == true ? (decimal?)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
                                         SecondLevelApprovalAmount = grouped.ElementAtOrDefault(1)?.detail.approval_acknowledgement == true ? (decimal?)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
                                         thirdLevelApprovalAmount = grouped.ElementAtOrDefault(2)?.detail.approval_acknowledgement == true ? (decimal?)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,
                                     };

                ViewBag.RequestLogs = reqlogWithEmpDetails;
             

                return View(groupedDetails.ToList());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return View(new List<Combinedviewmodel>());
            }
        }


    }


}



//            using Microsoft.AspNetCore.Mvc;
//            using Microsoft.EntityFrameworkCore;
//            using vendor_approval.Application_db_context;
//            using vendor_approval.Models;
//            using System.Threading.Tasks;
//            using System.Linq;

//namespace vendor_approval.Controllers
//    {
//        public class reportController : Controller
//        {
//            private readonly Applicationdbcontext _Dbcontext;

//            public reportController(Applicationdbcontext applicationDbContext)
//            {
//                _Dbcontext = applicationDbContext;
//            }
//            [HttpGet]
//            public async Task<IActionResult> Index(string searchString, string dateFilter, int? Month, int? Year, string emp)
//            {
//                var travelMaster = await _Dbcontext.travel_request_master.ToListAsync();
//                var vendorDetails = await _Dbcontext.travel_vendor_details.ToListAsync();
//                var employeeList = await _Dbcontext.emp_list_active.ToListAsync();
//                var travelDetails = await _Dbcontext.travel_request_details.ToListAsync();

//                var groupedDetails = from detail in vendorDetails
//                                     join master in travelMaster on detail.travel_request_id equals master.travel_request_id
//                                     join emp_list_active in employeeList on master.emp_id equals emp_list_active.emp_id
//                                     join requestdetail in travelDetails on detail.travel_request_detail_id equals requestdetail.travel_request_detail_id
//                                     orderby master.travel_request_id descending
//                                     group new { detail, emp_list_active, master, requestdetail } by new
//                                     {
//                                         detail.travel_request_detail_id,
//                                         master.travel_request_id,
//                                         master.emp_id,
//                                         emp_list_active.name,
//                                         emp_list_active.designation,
//                                         emp_list_active.department,
//                                         detail.status,
//                                         TravelStartDate = requestdetail.travel_start_date,
//                                         TravelEndingLocation = requestdetail.travel_ending_location,
//                                         TravelStartingLocation = requestdetail.travel_starting_location,
//                                         emp_list_active.extn,
//                                         emp_list_active.mobile_number,
//                                         emp_list_active.mail_id,
//                                         requestdetail.travel_mode,


//                                     } into grouped

//                                     select new Combinedviewmodel
//                                     {
//                                         travel_request_detail_id = grouped.Key.travel_request_detail_id,
//                                         travel_request_id = grouped.Key.travel_request_id,
//                                         emp_id = grouped.Key.emp_id,
//                                         Name = grouped.Key.name,
//                                         Designation = grouped.Key.designation,
//                                         Department = grouped.Key.department,
//                                         status = (bool)grouped.Key.status,
//                                         Arrival = grouped.Key.TravelStartingLocation,
//                                         Departure = grouped.Key.TravelEndingLocation,
//                                         Travel_date = (DateTime)grouped.Key.TravelStartDate,
//                                         Extension = grouped.Key.extn,
//                                         travel_contact_number = grouped.Key.mobile_number,
//                                         Email_id = grouped.Key.mail_id,
//                                         travel_mode = grouped.Key.travel_mode,

//                                         Vendor1FlightName = grouped.ElementAtOrDefault(0)?.detail.remarks,
//                                         Vendor2FlightName = grouped.ElementAtOrDefault(1)?.detail.remarks,
//                                         Vendor3FlightName = grouped.ElementAtOrDefault(2)?.detail.remarks,

//                                         finalAmount1 = (decimal)(grouped.ElementAtOrDefault(0)?.detail.amount_quoted),
//                                         finalAmount2 = (decimal)(grouped.ElementAtOrDefault(1)?.detail.amount_quoted),
//                                         finalAmount3 = (decimal)(grouped.ElementAtOrDefault(2)?.detail.amount_quoted),

//                                         Vendor1Amount = grouped.ElementAtOrDefault(0)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
//                                         Vendor2Amount = grouped.ElementAtOrDefault(1)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
//                                         Vendor3Amount = grouped.ElementAtOrDefault(2)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,

//                                         approval_status1 = grouped.ElementAtOrDefault(0)?.detail.approval_status == true,
//                                         approval_status2 = grouped.ElementAtOrDefault(1)?.detail.approval_status == true,
//                                         approval_status3 = grouped.ElementAtOrDefault(2)?.detail.approval_status == true,

//                                         FirstLevelApprovalAmount = grouped.ElementAtOrDefault(0)?.detail.approval_acknowledgement == true ? (decimal)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
//                                         SecondLevelApprovalAmount = grouped.ElementAtOrDefault(1)?.detail.approval_acknowledgement == true ? (decimal)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
//                                         thirdLevelApprovalAmount = grouped.ElementAtOrDefault(2)?.detail.approval_acknowledgement == true ? (decimal)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,
//                                     };

//                var filteredDetails = groupedDetails
//                    .Where(vm => (vm.Vendor1Amount.HasValue || vm.Vendor2Amount.HasValue || vm.Vendor3Amount.HasValue))
//                    .Select(vm => new Combinedviewmodel
//                    {
//                        emp_id = vm.emp_id,
//                        Name = vm.Name,
//                        Designation = vm.Designation,
//                        Department = vm.Department,
//                        Arrival = vm.Arrival,
//                        Departure = vm. ,
//                        Travel_date = vm.Travel_date,
//                        finalAmount1 = vm.finalAmount1,
//                        finalAmount2 = vm.finalAmount2,
//                        finalAmount3 = vm.finalAmount3,
//                        Tour_advance = vm.Tour_advance,
//                        Mobile_Number = vm.Mobile_Number,
//                        Extension = vm.Extension,
//                        Email_id = vm.Email_id,
//                        travel_mode = vm.travel_mode,
//                        travel_request_id = vm.travel_request_id,

//                        Amount1 = (decimal)(vm.approval_status1 ? vm.Vendor1Amount : (vm.approval_status2 ? vm.Vendor2Amount : (vm.approval_status3 ? vm.Vendor3Amount : null))),

//                        Amount2 = vm.FirstLevelApprovalAmount.HasValue ? vm.FirstLevelApprovalAmount :
//                                 (vm.SecondLevelApprovalAmount.HasValue ? vm.SecondLevelApprovalAmount :
//                                 (vm.thirdLevelApprovalAmount.HasValue ? vm.thirdLevelApprovalAmount : null))
//                    })
//                    .ToList();

//                if (!filteredDetails.Any())
//                {
//                    return Redirect("http://hrms.sunnetwork.in/Home?travel=0");
//                }

//                return View(filteredDetails);
//            }
//        }
//    }   