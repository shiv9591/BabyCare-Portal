using Core;
using Infra;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Controllers
{
    public class ExpertQueryController : Controller
    {
        private readonly CompanyContext cntx;
        private readonly ISolvedQueryRepo solvedRepo;

        public ExpertQueryController(CompanyContext cntx, ISolvedQueryRepo solvedRepo)
        {
            this.cntx = cntx;
            this.solvedRepo = solvedRepo;
        }

        // GET: /ExpertQuery/Index
        //public async Task<IActionResult> Index()
        //{
        //    var queries = await cntx.ExpertQuerys
        //        .Include(q => q.Users)
        //        .Include(q => q.QuerySolutions)
        //        .OrderByDescending(q => q.ExpertQueryID)
        //        .ToListAsync();

        //    return View(queries);


        //}



        public async Task<IActionResult> Index()
        {
            // Check User Login
            var userId = HttpContext.Session.GetString("UserID");

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("SignIn", "ManageUser");
            }

            long uid = Convert.ToInt64(userId);

            // Get only logged-in user's queries
            var queries = await cntx.ExpertQuerys
                .Include(q => q.Users)
                .Include(q => q.QuerySolutions)
                .Where(q => q.UserID == uid)
                .OrderByDescending(q => q.ExpertQueryID)
                .ToListAsync();

            return View(queries);
        }



        public async Task<IActionResult> QueruSolution(long id)
        {
            var userId = HttpContext.Session.GetString("UserID");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("SignIn", "ManageUser");

            long uid = Convert.ToInt64(userId);

            var query = await cntx.ExpertQuerys
                .Include(q => q.Users)
                .Include(q => q.QuerySolutions)
               .ThenInclude(q=>q.Expert)
                .FirstOrDefaultAsync(q =>
                    q.ExpertQueryID == id &&
                    q.UserID == uid);

            if (query == null)
                return NotFound();

            return View(query);
        }


        [HttpPost]
        public async Task<IActionResult> SaveSolution(long ExpertQueryID, string QuerySolutionDesc)
        {
            try
            {
                long? expertId = HttpContext.Session.GetInt32("ExpertID");

                if (expertId == null)
                {
                    TempData["Message"] = "Please login again.";
                    return RedirectToAction("Index");
                }

                if (string.IsNullOrWhiteSpace(QuerySolutionDesc))
                {
                    TempData["Message"] = "Please enter solution.";
                    return RedirectToAction("Index");
                }

                var query = await cntx.ExpertQuerys
                    .FirstOrDefaultAsync(q => q.ExpertQueryID == ExpertQueryID);

                if (query == null)
                {
                    TempData["Message"] = "Query not found.";
                    return RedirectToAction("Index");
                }

                var existing = await cntx.QuerySolutions
                    .AnyAsync(s => s.ExpertQueryID == ExpertQueryID);

                if (existing)
                {
                    TempData["Message"] = "This query is already solved.";
                    return RedirectToAction("Index");
                }

                QuerySolution rec = new QuerySolution()
                {
                    ExpertQueryID = ExpertQueryID,
                    ExpertID = expertId.Value,
                    QuerySolutionDesc = QuerySolutionDesc
                };

                cntx.QuerySolutions.Add(rec);

                await cntx.SaveChangesAsync();

                TempData["Message"] = "Solution saved successfully!";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.InnerException?.Message ?? ex.Message;
            }

            return RedirectToAction("Index");
        }

        // GET: /ExpertQuery/Create

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExpertQuery rec)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserID");

                if (string.IsNullOrEmpty(userId))
                {
                    return RedirectToAction("SignIn", "ManageUser");
                }

                rec.UserID = Convert.ToInt64(userId);

                // Remove navigation property validation
                ModelState.Remove("Users");
                ModelState.Remove("QuerySolutions");

                if (!ModelState.IsValid)
                {
                    foreach (var item in ModelState)
                    {
                        foreach (var error in item.Value.Errors)
                        {
                            Console.WriteLine(item.Key + ": " + error.ErrorMessage);
                        }
                    }

                    return View(rec);
                }

                cntx.ExpertQuerys.Add(rec);

                await cntx.SaveChangesAsync();

                TempData["Message"] = "Query submitted successfully.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.InnerException?.Message ?? ex.Message;
                return View(rec);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // GET: /ExpertQuery/Solve/5


        [HttpGet]
        public async Task<IActionResult> Solve(long id)
        {
            if (!TryGetExpertId(out long expertId))
            {
                return RedirectToAction("Login", "ManageExpert",
                    new { area = "" });
            }

            var query = await cntx.ExpertQuerys
                .Include(q => q.Users)
                .FirstOrDefaultAsync(q => q.ExpertQueryID == id);

            if (query == null)
            {
                return NotFound();
            }

            bool alreadySolved = await cntx.QuerySolutions
                .AnyAsync(s => s.ExpertQueryID == id);

            if (alreadySolved)
            {
                TempData["Message"] =
                    "This query has already been solved.";

                return RedirectToAction(nameof(SolvedQueries));
            }

            return View(query);
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Solve(long id, string QuerySolutionDesc)
        {
            if (!TryGetExpertId(out long expertId))
            {
                return RedirectToAction("Login", "ManageExpert",
                    new { area = "" });
            }

            var query = await cntx.ExpertQuerys
                .Include(q => q.Users)
                .FirstOrDefaultAsync(q => q.ExpertQueryID == id);

            if (query == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(QuerySolutionDesc))
            {
                ModelState.AddModelError(
                    nameof(QuerySolutionDesc),
                    "Please enter a solution.");

                return View(query);
            }

            bool alreadySolved = await cntx.QuerySolutions
                .AnyAsync(s => s.ExpertQueryID == id);

            if (alreadySolved)
            {
                TempData["Message"] =
                    "This query has already been solved.";

                return RedirectToAction(nameof(SolvedQueries));
            }

            var solution = new QuerySolution
            {
                ExpertQueryID = id,
                ExpertID = expertId,
                QuerySolutionDesc = QuerySolutionDesc.Trim()
            };

            var result = await solvedRepo.Add(solution);

            if (result.IsSuccess)
            {
                TempData["Message"] =
                    "Query solved successfully!";
            }
            else
            {
                TempData["Message"] = result.Message;
            }

            return RedirectToAction(nameof(SolvedQueries));
        }

      
        public async Task<IActionResult> SolvedQueries()
        {
            if (!TryGetExpertId(out long expertId))
            {
                return RedirectToAction("Login", "ManageExpert",
                    new { area = "" });
            }

            var solutions = await cntx.QuerySolutions
                .Include(s => s.ExpertQuery)
                    .ThenInclude(q => q.Users)
                .Where(s => s.ExpertID == expertId)
                .OrderByDescending(s => s.ExpertQueryID)
                .ToListAsync();

            return View(solutions);
        }

     
        private bool TryGetExpertId(out long expertId)
        {
            var expertIdString =
                HttpContext.Session.GetString("ExpertID");

            return long.TryParse(expertIdString, out expertId);
        }

        public IActionResult QueryDetail()
        {
            return View();
        }


        /// <summary>
        /// //
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Solution(long id)
        {
            var query = await cntx.ExpertQuerys
                .Include(q => q.Users)
                .FirstOrDefaultAsync(q => q.ExpertQueryID == id);

            if (query == null)
            {
                return NotFound();
            }

            return View(query);
        }
        //[HttpPost]

        //public async Task<IActionResult> Solution(QuerySolution rec )
        //{


        //    return View();
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Solution(long ExpertQueryID, string QuerySolutionDesc)
        {
            string expertIdString = HttpContext.Session.GetString("ExpertID");

            if (!long.TryParse(expertIdString, out long expertId))
            {
                return RedirectToAction("Login", "ManageExpert");
            }
            var query = await cntx.ExpertQuerys
                    .FirstOrDefaultAsync(q => q.ExpertQueryID == ExpertQueryID);

            if (query == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(QuerySolutionDesc))
            {
                TempData["Message"] = "Please enter solution.";

                return RedirectToAction("Solution",
                    new { id = ExpertQueryID });
            }

            bool exists = await cntx.QuerySolutions
                .AnyAsync(s => s.ExpertQueryID == ExpertQueryID);

            if (exists)
            {
                TempData["Message"] = "Query already solved.";
                return RedirectToAction("SolvedQueries");
            }

            QuerySolution rec = new QuerySolution
            {
                ExpertQueryID = ExpertQueryID,
                ExpertID = expertId,
                QuerySolutionDesc = QuerySolutionDesc.Trim()
            };

            cntx.QuerySolutions.Add(rec);

            await cntx.SaveChangesAsync();

            TempData["Message"] = "Solution saved successfully.";

            return RedirectToAction("Index");
        }
    }
}