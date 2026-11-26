using Infra;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Web.ViewComponents
{
    public class SolutionVC : ViewComponent
    {
        CompanyContext cntx;

        public SolutionVC(CompanyContext cntx)
        {
            this.cntx = cntx;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = HttpContext.Session.GetString("UserID");

            if (string.IsNullOrEmpty(userId))
            {
                return Content("Please Login First.");
            }

            long uid = Convert.ToInt64(userId);

            var queries = await cntx.ExpertQuerys
                .Include(q => q.QuerySolutions)
                .Where(q => q.UserID == uid)
                .OrderByDescending(q => q.ExpertQueryID)
                .ToListAsync();

            return View(queries);
        }
    }
}