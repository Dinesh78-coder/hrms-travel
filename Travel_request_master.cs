namespace vendor_approval.Models
{
    public class travel_request_master
    {
        public int id { get; set; }

        public int emp_id { get; set; }
        public string travel_request_id { get; set; }

        public DateTime travel_request_date { get; set; }
        public string travel_reason_id { get; set; }
        public string travel_contact_number { get; set; }
        public string travel_description { get; set; }
        public Int16 travel_request_type { get; set; }

        public DateTime? reporting_level_1 { get; set; }
        public DateTime? reporting_level_2 { get; set; }
        public DateTime? reporting_level_3 { get; set; }
        public string Status { get; set; }
    
        public DateTime created_on { get; set; }
        public DateTime? initiator_level { get; set; }
        public int initiator_type { get; set; }
        public long? initiator_id { get; set; }
        public string? travel_advance { get; set; }
        public int? travel_advance_status { get; set; }

        public string? travel_payment { get; set; }
        public string? currency_type { get; set; }
        public string? travel_advance_reason { get; set; }
        public bool? vendor_approval { get; set; }


        //public int Requisition_id { get; set; }
        //public string Name { get; set; }
        //public string Designation { get; set; }
        //public string Department { get; set; }
        //public string Mobile_Number { get; set; }
        //public int Extension { get; set; }
        //public string Email_id { get; set; }
        //public DateTime Date_of_travel { get; set; }
        //public DateTime Date_of_retuen { get; set; }
        //public string Tour_advance { get; set; }
        //public string Mode_of_pay { get; set; }

        //public string Tour_description { get; set; }

        //public string Mode_of_Travel { get; set; }
        //public string Departure { get; set; }
        //public string Arrival { get; set; }
        //public DateTime Travel_date { get; set; }
        //public DateTime Start_time { get; set; }
        //public DateTime End_end { get; set; }

        //public DateTime Date { get; set; }

        //public string approved_by { get; set; }
        //public string approval_level { get; set; }
        //public string tour_adv { get; set; }
        //public string activities { get; set; }
        //public string sub_department { get; set; }
        //
        // public bool vendor_approval { get; set; }
    }
}
