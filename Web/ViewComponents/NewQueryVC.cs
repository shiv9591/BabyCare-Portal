using Core;
using Infra;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Web.ViewComponents
{
    public class NewQueryVC : ViewComponent
    {
        private readonly CompanyContext cntx;

        public NewQueryVC(CompanyContext cntx)
        {
            this.cntx = cntx;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var queries = await cntx.ExpertQuerys
                .Include(q => q.Users)
                .Include(q => q.QuerySolutions)
                .Where(q => !q.QuerySolutions.Any())
                .OrderByDescending(q => q.ExpertQueryID)
                .ToListAsync();

            return View(queries);
        }
    }
}