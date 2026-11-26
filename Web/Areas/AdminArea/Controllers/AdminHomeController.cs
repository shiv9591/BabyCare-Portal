using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Web.CustAuth;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    [AdminAuth]
    public class AdminHomeController : Controller
    {
        IAdminRepo repo;
        public AdminHomeController(IAdminRepo repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            
            return View();

        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
   
        public async Task<IActionResult> ChangePassword(ChangePasswordDto rec)
        {
            if (!ModelState.IsValid)
            {
                return View(rec);
            }

            var email = HttpContext.Session.GetString("EmailID");

            //Console.WriteLine("login email display or not = " + email);

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("SignIn","ManageAdmin",new { area = "" });
            }

            bool result = await repo.ChangePassword(email,rec.OldPassword,rec.NewPassword);

            if (!result)
            {
                ModelState.AddModelError(nameof(rec.OldPassword), "Old password is incorrect.");

                return View(rec);
            }

            ViewBag.Success = "Password changed successfully.";

            return View();
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("SignIn","ManageAdmin",new { area = "" });
        }
    }
}
