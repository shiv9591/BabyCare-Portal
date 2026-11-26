using Core;
using Infra;
using Microsoft.AspNetCore.Mvc;
using Shared;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class ProductRatingController : Controller
    {
        CompanyContext cntx;
        public ProductRatingController(CompanyContext cntx)
        {
            this.cntx = cntx;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Rate(long productId, int rating)
        {
            if (rating < 1 || rating > 5)
            {
                return BadRequest("Rating must be between 1 and 5.");
            }

            var model = new ProductRating
            {
                ProductID = productId,
                Rating = (RatingEnum)rating
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRating(ProductRating rec)
        {
            // Validate rating
            if ((int)rec.Rating < 1 || (int)rec.Rating > 5)
            {
                return BadRequest("Rating must be between 1 and 5.");
            }

            // Save rating to database
            cntx.ProductRatings.Add(rec);

            await cntx.SaveChangesAsync();

            TempData["Message"] = "Your rating submitted successfully!";

            // Redirect to product listing
            return RedirectToAction("GetProducts", "Home", new { area = "" });
        }


    }
}
