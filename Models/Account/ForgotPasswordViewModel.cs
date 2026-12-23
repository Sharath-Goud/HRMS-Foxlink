
using System.ComponentModel.DataAnnotations;

namespace HRMS_Foxlink.Models.Account
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Please enter your Employee ID.")]
        [Display(Name = "Employee ID")]
        public string EmployeeId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the last 4 digits of Aadhaar.")]
        [RegularExpression(@"^\d{4}$",
            ErrorMessage = "Enter exactly 4 digits.")]
        [Display(Name = "Last 4 digits of Aadhaar")]
        public string AadhaarLast4 { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your new password.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must contain at least 8 characters.")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [Required(ErrorMessage = "Please confirm your new password.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword),
            ErrorMessage = "New Password and Confirm Password do not match.")]
        public string? ConfirmPassword { get; set; }

        public bool IsIdentityVerified { get; set; }

        public string? Message { get; set; }
    }
}
