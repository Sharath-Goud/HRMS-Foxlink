using HRMS_Foxlink.Models.Employee;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HRMS_Foxlink.Controllers
{
    public class EmployeeController : Controller
    {
        // =========================================================
        // EMPLOYEE CALENDAR
        // =========================================================

        [HttpGet]
        public IActionResult Calendar(
            int? year,
            int? month,
            string? employeeId)
        {
            var selectedDate = new DateTime(
                year ?? DateTime.Today.Year,
                month ?? DateTime.Today.Month,
                1);

            var model = BuildCalendar(
                selectedDate,
                employeeId ?? "2063894");

            return View(model);
        }


        // =========================================================
        // BUILD CALENDAR
        // =========================================================

        private EmployeeCalendarViewModel BuildCalendar(
            DateTime selectedMonth,
            string employeeId)
        {
            var model = new EmployeeCalendarViewModel
            {
                EmployeeName = "SHARATH GOUD",
                EmployeeInitials = "SG",
                SelectedMonth = selectedMonth
            };


            // =====================================================
            // EMPLOYEES
            // =====================================================

            model.Employees = new List<EmployeeOptionViewModel>
            {
                new EmployeeOptionViewModel
                {
                    EmployeeId = "2063894",
                    EmployeeName = "SHARATH GOUD"
                },

                new EmployeeOptionViewModel
                {
                    EmployeeId = "2063895",
                    EmployeeName = "P SUNIL"
                },

                new EmployeeOptionViewModel
                {
                    EmployeeId = "2063896",
                    EmployeeName = "RAMESH KUMAR"
                },

                new EmployeeOptionViewModel
                {
                    EmployeeId = "2063897",
                    EmployeeName = "PRIYA S"
                }
            };


            // =====================================================
            // LEAVE BALANCE
            // =====================================================

            model.LeaveBalances = new List<LeaveBalanceViewModel>
            {
                new LeaveBalanceViewModel
                {
                    LeaveType = "Casual Leave",
                    Opening = 2.00m,
                    Credit = 0.00m,
                    Used = 2.00m,
                    Balance = 0.00m
                },

                new LeaveBalanceViewModel
                {
                    LeaveType = "Sick Leave",
                    Opening = 0.50m,
                    Credit = 0.00m,
                    Used = 0.00m,
                    Balance = 0.50m
                },

                new LeaveBalanceViewModel
                {
                    LeaveType = "Privilege Leave",
                    Opening = 5.00m,
                    Credit = 1.50m,
                    Used = 1.00m,
                    Balance = 5.50m
                }
            };


            // =====================================================
            // APPROVAL SUMMARY
            // =====================================================

            model.ApprovalSummary = new List<ApprovalSummaryViewModel>
            {
                new ApprovalSummaryViewModel
                {
                    Event = "OT",
                    Approved = "00:00",
                    Pending = "00:00"
                },

                new ApprovalSummaryViewModel
                {
                    Event = "CompOff",
                    Approved = "00:00",
                    Pending = "00:00"
                },

                new ApprovalSummaryViewModel
                {
                    Event = "LateComing",
                    Approved = "00:48",
                    Pending = "00:00"
                },

                new ApprovalSummaryViewModel
                {
                    Event = "EarlyGoing",
                    Approved = "00:00",
                    Pending = "00:00"
                },

                new ApprovalSummaryViewModel
                {
                    Event = "NA",
                    Approved = "00:00",
                    Pending = "00:00"
                }
            };


            // =====================================================
            // HOLIDAYS
            // =====================================================

            model.Holidays = new List<HolidayViewModel>
            {
                new HolidayViewModel
                {
                    Date = new DateTime(selectedMonth.Year, 11, 3),
                    Name = "Diwali"
                }
            };


            // =====================================================
            // CALENDAR DAYS
            // =====================================================

            var firstDay = new DateTime(
                selectedMonth.Year,
                selectedMonth.Month,
                1);

            var lastDay = firstDay.AddMonths(1).AddDays(-1);

            // Sunday = 0
            int startOffset = (int)firstDay.DayOfWeek;

            var calendarStart = firstDay.AddDays(-startOffset);

            int totalCells = 42;

            for (int i = 0; i < totalCells; i++)
            {
                var date = calendarStart.AddDays(i);

                var day = new CalendarDayViewModel
                {
                    Date = date,

                    IsCurrentMonth =
                        date.Month == selectedMonth.Month,

                    IsToday =
                        date.Date == DateTime.Today,

                    IsWeekend =
                        date.DayOfWeek == DayOfWeek.Saturday ||
                        date.DayOfWeek == DayOfWeek.Sunday
                };


                if (!day.IsCurrentMonth)
                {
                    model.CalendarDays.Add(day);
                    continue;
                }


                // =================================================
                // WEEKENDS
                // =================================================

                if (day.IsWeekend)
                {
                    day.Status = "WeekOff";
                    day.StatusClass = "weekoff";
                    day.Remarks = "Weekly Off";
                    model.WeekOffDays++;
                }


                // =================================================
                // SAMPLE WORKING DAYS
                // =================================================

                else
                {
                    day.Status = "Present";
                    day.StatusClass = "present";

                    day.Time = "07:40 - 18:01";

                    day.EffectiveTime = "Effective: 10:21";

                    day.Remarks = "Validation Completed";

                    model.PresentDays++;
                    model.TotalWorkingDays++;
                }


                // =================================================
                // SAMPLE LEAVE
                // =================================================

                if (date.Day == 3)
                {
                    day.Status = "Casual Leave";
                    day.StatusClass = "leave";

                    day.Time = "Full Day - Approved";

                    day.EffectiveTime = string.Empty;

                    day.LeaveType = "Casual Leave";

                    day.ApprovalStatus = "Approved";

                    day.Remarks = "Validation Completed";

                    model.LeaveDays++;
                }


                // =================================================
                // SAMPLE MIS PUNCH
                // =================================================

                if (date.Day == 4)
                {
                    day.Status = "Mis Punch";
                    day.StatusClass = "mispunch";

                    day.Time = "First Half - Approved";

                    day.EffectiveTime = "Effective: 10:06";

                    day.Remarks = "Validation Completed";
                }


                // =================================================
                // SAMPLE LATE
                // =================================================

                if (date.Day == 23)
                {
                    day.Status = "Late Coming";
                    day.StatusClass = "late";

                    day.Time = "08:48 - 18:01";

                    day.EffectiveTime = "Effective: 09:13";

                    day.Remarks = "Late: 00:48";
                }


                // =================================================
                // HOLIDAY
                // =================================================

                var holiday = model.Holidays.FirstOrDefault(
                    x => x.Date.Date == date.Date);

                if (holiday != null)
                {
                    day.Status = holiday.Name;
                    day.StatusClass = "holiday";
                    day.Remarks = "Company Holiday";
                }


                model.CalendarDays.Add(day);
            }


            model.AbsentDays =
                model.TotalWorkingDays -
                model.PresentDays;


            return model;
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var employeeId =
                User.FindFirst("EmployeeId")?.Value ??
                User.FindFirst("EmployeeID")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                "2063894";

            var employeeName =
                User.FindFirst("EmployeeName")?.Value ??
                User.FindFirst(ClaimTypes.Name)?.Value ??
                "SHARATH GOUD";

            var email =
                User.FindFirst(ClaimTypes.Email)?.Value ??
                User.FindFirst("Email")?.Value ??
                "";

            var phone =
                User.FindFirst("PhoneNumber")?.Value ??
                User.FindFirst("Mobile")?.Value ??
                "";

            var employeeInitials = GetInitials(employeeName);

            var model = new EmpProfileViewModal
            {
                EmployeeId = employeeId,
                EmployeeName = employeeName,
                EmployeeInitials = employeeInitials,

                Email = email,
                PhoneNumber = phone,

                Emp_Status = "Active",

                PayGroup = "IDL",
                AssociateCode = employeeId,

                Department = "Engineering",
                Section = "Foxlink",
                Reside = "India",

                JobSerial = "-",
                JobPosition = "Software Engineer",
                JobName = "Software Engineer",
                JobTitle = "Assistant Software Engineer",

                SalaryGrade = "-",

                Education = "Bachelor",
                Graduate = "Yes",

                Nationality = "Indian",

                BloodGroup = "-",

                Gender = "-",
                DateOfBirth = "-",

                JoiningDate = "-",
                DateOfLeaving = "-",

                Address = "-",
                City = "-",
                State = "-",
                Country = "India",

                EmergencyContactName = "-",
                EmergencyContactRelation = "-",
                EmergencyContactPhone = "-",

                Language = "English, Telugu",
                Drive = "Car, Bike"
            };

            return View(model);
        }

        private static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "U";
            }

            var parts = name
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length >= 2)
            {
                return $"{parts[0][0]}{parts[^1][0]}".ToUpper();
            }

            return name.Length >= 2
                ? name[..2].ToUpper()
                : name.ToUpper();
        }


        [HttpGet]
        public IActionResult Attendance(
            DateTime? fromDate,
            DateTime? toDate,
            string? employeeId,
            string? category,
            string? search,
            int page = 1,
            int pageSize = 10)
        {
            var model = new AttendanceViewModel
            {
                FromDate = fromDate ?? new DateTime(2026, 12, 1),
                ToDate = toDate ?? new DateTime(2026, 12, 31),
                SelectedEmployeeId = employeeId,
                SelectedCategory = category,
                SearchText = search,
                PageNumber = Math.Max(page, 1),
                PageSize = pageSize > 0 ? Math.Min(pageSize, 100) : 10
            };

            // EMPLOYEE DROPDOWN

            model.Employees = new List<AttendanceEmployeeOption>
    {
        new AttendanceEmployeeOption
        {
            EmployeeId = "2063907",
            EmployeeName = "G SHARATH GOUD"
        },
        new AttendanceEmployeeOption
        {
            EmployeeId = "2063894",
            EmployeeName = "SHARATH GOUD"
        },
        new AttendanceEmployeeOption
        {
            EmployeeId = "2063895",
            EmployeeName = "P SUNIL"
        },
        new AttendanceEmployeeOption
        {
            EmployeeId = "2063896",
            EmployeeName = "RAMESH KUMAR"
        },
        new AttendanceEmployeeOption
        {
            EmployeeId = "2063897",
            EmployeeName = "PRIYA S"
        }
    };

            // CATEGORY DROPDOWN

            model.Categories = new List<AttendanceCategoryOption>
    {
        new AttendanceCategoryOption
        {
            CategoryId = "AB",
            CategoryName = "Absent"
        },
        new AttendanceCategoryOption
        {
            CategoryId = "W",
            CategoryName = "Week Off"
        },
        new AttendanceCategoryOption
        {
            CategoryId = "LOP",
            CategoryName = "Loss Of Pay"
        }
    };

            // SHIFT DROPDOWN

            model.Shifts = new List<AttendanceShiftOption>
    {
        new AttendanceShiftOption
        {
            ShiftCode = "GS",
            ShiftName = "General Shift"
        },
        new AttendanceShiftOption
        {
            ShiftCode = "A13",
            ShiftName = "A13 Shift"
        },
        new AttendanceShiftOption
        {
            ShiftCode = "B13",
            ShiftName = "B13 Shift"
        },
        new AttendanceShiftOption
        {
            ShiftCode = "A11",
            ShiftName = "A11 Shift"
        }
    };

            // DUMMY ATTENDANCE RECORDS

            var allRecords = new List<AttendanceRecordViewModel>
    {
        new AttendanceRecordViewModel
        {
            Id = 1,
            EmployeeId = "2063907",
            EmployeeName = "G SHARATH GOUD",
            Day = "MON",
            InDate = new DateTime(2026, 12, 7),
            InTime = "-",
            OutDate = new DateTime(2026, 12, 7),
            OutTime = "-",
            Duration = "-",
            OT = "-",
            OTC = "-",
            Late = "-",
            Early = "-",
            Shift = "GS",
            Status = "AB",
            IsLocked = false
        },
        new AttendanceRecordViewModel
        {
            Id = 2,
            EmployeeId = "2063907",
            EmployeeName = "G SHARATH GOUD",
            Day = "SUN",
            InDate = new DateTime(2026, 12, 6),
            InTime = "-",
            OutDate = new DateTime(2026, 12, 6),
            OutTime = "-",
            Duration = "-",
            OT = "-",
            OTC = "-",
            Late = "-",
            Early = "-",
            Shift = "GS",
            Status = "W",
            IsLocked = true
        },
        new AttendanceRecordViewModel
        {
            Id = 3,
            EmployeeId = "2063907",
            EmployeeName = "G SHARATH GOUD",
            Day = "SAT",
            InDate = new DateTime(2026, 12, 5),
            InTime = "-",
            OutDate = new DateTime(2026, 12, 5),
            OutTime = "-",
            Duration = "-",
            OT = "-",
            OTC = "-",
            Late = "-",
            Early = "-",
            Shift = "GS",
            Status = "W",
            IsLocked = true
        },
        new AttendanceRecordViewModel
        {
            Id = 4,
            EmployeeId = "2063907",
            EmployeeName = "G SHARATH GOUD",
            Day = "FRI",
            InDate = new DateTime(2026, 12, 4),
            InTime = "-",
            OutDate = new DateTime(2026, 12, 4),
            OutTime = "-",
            Duration = "-",
            OT = "-",
            OTC = "-",
            Late = "-",
            Early = "-",
            Shift = "GS",
            Status = "AB",
            IsLocked = false
        },
        new AttendanceRecordViewModel
        {
            Id = 5,
            EmployeeId = "2063907",
            EmployeeName = "G SHARATH GOUD",
            Day = "THU",
            InDate = new DateTime(2026, 12, 3),
            InTime = "-",
            OutDate = new DateTime(2026, 12, 3),
            OutTime = "-",
            Duration = "-",
            OT = "-",
            OTC = "-",
            Late = "-",
            Early = "-",
            Shift = "GS",
            Status = "AB",
            IsLocked = false
        },
        new AttendanceRecordViewModel
        {
            Id = 6,
            EmployeeId = "2063907",
            EmployeeName = "G SHARATH GOUD",
            Day = "WED",
            InDate = new DateTime(2026, 12, 2),
            InTime = "-",
            OutDate = new DateTime(2026, 12, 2),
            OutTime = "-",
            Duration = "-",
            OT = "-",
            OTC = "-",
            Late = "-",
            Early = "-",
            Shift = "GS",
            Status = "LOP",
            IsLocked = false
        },
        new AttendanceRecordViewModel
        {
            Id = 7,
            EmployeeId = "2063907",
            EmployeeName = "G SHARATH GOUD",
            Day = "TUE",
            InDate = new DateTime(2026, 12, 1),
            InTime = "-",
            OutDate = new DateTime(2026, 12, 1),
            OutTime = "-",
            Duration = "-",
            OT = "-",
            OTC = "-",
            Late = "-",
            Early = "-",
            Shift = "GS",
            Status = "LOP",
            IsLocked = false
        }
    };

            // DATE FILTER

            var filteredRecords = allRecords
                .Where(x =>
                    x.InDate.HasValue &&
                    x.InDate.Value.Date >= model.FromDate.Date &&
                    x.InDate.Value.Date <= model.ToDate.Date)
                .ToList();

            // EMPLOYEE FILTER

            if (!string.IsNullOrWhiteSpace(employeeId))
            {
                filteredRecords = filteredRecords
                    .Where(x => x.EmployeeId == employeeId)
                    .ToList();
            }

            // CATEGORY FILTER

            if (!string.IsNullOrWhiteSpace(category))
            {
                filteredRecords = filteredRecords
                    .Where(x => x.Status == category)
                    .ToList();
            }

            // SEARCH FILTER

            if (!string.IsNullOrWhiteSpace(search))
            {
                filteredRecords = filteredRecords
                    .Where(x =>
                        x.EmployeeId.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        x.EmployeeName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        (x.Status ?? "").Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // PAGINATION

            model.TotalRecords = filteredRecords.Count;

            model.AttendanceRecords = filteredRecords
                .OrderByDescending(x => x.InDate)
                .Skip((model.PageNumber - 1) * model.PageSize)
                .Take(model.PageSize)
                .ToList();

            return View(model);
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new EmployeeLeaveViewModel
            {
                EmployeeId = "2063907",
                EmployeeName = "G SHARATH GOUD",

                LeaveRecords = new List<EmployeeLeaveRecordViewModel>
                {
                    new EmployeeLeaveRecordViewModel
                    {
                        RequestId = "LV-2026-001",
                        LeaveType = "Casual Leave",
                        FromDate = new DateTime(2026, 11, 30),
                        ToDate = new DateTime(2026, 11, 30),
                        TotalDays = 1,
                        AppliedDate = new DateTime(2026, 11, 25),
                        Status = "Approved",
                        Approver = "HR Manager",
                        Remarks = "Approved for personal work."
                    },
                    new EmployeeLeaveRecordViewModel
                    {
                        RequestId = "LV-2026-002",
                        LeaveType = "Sick Leave",
                        FromDate = new DateTime(2026, 12, 3),
                        ToDate = new DateTime(2026, 12, 4),
                        TotalDays = 2,
                        AppliedDate = new DateTime(2026, 12, 2),
                        Status = "Rejected",
                        Approver = "Department Manager",
                        Remarks = "Insufficient supporting details."
                    },
                    new EmployeeLeaveRecordViewModel
                    {
                        RequestId = "LV-2026-003",
                        LeaveType = "Earned Leave",
                        FromDate = new DateTime(2026, 12, 15),
                        ToDate = new DateTime(2026, 12, 16),
                        TotalDays = 2,
                        AppliedDate = new DateTime(2026, 12, 8),
                        Status = "Pending",
                        Approver = "HR Manager",
                        Remarks = "Waiting for approval."
                    },
                    new EmployeeLeaveRecordViewModel
                    {
                        RequestId = "LV-2026-004",
                        LeaveType = "Casual Leave",
                        FromDate = new DateTime(2026, 10, 20),
                        ToDate = new DateTime(2026, 10, 20),
                        TotalDays = 1,
                        AppliedDate = new DateTime(2026, 10, 15),
                        Status = "Approved",
                        Approver = "Department Manager",
                        Remarks = "Approved."
                    },
                    new EmployeeLeaveRecordViewModel
                    {
                        RequestId = "LV-2026-005",
                        LeaveType = "Sick Leave",
                        FromDate = new DateTime(2026, 9, 12),
                        ToDate = new DateTime(2026, 9, 12),
                        TotalDays = 1,
                        AppliedDate = new DateTime(2026, 9, 11),
                        Status = "Rejected",
                        Approver = "HR Manager",
                        Remarks = "Leave request rejected."
                    }
                }
            };

            return View("EmployeeSelfService", model);
        }
    }
}