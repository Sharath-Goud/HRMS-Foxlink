
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using HRMS_Foxlink.Models.Account;

namespace HRMS_Foxlink.Controllers.Account
{
    public class AccountController : Controller
    {
        // STATIC EMPLOYEE DETAILS FOR TESTING

        private const string StaticEmployeeId = "2063907";
        private const string StaticAadhaarLast4 = "2766";
        private const string InitialPassword = "Shara@123";

        private static readonly DateOnly StaticJoiningDate =
                new DateOnly(2025, 12, 21);

        private static readonly DateOnly StaticDateOfBirth =
                new DateOnly(1995, 12, 10);

        // Password remains updated until application restart.

        private static string _currentPassword = InitialPassword;

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.EmployeeId == StaticEmployeeId &&
                model.Password == _currentPassword)
            {
                var today = DateOnly.FromDateTime(DateTime.Today);

                // BIRTHDAY CELEBRATION
                bool isBirthday =
                    today.Month == StaticDateOfBirth.Month &&
                    today.Day == StaticDateOfBirth.Day;

                TempData["ShowBirthday"] = isBirthday;
                TempData["BirthdayEmployeeName"] = "SHARATH GOUD";

                // WORK ANNIVERSARY CELEBRATION
                bool isWorkAnniversary =
                    today == StaticJoiningDate.AddYears(1);

                TempData["ShowWorkAnniversary"] = isWorkAnniversary;

                var claims = new List<Claim>
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        model.EmployeeId),

                    new Claim(
                        ClaimTypes.Name,
                        model.EmployeeId)
                };

                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = model.RememberMe
                    });

                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError(
                string.Empty,
                "Invalid Employee ID or Password.");

            return View(model);
        }

        // FORGOT PASSWORD - GET

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        // FORGOT PASSWORD - POST

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ForgotPassword(
            ForgotPasswordViewModel model,
            string operation)
        {
            // VERIFY EMPLOYEE DETAILS

            if (operation == "verify")
            {
                if (string.IsNullOrWhiteSpace(model.EmployeeId))
                {
                    ModelState.AddModelError(
                        nameof(model.EmployeeId),
                        "Please enter your Employee ID.");

                    return View(model);
                }

                if (string.IsNullOrWhiteSpace(model.AadhaarLast4) ||
                    !System.Text.RegularExpressions.Regex.IsMatch(
                        model.AadhaarLast4, @"^\d{4}$"))
                {
                    ModelState.AddModelError(
                        nameof(model.AadhaarLast4),
                        "Please enter exactly 4 Aadhaar digits.");

                    return View(model);
                }

                if (model.EmployeeId != StaticEmployeeId ||
                    model.AadhaarLast4 != StaticAadhaarLast4)
                {
                    model.IsIdentityVerified = false;
                    model.Message =
                        "Employee ID or Aadhaar details do not match.";

                    return View(model);
                }

                model.IsIdentityVerified = true;
                model.Message =
                    "Employee details verified successfully.";

                ModelState.Clear();

                return View(model);
            }

            // RESET PASSWORD

            if (operation == "reset")
            {
                // Verify identity again on the server.
                // Do not rely on a browser-side verification flag.

                if (model.EmployeeId != StaticEmployeeId ||
                    model.AadhaarLast4 != StaticAadhaarLast4)
                {
                    model.IsIdentityVerified = false;
                    model.NewPassword = null;
                    model.ConfirmPassword = null;

                    model.Message =
                        "Employee verification failed. Please verify again.";

                    return View(model);
                }

                if (string.IsNullOrWhiteSpace(model.NewPassword))
                {
                    model.IsIdentityVerified = true;

                    ModelState.AddModelError(
                        nameof(model.NewPassword),
                        "Please enter your new password.");

                    return View(model);
                }

                if (model.NewPassword.Length < 8)
                {
                    model.IsIdentityVerified = true;

                    ModelState.AddModelError(
                        nameof(model.NewPassword),
                        "Password must contain at least 8 characters.");

                    return View(model);
                }

                if (string.IsNullOrWhiteSpace(model.ConfirmPassword) ||
                    model.NewPassword != model.ConfirmPassword)
                {
                    model.IsIdentityVerified = true;

                    ModelState.AddModelError(
                        nameof(model.ConfirmPassword),
                        "New Password and Confirm Password do not match.");

                    return View(model);
                }

                // Update static password.

                _currentPassword = model.NewPassword;

                TempData["PasswordResetSuccess"] =
                    "Your password has been reset successfully. Please login with your new password.";

                return RedirectToAction("Login");
            }

            return RedirectToAction("ForgotPassword");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Account");
        }
    }
}
