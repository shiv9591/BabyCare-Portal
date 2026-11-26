using Infra;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Web.ViewComponents
{
    public class SolvedQueryVC : ViewComponent
    {
        private readonly ISolvedQueryRepo solvedRepo;

        public SolvedQueryVC(ISolvedQueryRepo solvedRepo)
        {
            this.solvedRepo = solvedRepo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var solutions = await solvedRepo.GetAll();

            var res = solutions
                .Where(s => !string.IsNullOrEmpty(s.QuerySolutionDesc))
                .OrderByDescending(s => s.QuerySolutionID)
                .ToList();

            return View(res);
        }
    }
}


