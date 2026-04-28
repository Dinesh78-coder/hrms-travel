using Microsoft.AspNetCore.Mvc;
using vendor_approval.Application_db_context;
using vendor_approval.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Diagnostics.Metrics;


namespace vendor_Approval.Controllers
{
    public class OldReport : Controller
    {

            private readonly Applicationdbcontext _Dbcontext;

            public OldReport(Applicationdbcontext applicationDbContext)
            {
                _Dbcontext = applicationDbContext;
            }
        [HttpGet]
        public async Task<IActionResult> Index(string searchString, int? month, int? year)
        {
            var travelMaster = await _Dbcontext.travel_request_master.ToListAsync();
            var employeeList = await _Dbcontext.emp_list_active.ToListAsync();
            var travelDetails = await _Dbcontext.travel_request_details.ToListAsync();
            var groupedData = await (
from master in _Dbcontext.travel_request_master
join emp in _Dbcontext.emp_list_active on master.emp_id equals emp.emp_id into empJoin
from emp in empJoin.DefaultIfEmpty()
join detail in _Dbcontext.travel_request_details on master.travel_request_id equals detail.travel_request_id into detailJoin
from detail in detailJoin.DefaultIfEmpty()
group new { emp, detail, master } by master.travel_request_id into grouped
select new Combinedviewmodel
{
  emp_id = grouped.FirstOrDefault().master.emp_id,
  travel_request_id = grouped.Key,
  Name = grouped.FirstOrDefault().emp.name ?? "Unknown",
  Designation = grouped.FirstOrDefault().emp.designation ?? "N/A",
  Department = grouped.FirstOrDefault().emp.department ?? "N/A",
  Arrival = grouped.FirstOrDefault().detail.travel_starting_location ?? "-",
  Departure = grouped.FirstOrDefault().detail.travel_ending_location ?? "-",
  travel_request_date = grouped.FirstOrDefault().master.travel_request_date,
    //Travel_date = grouped.OrderBy(x => x.detail.travel_start_date).FirstOrDefault().detail.travel_start_date,
    //End_date = grouped.OrderBy(x => x.detail.travel_start_date).LastOrDefault().detail.travel_start_date,
    Travel_date = grouped.Where(x => x.detail != null).OrderBy(x => x.detail.travel_start_date).Select(x => x.detail.travel_start_date).FirstOrDefault(),
    End_date = grouped.Where(x => x.detail != null).OrderByDescending(x => x.detail.travel_start_date).Select(x => x.detail.travel_start_date).FirstOrDefault(),



    Extension = grouped.FirstOrDefault().emp.extn ?? "",
  Tour_description = grouped.FirstOrDefault().master.travel_description ?? "",
  NumberOfTrips = grouped.Count()
}
).OrderByDescending(x => x.travel_request_id).ToListAsync();

  
            if (!string.IsNullOrEmpty(searchString))
            {
                var fgroupedData = (groupedData.Where(g =>
                     g.emp_id.ToString().Contains(searchString) ||
                     g.Name.Contains(searchString) ||
                     g.Designation.Contains(searchString) ||
                     g.travel_request_id.Contains(searchString) ||
                     g.Department.Contains(searchString)));
                return View(fgroupedData.ToList());
            }


            var travels = groupedData.AsQueryable();
            if ((month.HasValue) && (year.HasValue))
            {
                travels = travels.Where(t => t.Travel_date.Month == month);
                travels = travels.Where(t => t.Travel_date.Year == year);
                return View(travels.ToList());
            }

            if (!groupedData.Any())
            {
                return Redirect("http://hrms.sunnetwork.in/Home?travel=0");
            }
            return View(groupedData);
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int empId, string travel_request_id)
        {
            try
            {
                
                var travelMaster = await _Dbcontext.travel_request_master
                    .Where(t => t.travel_request_id == travel_request_id)
                    .ToListAsync();

                var travelDetails = await _Dbcontext.travel_request_details
                    .Where(td => td.travel_request_id == travel_request_id)
                    .ToListAsync();

                var vendorDetails = await _Dbcontext.travel_vendor_details
                    .Where(v => v.travel_request_id == travel_request_id)
                    .ToListAsync();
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
                    EmployeeDepartment = emp.department
                })
            .ToList();

                var groupedDetails = from master in travelMaster
                                  
                                     join emp in employeeList on master.emp_id equals emp.emp_id
                                     join requestDetail in travelDetails on master.travel_request_id equals requestDetail.travel_request_id
                                     //join detail in vendorDetails on requestDetail.travel_request_id equals detail.travel_request_id
                                     orderby master.travel_request_id descending
                                     group new {  emp, master, requestDetail, /*detail*/ } by requestDetail.travel_request_detail_id into grouped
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
                                         Start_time = grouped.FirstOrDefault().requestDetail.travel_preferred_start_time,
                                         end_time = grouped.FirstOrDefault().requestDetail.travel_preferred_end_time,
                                         //Vendor1FlightName = grouped.ElementAtOrDefault(0)?.detail.remarks,
                                         //Vendor2FlightName = grouped.ElementAtOrDefault(1)?.detail.remarks,
                                         //Vendor3FlightName = grouped.ElementAtOrDefault(2)?.detail.remarks,
                                         //finalAmount1 = (decimal)(grouped.ElementAtOrDefault(0)?.detail.amount_quoted),
                                         //finalAmount2 = (decimal)(grouped.ElementAtOrDefault(1)?.detail.amount_quoted),
                                         //finalAmount3 = (decimal)(grouped.ElementAtOrDefault(2)?.detail.amount_quoted),
                                         //FirstLevelrecommendAmount = grouped.ElementAtOrDefault(0)?.detail.travel_recommendation == true ? (decimal)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
                                         //SecondLevelrecommendAmount = grouped.ElementAtOrDefault(1)?.detail.travel_recommendation == true ? (decimal)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
                                         //thirdLevelrecommendAmount = grouped.ElementAtOrDefault(2)?.detail.travel_recommendation == true ? (decimal)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,
                                         //Vendor1Amount = grouped.ElementAtOrDefault(0)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
                                         //Vendor2Amount = grouped.ElementAtOrDefault(1)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
                                         //Vendor3Amount = grouped.ElementAtOrDefault(2)?.detail.approval_status == true ? (decimal?)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,
                                         //FirstLevelApprovalAmount = grouped.ElementAtOrDefault(0)?.detail.approval_acknowledgement == true ? (decimal?)grouped.ElementAtOrDefault(0)?.detail.amount_quoted : null,
                                         //SecondLevelApprovalAmount = grouped.ElementAtOrDefault(1)?.detail.approval_acknowledgement == true ? (decimal?)grouped.ElementAtOrDefault(1)?.detail.amount_quoted : null,
                                         //thirdLevelApprovalAmount = grouped.ElementAtOrDefault(2)?.detail.approval_acknowledgement == true ? (decimal?)grouped.ElementAtOrDefault(2)?.detail.amount_quoted : null,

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


    

