using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class ManageStoreController : Controller
    {
          IStoreRepo repo;
        public ManageStoreController(IStoreRepo repo)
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


            if (!ModelState.IsValid)
                return View(rec);

            var res = await repo.Login(rec);

            if (res != null && res.IsLoggedIn)
            {
                HttpContext.Session.SetString(
                    "StoreID",
                    res.LoggedInStoreId.ToString()
                );

                HttpContext.Session.SetString(
                    "StoreName",
                    res.LoggedInName.ToString()
                );

                return RedirectToAction(
                    "Index",
                    "StoreHome",
                    new { area = "StoreArea" }
                );

       //
            }
            ModelState.AddModelError("", "Invalid Email or Password");
            return View(rec);
        
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto rec)
        {
            if (ModelState.IsValid)
            {
                var res = await repo.Login(rec);
                if (res != null && res.IsLoggedIn)
                {
                    HttpContext.Session.SetString("StoreID", res.LoggedInStoreId.ToString());

                    HttpContext.Session.SetString("StoreName", res.LoggedInName.ToString());

                    return RedirectToAction("Index", "StoreHome", new { area = "StoreArea" });

                }
                else
                {
                    ModelState.AddModelError("", "Invalid Email or Password");
                    return View(rec);
                }
            }
            return View(rec);
        }

        public IActionResult LogOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}

