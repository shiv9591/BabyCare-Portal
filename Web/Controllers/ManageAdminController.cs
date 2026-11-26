using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Web.CustAuth;

namespace Web.Controllers
{

    public class ManageAdminController : Controller
    {

        IAdminRepo repo;
        public ManageAdminController(IAdminRepo repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
    
        public async Task<IActionResult> SignIn(LoginDto rec)
        {
            if (ModelState.IsValid)
            {
                var res = await repo.Login(rec);

                if (res.IsLoggedIn)
                {
                    HttpContext.Session.SetString("AdminID", res.LoggedInAdminId.ToString());
                    HttpContext.Session.SetString("EmailID", rec.EmailID);

                    return RedirectToAction("Index", "AdminHome",
                        new { area = "AdminArea" });
                }

                ModelState.AddModelError("", res.Messege);
            }

            return View(rec);
        }
        //public async Task<IActionResult> SignIn(LoginDto rec)
        //{
        //    var res = await this.repo.Login(rec);
        //    if (ModelState.IsValid)
        //    {
        //        if (res.IsLoggedIn)
        //        {
        //            //   return Redirect("/StoreArea/StoreHome/Index");
        //            HttpContext.Session.SetString("EmailID", rec.EmailID);

        //            return RedirectToAction("Index", "AdminHome", new { area = "AdminArea" });
        //        }
        //    }
        //    ModelState.AddModelError("", res.Messege);
        //    return View(rec);
        //}



    }
}
