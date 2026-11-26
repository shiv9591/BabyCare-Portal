
using Core;
using Infra;
using Infra.Dto;
using Infra.Repositories.Class;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class ArticleController : Controller
    {
        private readonly CompanyContext cntx;
        IArticleRepo repo;

        public ArticleController(CompanyContext cntx,IArticleRepo repo)
        {
            this.cntx = cntx;
            this.repo = repo;
        }


        public async Task<IActionResult> Index(int? categoryId)
        {
            // Get all articles
            var articles = await repo.GetAll();

            // Filter articles by category
            if (categoryId.HasValue)
            {
                articles = articles
                    .Where(a => a.ArticleCategoryID == categoryId.Value)
                    .ToList();
            }

            // Calculate article IDs
            var articleIds = articles
                .Select(a => a.ArticleID)
                .ToList();

            // Calculate average rating and rating count
            var ratings = await cntx.ArticleRatings
                .Where(r => articleIds.Contains(r.ArticleID))
                .GroupBy(r => r.ArticleID)
                .Select(g => new
                {
                    ArticleID = g.Key,
                    AverageRating = g.Average(r => (double)r.Rating),
                    RatingCount = g.Count()
                })
                .ToListAsync();

            // Map articles to DTO
            var result = articles.Select(a =>
            {
                var rating = ratings.FirstOrDefault(
                    r => r.ArticleID == a.ArticleID);

                return new ArticleDto
                {
                    ArticleID = a.ArticleID,
                    ArticleTitle = a.ArticleTitle,
                    ArticleTitleDesc = a.ArticleTitleDesc,
                    ArticleCategoryName = a.ArticleCategory.ArticleCategoryName,
                    PhotoPathFile = a.PhotoPathFile,
                    ExpertID = a.ExpertID,

                    AverageRating = rating?.AverageRating ?? 0,
                    RatingCount = rating?.RatingCount ?? 0
                };
            }).ToList();

            return View(result);
        }



        [HttpGet]
        public async Task<IActionResult> Rate(int articleId, int rating)
        {
            // Validate rating
            if (rating < 1 || rating > 5)
            {
                return BadRequest("Rating must be between 1 and 5.");
            }

            // Get logged-in user
            var userIdString = HttpContext.Session.GetString("UserID");

            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("SignIn", "ManageUser",
                    new { area = "" });
            }

            if (!int.TryParse(userIdString, out int userId))
            {
                return BadRequest("Invalid user.");
            }

            // Check whether article exists
            var article = await cntx.Articles
                .FirstOrDefaultAsync(a => a.ArticleID == articleId);

            if (article == null)
            {
                return NotFound("Article not found.");
            }

            // Check whether this user has already rated this article
            var existingRating = await cntx.ArticleRatings
                .FirstOrDefaultAsync(r =>
                    r.ArticleID == articleId &&
                    r.UserID == userId);

            if (existingRating != null)
            {
                // Update existing rating
                existingRating.Rating = rating;
            }
            else
            {
                // Insert new rating
                var articleRating = new ArticleRating
                {
                    ArticleID = articleId,
                    UserID = userId,
                    Rating = rating
                };

                cntx.ArticleRatings.Add(articleRating);
            }

            await cntx.SaveChangesAsync();

            return RedirectToAction("Index","Article");
        }

        //Details

        public async Task<IActionResult> Details(long id)
          {
            var article = await cntx.Articles
                .Include(a => a.ArticleCategory)
                .Include(a => a.Expert)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.ArticleID == id);

            if (article == null)
            {
                return NotFound();
            }

            return View(article);
        }

        [HttpGet]
        public async Task<IActionResult> GetExpertInfo(int expertId)
        {
            var expert = await cntx.Experts
                .AsNoTracking()
                .Where(e => e.ExpertID == expertId && e.IsActive)
                .Select(e => new
                {
                    name = e.FirstName + " " + e.LastName,
                    email = e.EmailID,
                    mobile = e.MobileNo,
                    address = e.Address,
                    description = e.ProfileDescription
                })
                .FirstOrDefaultAsync();

            if (expert == null)
            {
                return NotFound();
            }

            return Json(expert);
        }
    }
}
