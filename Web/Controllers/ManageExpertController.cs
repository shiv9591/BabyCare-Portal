using Core;
using Infra;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class ManageExpertController : Controller
    {
        IExpertRepo repo;
        CompanyContext cntx;

        public ManageExpertController(IExpertRepo repo, CompanyContext cntx)
        {
            this.repo = repo;
            this.cntx = cntx;
        }

        [HttpGet]
        public IActionResult Login()
        {
           
            if (HttpContext.Session.GetString("ExpertID") != null)
            {
                return RedirectToAction(
                    "Index",
                    "ExpertHome",
                    new { area = "ExpertArea" }
                );
            }

            return View();
        }

        [HttpPost]
      
        public async Task<IActionResult> Login(ExpertLoginDto rec)
        {
            if (!ModelState.IsValid)
            {
                return View(rec);
            }

            Expert expert = await repo.Login(
                rec.EmailID,
                rec.Password
            );

            if (expert == null)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid Email or Password"
                );

                return View(rec);
            }

            if (!expert.IsActive)
            {
                ModelState.AddModelError(
                    "",
                    "Your expert account is inactive."
                );

                return View(rec);
            }

            HttpContext.Session.SetString(
                "ExpertID",
                expert.ExpertID.ToString()
            );

            HttpContext.Session.SetString(
                "ExpertName",
                expert.FirstName + " " + expert.LastName
            );

            HttpContext.Session.SetString(
                "ExpertEmail",
                expert.EmailID
            );

            return RedirectToAction(
                "Index",
                "ExpertHome",
                new { area = "ExpertArea" }
            );
        }

        // [HttpGet]
        // public async Task<IActionResult> Edit(long id)
        // {
        //     string expertId =
        //         HttpContext.Session.GetString("ExpertID");

        //     if (string.IsNullOrEmpty(expertId))
        //     {
        //         return RedirectToAction("Login");
        //     }

        //     // Security:
        //     // Expert can edit only his own profile
        //     if (Convert.ToInt64(expertId) != id)
        //     {
        //         return RedirectToAction(
        //             "Index",
        //             "ExpertHome",
        //             new { area = "ExpertArea" }
        //         );
        //     }

        //     Expert expert = await repo.GetById(id);

        //     if (expert == null)
        //     {
        //         return NotFound();
        //     }

        //     return View(expert);
        // }

        //[HttpPost]

        // public async Task<IActionResult> Edit(Expert model)
        // {
        //     string expertId =
        //         HttpContext.Session.GetString("ExpertID");

        //     if (string.IsNullOrEmpty(expertId))
        //     {
        //         return RedirectToAction("Login");
        //     }

        //     // Security check
        //     if (Convert.ToInt64(expertId) != model.ExpertID)
        //     {
        //         return Unauthorized();
        //     }

        //     if (!ModelState.IsValid)
        //     {
        //         return View(model);
        //     }

        //     // Get existing record
        //     Expert existing =
        //         await repo.GetById(model.ExpertID);

        //     if (existing == null)
        //     {
        //         return NotFound();
        //     }

        //     existing.Expertphoto = model.Expertphoto;
        //     existing.FirstName = model.FirstName;
        //     existing.LastName = model.LastName;
        //     existing.Address = model.Address;
        //     existing.EmailID = model.EmailID;
        //     existing.MobileNo = model.MobileNo;
        //     existing.ProfileDescription = model.ProfileDescription;
        //     existing.IsActive = model.IsActive;

        //     await repo.Update(existing);

        //     HttpContext.Session.SetString(
        //         "ExpertName",
        //         existing.FirstName + " " + existing.LastName
        //     );

        //     HttpContext.Session.SetString(
        //         "ExpertEmail",
        //         existing.EmailID
        //     );

        //     return RedirectToAction(
        //         "Index",
        //         "ExpertHome",
        //         new { area = "ExpertArea" }
        //     );
        // }


        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            string expertId = HttpContext.Session.GetString("ExpertID");

            if (!long.TryParse(expertId, out long loggedInId))
            {
                return RedirectToAction("Login");
            }

            if (loggedInId != id)
            {
                return Unauthorized();
            }

            Expert expert = await repo.GetById(id);

            if (expert == null)
            {
                return NotFound();
            }

            return View(expert);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Expert model)
        {
            string expertId = HttpContext.Session.GetString("ExpertID");

            if (!long.TryParse(expertId, out long loggedInId))
            {
                return RedirectToAction("Login");
            }

            if (loggedInId != model.ExpertID)
            {
                return Unauthorized();
            }

            Expert existing = await repo.GetById(model.ExpertID);

            if (existing == null)
            {
                return NotFound();
            }

            // Password and existing photo are not edited here
            ModelState.Remove("Password");
            ModelState.Remove("Expertphoto");

            if (!ModelState.IsValid)
            {
                model.Expertphoto = existing.Expertphoto;
                return View(model);
            }

            existing.FirstName = model.FirstName;
            existing.LastName = model.LastName;
            existing.Address = model.Address;
            existing.EmailID = model.EmailID;
            existing.MobileNo = model.MobileNo;
            existing.ProfileDescription = model.ProfileDescription;

            // Photo Upload
            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                string folder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "ExpertPhotos"
                );

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fileName = Guid.NewGuid().ToString()
                    + Path.GetExtension(model.PhotoFile.FileName);

                string filePath = Path.Combine(folder, fileName);

                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    await model.PhotoFile.CopyToAsync(fs);
                }

                existing.Expertphoto = "/ExpertPhotos/" + fileName;
            }

            await repo.Update(existing);

            HttpContext.Session.SetString(
                "ExpertName",
                existing.FirstName + " " + existing.LastName
            );

            HttpContext.Session.SetString(
                "ExpertEmail",
                existing.EmailID
            );

            TempData["SuccessMessage"] = "Profile updated successfully!";

            return RedirectToAction("MyProfile", "ExpertHome",
                new { area = "ExpertArea" });
        }



        // =========================
        // DELETE GET
        // =========================

        [HttpGet]
        public async Task<IActionResult> Delete(long id)
        {
            string expertId =
                HttpContext.Session.GetString("ExpertID");

            // Not logged in
            if (string.IsNullOrEmpty(expertId))
            {
                return RedirectToAction("Login");
            }

            // Expert can delete only his own account
            if (Convert.ToInt64(expertId) != id)
            {
                return Unauthorized();
            }

            Expert expert = await repo.GetById(id);

            if (expert == null)
            {
                return NotFound();
            }

            return View(expert);
        }


        // =========================
        // DELETE POST
        // =========================

        [HttpPost]
      
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            string expertId =
                HttpContext.Session.GetString("ExpertID");

            // Not logged in
            if (string.IsNullOrEmpty(expertId))
            {
                return RedirectToAction("Login");
            }

            // Security check
            if (Convert.ToInt64(expertId) != id)
            {
                return Unauthorized();
            }

            Expert expert = await repo.GetById(id);

            if (expert == null)
            {
                return NotFound();
            }

            bool result = await repo.Delete(id);

            if (!result)
            {
                TempData["ErrorMessage"] =
                    "Unable to delete expert account.";

                return RedirectToAction(
                    "Index",
                    "ExpertHome",
                    new { area = "ExpertArea" }
                );
            }

            // Clear session after successful deletion
            HttpContext.Session.Clear();

            TempData["SuccessMessage"] =
                "Expert account deleted successfully.";

            return RedirectToAction(
                "Login",
                "ManageExpert"
            );
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("ExpertID");
            HttpContext.Session.Remove("ExpertName");
            HttpContext.Session.Remove("ExpertEmail");

            return RedirectToAction(
                "Login",
                "ManageExpert"
            );
        }


        // Registration


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Expert rec)
        {
            if (!ModelState.IsValid)
            {
                return View(rec);
            }

            // Check duplicate email
            List<Expert> experts = await repo.GetAll();


            if (experts.Any(x =>
                x.EmailID.Equals(rec.EmailID,
                StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(
                    "EmailID",
                    "Email already registered."
                );

                return View(rec);
            }

            // Check photo
            if (rec.PhotoFile == null || rec.PhotoFile.Length == 0)
            {
                ModelState.AddModelError(
                    "PhotoFile",
                    "Please upload your profile photo."
                );

                return View(rec);
            }


            // Upload folder
            string folder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "ExpertPhoto"
            );

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            // Generate unique filename
            string fileName = Guid.NewGuid().ToString()
                + Path.GetExtension(rec.PhotoFile.FileName);

            string filePath = Path.Combine(folder, fileName);

            // Save photo
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                await rec.PhotoFile.CopyToAsync(fs);
            }

            // Save relative path in database
            rec.Expertphoto = "/ExpertPhoto/" + fileName;

            rec.IsActive = true;

            // Set default values
            rec.IsActive = true;

            // Save expert in database
            bool result = await repo.Add(rec);
            if (result)
            {
                TempData["SuccessMessage"] =
                    "Registration successful! Please login.";

                return RedirectToAction("Login");
            }

            // Remove uploaded file if database save fails
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }


            ModelState.AddModelError(
                "",
                "Registration failed. Please try again."
            );

            return View(rec);

        }





        //public IActionResult Expert()
        //{
        //    var data = cntx.Experts
        //         .Select(e => new
        //          {
        //             Expert = e,
        //             QueryCount = cntx.QuerySolutions
        //             .Count(q => q.ExpertID == e.ExpertID)
        //          })
        //              .OrderByDescending(x => x.QueryCount)
        //              .ToList();

        //        ViewBag.QueryCount = data.Select(x => x.QueryCount).ToList();

        //        var experts = data.Select(x => x.Expert).ToList();

        //        return View(experts);



        //}

        public IActionResult Expert()
        {
            var data = cntx.Experts
                .Select(e => new Web.Models.ExpertViewModel
                {
                    Expert = e,

                    QueryCount = cntx.QuerySolutions
                        .Count(q => q.ExpertID == e.ExpertID)
                })
                .OrderByDescending(x => x.QueryCount)
                .ToList();

            return View(data);
        }
    }
}