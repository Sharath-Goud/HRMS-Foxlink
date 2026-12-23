namespace HRMS_Foxlink.Models.Employee
{
    public class EmployeeLeaveViewModel
    {
        public string EmployeeId { get; set; } = "";
        public string EmployeeName { get; set; } = "";

        public List<EmployeeLeaveRecordViewModel> LeaveRecords { get; set; } = new();

        public int TotalRequests => LeaveRecords.Count;
        public int ApprovedCount => LeaveRecords.Count(x => x.Status == "Approved");
        public int RejectedCount => LeaveRecords.Count(x => x.Status == "Rejected");
        public int PendingCount => LeaveRecords.Count(x => x.Status == "Pending");
    }

    public class EmployeeLeaveRecordViewModel
    {
        public string RequestId { get; set; } = "";
        public string LeaveType { get; set; } = "";
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TotalDays { get; set; }
        public DateTime AppliedDate { get; set; }
        public string Status { get; set; } = "";
        public string Approver { get; set; } = "";
        public string Remarks { get; set; } = "";
    }
}