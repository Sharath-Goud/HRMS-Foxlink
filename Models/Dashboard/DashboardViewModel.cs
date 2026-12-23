namespace HRMS_Foxlink.Models.Dashboard
{
    public class DashboardViewModel
    {
        public string EmployeeName { get; set; } =
            "SHARATH GOUD";

        public string EmployeeInitials { get; set; } =
            "SG";

        public DateTime CurrentDate { get; set; } =
            DateTime.Now;

        public DashboardSummaryViewModel Summary { get; set; }
            = new();

        public List<QuickActionViewModel> QuickActions { get; set; }
            = new();

        public AttendanceOverviewViewModel Attendance { get; set; }
            = new();

        public List<LeaveTrendViewModel> LeaveTrend { get; set; }
            = new();

        public List<DashboardMenuItemViewModel> MenuItems { get; set; }
            = new();
    }


    public class DashboardSummaryViewModel
    {
        public int TotalEmployees { get; set; }

        public int TotalEmployeesChange { get; set; }

        public int TodayAttendance { get; set; }

        public decimal AttendancePercentage { get; set; }

        public int OnLeaveToday { get; set; }

        public decimal LeavePercentage { get; set; }

        public int PendingApprovals { get; set; }
    }


    public class QuickActionViewModel
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Icon { get; set; } = string.Empty;

        public string ColorClass { get; set; } = string.Empty;

        public string Link { get; set; } = "#";

        public string? Badge { get; set; }
    }

    public class AttendanceOverviewViewModel
    {
        public int Present { get; set; }

        public decimal PresentPercentage { get; set; }

        public int OnLeave { get; set; }

        public decimal OnLeavePercentage { get; set; }

        public int Absent { get; set; }

        public decimal AbsentPercentage { get; set; }

        public int TotalEmployees { get; set; }
    }

    public class LeaveTrendViewModel
    {
        public string Month { get; set; } = string.Empty;

        public int LeaveCount { get; set; }
    }

    public class DashboardMenuItemViewModel
    {
        public string Title { get; set; } = string.Empty;

        public string Icon { get; set; } = string.Empty;

        public string Link { get; set; } = "#";

        public bool HasChildren { get; set; }

        public bool IsActive { get; set; }

        public List<DashboardSubMenuItemViewModel> Children
        {
            get
            {
                return Title switch
                {
                    "Employee" => new List<DashboardSubMenuItemViewModel>
                    {
                        new DashboardSubMenuItemViewModel
                        {
                            Title = "Attendance",
                            Icon = "circle",
                            Link = "/Employee/Attendance"
                        },

                        new DashboardSubMenuItemViewModel
                        {
                            Title = "Calendar",
                            Icon = "circle",
                            Link = "/Employee/Calendar"
                        },

                        new DashboardSubMenuItemViewModel
                        {
                            Title = "Profile",
                            Icon = "circle",
                            Link = "/Employee/Profile"
                        }
                    },

                    _ => new List<DashboardSubMenuItemViewModel>()
                };
            }
        }
    }

    public class DashboardSubMenuItemViewModel
    {
        public string Title { get; set; } = string.Empty;

        public string Icon { get; set; } = "circle";

        public string Link { get; set; } = "#";

        public bool IsActive { get; set; }
    }
}