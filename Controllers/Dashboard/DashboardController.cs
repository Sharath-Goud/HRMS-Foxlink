using HRMS_Foxlink.Models.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_Foxlink.Controllers
{
    public class DashboardController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = BuildDashboard();

            return View(model);
        }


        private DashboardViewModel BuildDashboard()
        {
            var model = new DashboardViewModel
            {

                EmployeeName =
                    "SHARATH GOUD",

                EmployeeInitials =
                    "SG",

                CurrentDate =
                    DateTime.Now
            };


            // =====================================================
            // SUMMARY
            // =====================================================

            model.Summary = new DashboardSummaryViewModel
            {
                TotalEmployees = 1248,

                TotalEmployeesChange = 2,

                TodayAttendance = 1186,

                AttendancePercentage = 95.0m,

                OnLeaveToday = 42,

                LeavePercentage = 3.4m,

                PendingApprovals = 12
            };


            // =====================================================
            // QUICK ACTIONS
            // =====================================================

            model.QuickActions = new List<QuickActionViewModel>
            {
                new QuickActionViewModel
                {
                    Title = "Employee Self-Service",

                    Description =
                        "Leaves Apply, Approvals and Reject Statuses.",

                    Icon = "person",

                    ColorClass = "blue",

                    Link = "/Employee/Index",

                    Badge = "NEW 1"
                },

                new QuickActionViewModel
                {
                    Title = "Manager Self-Service",

                    Description =
                        "Pending for Employee Leave Approvals.",

                    Icon = "people",

                    ColorClass = "green",

                    Link = "/AdminReports"
                },

                new QuickActionViewModel
                {
                    Title = "Information Hub",

                    Description =
                        "New Joinies, Birthday's, Work Anniversaries.",

                    Icon = "info",

                    ColorClass = "yellow",

                    Link = "/Reports"
                },

                new QuickActionViewModel
                {
                    Title = "Salary Process Flow",

                    Description =
                        "Attendance, Leaves, OverTime, Muster.",

                    Icon = "check",

                    ColorClass = "purple",

                    Link = "/PayRoll"
                },

                new QuickActionViewModel
                {
                    Title = "New User",

                    Description =
                        "Registration.",

                    Icon = "user-plus",

                    ColorClass = "pink",

                    Link = "/Account/Register"
                }
            };


            // =====================================================
            // ATTENDANCE
            // =====================================================

            model.Attendance = new AttendanceOverviewViewModel
            {
                Present = 1186,

                PresentPercentage = 95.0m,

                OnLeave = 42,

                OnLeavePercentage = 3.4m,

                Absent = 20,

                AbsentPercentage = 1.6m,

                TotalEmployees = 1248
            };


            // =====================================================
            // LEAVE TREND
            // =====================================================

            model.LeaveTrend = new List<LeaveTrendViewModel>
            {
                new LeaveTrendViewModel
                {
                    Month = "Jul 2026",
                    LeaveCount = 13
                },

                new LeaveTrendViewModel
                {
                    Month = "Aug 2026",
                    LeaveCount = 24
                },

                new LeaveTrendViewModel
                {
                    Month = "Sep 2026",
                    LeaveCount = 19
                },

                new LeaveTrendViewModel
                {
                    Month = "Oct 2026",
                    LeaveCount = 27
                },

                new LeaveTrendViewModel
                {
                    Month = "Nov 2026",
                    LeaveCount = 25
                },

                new LeaveTrendViewModel
                {
                    Month = "Dec 2026",
                    LeaveCount = 37
                }
            };


            // =====================================================
            // SIDEBAR
            // =====================================================

            model.MenuItems = new List<DashboardMenuItemViewModel>
            {
                new DashboardMenuItemViewModel
                {
                    Title = "Dashboard",
                    Icon = "house",
                    Link = "/Dashboard",
                    IsActive = true
                },

                new DashboardMenuItemViewModel
                {
                    Title = "Employee",
                    Icon = "people",
                    Link = "#",
                    HasChildren = true
                },

                new DashboardMenuItemViewModel
                {
                    Title = "AdminReports",
                    Icon = "bar-chart",
                    Link = "#",
                    HasChildren = true
                },

                new DashboardMenuItemViewModel
                {
                    Title = "HQ Integration",
                    Icon = "layers",
                    Link = "#",
                    HasChildren = true
                },

                new DashboardMenuItemViewModel
                {
                    Title = "PayRoll",
                    Icon = "cash-stack",
                    Link = "#",
                    HasChildren = true
                },

                new DashboardMenuItemViewModel
                {
                    Title = "Reports",
                    Icon = "file-earmark-text",
                    Link = "#",
                    HasChildren = true
                },

                new DashboardMenuItemViewModel
                {
                    Title = "Master",
                    Icon = "database",
                    Link = "#",
                    HasChildren = true
                },

                new DashboardMenuItemViewModel
                {
                    Title = "Training",
                    Icon = "mortarboard",
                    Link = "#",
                    HasChildren = true
                },

                new DashboardMenuItemViewModel
                {
                    Title = "Settings",
                    Icon = "gear",
                    Link = "#",
                    HasChildren = true
                }
            };


            return model;
        }
    }
}