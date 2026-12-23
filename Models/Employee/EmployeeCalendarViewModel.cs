namespace HRMS_Foxlink.Models.Employee
{
    public class EmployeeCalendarViewModel
    {
        public string EmployeeName { get; set; } = "SHARATH GOUD";

        public string EmployeeInitials { get; set; } = "SG";

        public DateTime SelectedMonth { get; set; } = DateTime.Today;

        public List<EmployeeOptionViewModel> Employees { get; set; } = new();

        public List<CalendarDayViewModel> CalendarDays { get; set; } = new();

        public List<LeaveBalanceViewModel> LeaveBalances { get; set; } = new();

        public List<ApprovalSummaryViewModel> ApprovalSummary { get; set; } = new();

        public List<HolidayViewModel> Holidays { get; set; } = new();

        public int TotalWorkingDays { get; set; }

        public int PresentDays { get; set; }

        public int LeaveDays { get; set; }

        public int WeekOffDays { get; set; }

        public int AbsentDays { get; set; }
    }


    public class EmployeeOptionViewModel
    {
        public string EmployeeId { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;
    }


    public class CalendarDayViewModel
    {
        public DateTime Date { get; set; }

        public string DayNumber =>
            Date.Day.ToString();

        public string DayName =>
            Date.ToString("ddd");

        public bool IsCurrentMonth { get; set; }

        public bool IsToday { get; set; }

        public bool IsWeekend { get; set; }

        public string Status { get; set; } = string.Empty;

        public string StatusClass { get; set; } = string.Empty;

        public string Time { get; set; } = string.Empty;

        public string EffectiveTime { get; set; } = string.Empty;

        public string LeaveType { get; set; } = string.Empty;

        public string ApprovalStatus { get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;
    }


    public class LeaveBalanceViewModel
    {
        public string LeaveType { get; set; } = string.Empty;

        public decimal Opening { get; set; }

        public decimal Credit { get; set; }

        public decimal Used { get; set; }

        public decimal Balance { get; set; }
    }


    public class ApprovalSummaryViewModel
    {
        public string Event { get; set; } = string.Empty;

        public string Approved { get; set; } = "00:00";

        public string Pending { get; set; } = "00:00";
    }


    public class HolidayViewModel
    {
        public DateTime Date { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}