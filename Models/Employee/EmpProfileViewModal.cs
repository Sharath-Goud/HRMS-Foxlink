namespace HRMS_Foxlink.Models.Employee
{
    public class EmpProfileViewModal
    {
        public string EmployeeId { get; set; } = "";
        public string EmployeeName { get; set; } = "";
        public string EmployeeInitials { get; set; } = "";

        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";

        public string Gender { get; set; } = "";
        public string DateOfBirth { get; set; } = "";

        public string JoiningDate { get; set; } = "";
        public string DateOfLeaving { get; set; } = "";

        public string Emp_Status { get; set; } = "Active";

        public string PayGroup { get; set; } = "";
        public string AssociateCode { get; set; } = "";

        public string Department { get; set; } = "";
        public string Section { get; set; } = "";
        public string Reside { get; set; } = "";

        public string JobSerial { get; set; } = "";
        public string JobPosition { get; set; } = "";
        public string JobName { get; set; } = "";
        public string JobTitle { get; set; } = "";

        public string SalaryGrade { get; set; } = "";

        public string Education { get; set; } = "";
        public string Graduate { get; set; } = "";

        public string Nationality { get; set; } = "";
        public string BloodGroup { get; set; } = "";

        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public string State { get; set; } = "";
        public string Country { get; set; } = "";

        public string EmergencyContactName { get; set; } = "";
        public string EmergencyContactRelation { get; set; } = "";
        public string EmergencyContactPhone { get; set; } = "";

        public string Language { get; set; } = "";
        public string Drive { get; set; } = "";

        public string User { get; set; } = "";
        public int EmpId { get; set; }
    }
}