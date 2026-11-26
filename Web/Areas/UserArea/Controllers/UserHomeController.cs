using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Web.Areas.UserArea.Controllers
{
    [Area("UserArea")]
    public class UserHomeController : Controller
    {
        IUserRepo repo;
        IOrderRepo orderrepo;
        public UserHomeController(IUserRepo repo, IOrderRepo orderrepo)
        {
            this.repo = repo;
            this.orderrepo = orderrepo;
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
            Int64 id = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
            var res = await repo.ChangePasswod(rec, id);
            ModelState.AddModelError("", res.Message);
            return View();
         }

        //[HttpGet ]
        //public IActionResult Ragistration()
        //{
        //    return View();
        //}

        public async Task<IActionResult> Details()
        {
            string userid = HttpContext.Session.GetString("UserID");

            if (userid == null)
            {
                return RedirectToAction("SignIn", "ManageUser",
                    new { area = "" });
            }

            long id = Convert.ToInt64(userid);

            var orders = await orderrepo.GetMyOrders(id);

            return View(orders);
        }


    }
}
