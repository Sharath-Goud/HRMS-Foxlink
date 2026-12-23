
using System;
using System.Collections.Generic;

namespace HRMS_Foxlink.Models.Employee
{
    public class AttendanceViewModel
    {
        public DateTime FromDate { get; set; } =
            new DateTime(2026, 12, 1);

        public DateTime ToDate { get; set; } =
            new DateTime(2026, 12, 31);

        public string? SelectedEmployeeId { get; set; }

        public string? SelectedCategory { get; set; }

        public string? SearchText { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalRecords { get; set; }

        public int TotalPages =>
            (int)Math.Ceiling((double)TotalRecords / PageSize);

        public List<AttendanceEmployeeOption> Employees { get; set; } = new();

        public List<AttendanceCategoryOption> Categories { get; set; } = new();

        public List<AttendanceShiftOption> Shifts { get; set; } = new();

        public List<AttendanceRecordViewModel> AttendanceRecords { get; set; } = new();

        public bool IsAllEmployees { get; set; }

        public string? Message { get; set; }
    }

    public class AttendanceEmployeeOption
    {
        public string EmployeeId { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public string DisplayName => $"{EmployeeId} - {EmployeeName}";
    }

    public class AttendanceCategoryOption
    {
        public string CategoryId { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;
    }

    public class AttendanceShiftOption
    {
        public string ShiftCode { get; set; } = string.Empty;

        public string ShiftName { get; set; } = string.Empty;
    }

    public class AttendanceRecordViewModel
    {
        public int Id { get; set; }

        public string EmployeeId { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public string Day { get; set; } = string.Empty;

        public DateTime? InDate { get; set; }

        public string? InTime { get; set; }

        public DateTime? OutDate { get; set; }

        public string? OutTime { get; set; }

        public string? Duration { get; set; }

        public string? OT { get; set; }

        public string? OTC { get; set; }

        public string? Late { get; set; }

        public string? Early { get; set; }

        public string? Shift { get; set; }

        public string? ChangeShift { get; set; }

        public string? Status { get; set; }

        public bool IsLocked { get; set; }
    }
}
