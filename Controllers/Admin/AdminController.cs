using Microsoft.AspNetCore.Mvc;

namespace HRMS_Foxlink.Controllers.Admin
{
    public class AdminController : Controller
    {
        public IActionResult PunchRawData()
        {
            return View();
        }

        public IActionResult LeaveApply()
        {
            return View();
        }

        public IActionResult EmployeeRequest()
        {
            return View();
        }

        public IActionResult EmployeeLeaves()
        {
            return View();
        }
    }
}
