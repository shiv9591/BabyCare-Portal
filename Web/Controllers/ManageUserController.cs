using Core;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class ManageUserController : Controller
    {
        IUserRepo repo;

        public ManageUserController(IUserRepo repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            return View();
        }




        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> SignUp(UserSignUpDto rec)
        {
            if (ModelState.IsValid)
            {
                var res = await this.repo.SignUp(rec);
                if (res.IsSuccess)
                {
                    return RedirectToAction("SignIn");
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                    return View(rec);
                }
            }

            return View(rec);
        }


        [HttpGet]
        public IActionResult SignIn(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //[HttpPost]
        //public async Task<IActionResult> SignIn(LoginDto rec)
        //{

        //    if (ModelState.IsValid)
        //    {
        //        var res = await this.repo.SignIn(rec);
        //        if (res.IsLoggedIn)
        //        {

        //            HttpContext.Session.SetString("UserID", res.LoggedInUserId.ToString());
        //            HttpContext.Session.SetString("UserName", res.LoggedInName.ToString());

        //            string productId =  HttpContext.Session.GetString("ProductID");

        //            if (HttpContext.Session.GetString("ProductID") != null)
        //            {
        //                Int64 prodid =Convert.ToInt64(HttpContext.Session.GetString("ProductID"));
        //                string offerId =  HttpContext.Session.GetString("OfferID");

        //                Int64 offerid = 0;

        //                if (!string.IsNullOrEmpty(offerId))
        //                {
        //                    offerid =
        //                        Convert.ToInt64(offerId);
        //                }

        //                HttpContext.Session.Remove("ProductID");
        //                HttpContext.Session.Remove("OfferID");

        //                return RedirectToAction("AddToCart", "Cart", new { prodid = prodid, offerid = offerid });
        //            }
        //            else
        //            {
        //                return RedirectToAction("Index", "UserHome", new { area = "UserArea" });
        //            }
        //        }
        //        else
        //        {
        //            ModelState.AddModelError("", res.Messege);
        //        }
        //    }

        //    return View(rec);
        //}

        [HttpPost]

        public async Task<IActionResult> SignIn(LoginDto rec, string? returnUrl)
        {
            if (ModelState.IsValid)
            {
                var res = await this.repo.SignIn(rec);

                if (res.IsLoggedIn)
                {
                    HttpContext.Session.SetString(
                        "UserID",
                        res.LoggedInUserId.ToString()
                    );

                    HttpContext.Session.SetString(
                        "UserName",
                        res.LoggedInName.ToString()
                    );

                    // 1. Login zalyavar returnUrl asel tar tithe ja
                    if (!string.IsNullOrEmpty(returnUrl) &&
                        Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    // 2. Product cart madhye add karaycha asel
                    if (HttpContext.Session.GetString("ProductID") != null)
                    {
                        Int64 prodid = Convert.ToInt64(
                            HttpContext.Session.GetString("ProductID")
                        );

                        string? offerId =
                            HttpContext.Session.GetString("OfferID");

                        Int64 offerid = 0;

                        if (!string.IsNullOrEmpty(offerId))
                        {
                            offerid = Convert.ToInt64(offerId);
                        }

                        HttpContext.Session.Remove("ProductID");
                        HttpContext.Session.Remove("OfferID");

                        return RedirectToAction(
                            "AddToCart",
                            "Cart",
                            new
                            {
                                area = "",
                                prodid = prodid,
                                offerid = offerid
                            }
                        );
                    }

                    // 3. Default redirect
                    //return RedirectToAction(
                    //    "Index",
                    //    "UserHome",
                    //    new { area = "UserArea" }
                    //);
                    return RedirectToAction(
               "Index",
               "ExpertQuery",
               new { area = "" }
           );
                }
                else
                {
                    ModelState.AddModelError("", res.Messege);
                }
            }

            return View(rec);
        }


        [HttpGet]
        public IActionResult SignOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("SignIn");
        }

        [HttpGet]
       
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("SignIn", "ManageUser" , new { area = "" });
        }
    }
}
