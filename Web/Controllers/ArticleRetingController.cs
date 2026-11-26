using Core;
using Infra;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class ArticleRetingController : Controller
    {
        CompanyContext cntx;

        public ArticleRetingController(CompanyContext cntx)
        {
            this.cntx = cntx;
        }
        public IActionResult Index()
        {
            return View();
        }

       
        [HttpGet]
        public async Task<IActionResult> Rate(long articleid, int rating)
        {
            if (rating < 1 || rating > 5)
            {
                return BadRequest("Rating must be between 1 and 5.");
            }

            var article = await cntx.Articles
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.ArticleID == articleid);

            if (article == null)
            {
                return NotFound("Article not found.");
            }

            var model = new ArticleRating
            {
                ArticleID = articleid,
                Rating = rating
            };

            ViewBag.ArticleTitle = article.ArticleTitle;

            return View(model);
        }


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> SaveRating(ArticleRating rec)
        //{
        //    // Validate rating
        //    if ((int)rec.Rating < 1 || (int)rec.Rating > 5)
        //    {
        //        return BadRequest("Rating must be between 1 and 5.");
        //    }


        //    // Save rating to database
        //    cntx.ArticleRatings.Add(rec);

        //    await cntx.SaveChangesAsync();

        //    TempData["Message"] = "Your rating submitted successfully!";

        //    // Redirect to product listing
        //    return RedirectToAction("Index", "Article", new { area = "" });
        //}



        // Save rating
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRating(ArticleRating rec)
        {
            // UserID is stored as a string in your session.
            string? userIdString = HttpContext.Session.GetString("UserID");

            if (!long.TryParse(userIdString, out long userId))
            {
                string returnUrl = Url.Action(
                    "Rate",
                    "ArticleReting",
                    new
                    {
                        articleid = rec.ArticleID,
                        rating = (int)rec.Rating
                    }) ?? "/ArticleReting/Rate";

                return RedirectToAction(
                    "SignIn",
                    "ManageUser",
                    new
                    {
                        area = "",
                        returnUrl = returnUrl
                    });
            }

            if ((int)rec.Rating < 1 || (int)rec.Rating > 5)
            {
                return BadRequest("Rating must be between 1 and 5.");
            }

            if (string.IsNullOrWhiteSpace(rec.FeedBack) ||
                rec.FeedBack.Length > 500)
            {
                ModelState.AddModelError(
                    nameof(rec.FeedBack),
                    "Feedback is required and cannot exceed 500 characters.");
            }

            var article = await cntx.Articles
                .FirstOrDefaultAsync(a => a.ArticleID == rec.ArticleID);

            if (article == null)
            {
                return NotFound("Article not found.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.ArticleTitle = article.ArticleTitle;
                return View("Rate", rec);
            }

            rec.UserID = userId;

            cntx.ArticleRatings.Add(rec);

            await cntx.SaveChangesAsync();

            TempData["Success"] =
                "Your article rating was submitted successfully!";

            return RedirectToAction(
                "Index",
                "Article",
                new { area = "" });
        }
    }
}

