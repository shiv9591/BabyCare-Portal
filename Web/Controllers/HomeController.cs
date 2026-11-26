using Core;
using Infra;
using Infra.Dto;
using Infra.Repositories.Class;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class HomeController : Controller
    {

        IUserRepo urepo;
        IProductRepo prepo;
        CompanyContext cntx;

        public HomeController(IUserRepo repo, IProductRepo prepo,CompanyContext cntx)
        {
            this.urepo = repo;
            this.prepo = prepo;
            this.cntx = cntx;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> GetProducts(Int64 catid = 0, string search = "")
        {
         
            IEnumerable<Product> res;
            if (catid == 0)
            {
                 res = await this.prepo.Getall();                
            }
            else
            {
                 res = await this.prepo.GetByCategory(catid);
               
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                res = res.Where(p => p.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase));
            }


            var productIds = res.Select(p => p.ProductID).ToList();

            // Calculate average rating and rating count
            var ratings = await cntx.ProductRatings
                .Where(r => productIds.Contains(r.ProductID))
                .GroupBy(r => r.ProductID)
                .Select(g => new
                {
                    ProductID = g.Key,
                    AverageRating = g.Average(r => (double)r.Rating),
                    RatingCount = g.Count()
                })
                .ToListAsync();

            // Assign the calculated values to each product
            foreach (var product in res)
            {
                var rating = ratings.FirstOrDefault(
                    r => r.ProductID == product.ProductID);

                if (rating != null)
                {
                    product.AverageRating = rating.AverageRating;
                    product.RatingCount = rating.RatingCount;
                }
                else
                {
                    product.AverageRating = 0;
                    product.RatingCount = 0;
                }
            }
            return View(res);
        }
        //[HttpGet]
        //public IActionResult Rate(long productId, int rating)
        //{
        //    if (rating < 1 || rating > 5)
        //    {
        //        return BadRequest("Rating must be between 1 and 5.");
        //    }

        //    var model = new ProductRating
        //    {
        //        ProductID = productId,
        //        Rating=(RatingEnum)rating
        //    };

        //    return View(model);
        //}
 
    }
}
