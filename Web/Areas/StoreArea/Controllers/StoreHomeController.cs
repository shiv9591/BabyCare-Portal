using Core;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Web.CustAuth;

namespace Web.Areas.StoreArea.Controllers
{
    [Area("StoreArea")]
    [StoreAuth]
    public class StoreHomeController : Controller
    {
            IStoreRepo repo;
            public StoreHomeController(IStoreRepo repo)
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
                Int64 id = Convert.ToInt64(HttpContext.Session.GetString("StoreID"));
                var res = await repo.ChangePasswod(rec, id);
                ModelState.AddModelError("", res.Message);
                return View();
            }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("SignIn", "ManageStore", new { area = "" });
        }
    }
}
