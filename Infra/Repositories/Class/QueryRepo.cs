using Core;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infra.Repositories.Class
{
    public class QueryRepo : IQueryRepo
    {
        private readonly CompanyContext cntx;

        public QueryRepo(CompanyContext cntx)
        {
            this.cntx = cntx;
        }

        // Get all queries
        public async Task<List<ExpertQuery>> GetAll()
        {
            return await cntx.ExpertQuerys
                .Include(q => q.Users)
                .Include(q => q.QuerySolutions)
                .ThenInclude(s => s.Expert)
                .OrderByDescending(q => q.ExpertQueryID)
                .ToListAsync();
        }

        // Get queries submitted by a particular user
        public async Task<List<ExpertQuery>> GetMyQuery(long userid)
        {
            return await cntx.ExpertQuerys
                .Where(q => q.UserID == userid)
                //.Include(q => q.Users)
                .Include(q => q.QuerySolutions)
                .ThenInclude(s => s.Expert)
                .OrderByDescending(q => q.ExpertQueryID)
                .ToListAsync();
        }

        // Get queries that have not yet been solved
        public async Task<List<ExpertQuery>> GetNewQuery()
        {
            return await cntx.ExpertQuerys
                .Include(q => q.Users)
                .Where(q => !q.QuerySolutions.Any())
                .OrderByDescending(q => q.ExpertQueryID)
                .ToListAsync();
        }

        // Get a query by its ID
        public async Task<ExpertQuery> GetQueryById(long id)
        {
            return await cntx.ExpertQuerys
                .Include(q => q.Users)
                .Include(q => q.QuerySolutions)
                    .ThenInclude(s => s.Expert)
                .FirstOrDefaultAsync(q => q.ExpertQueryID == id);
        }

        // Get queries that have been solved
        public async Task<List<ExpertQuery>> GetSolvedQuery()
        {
            return await cntx.ExpertQuerys
                .Include(q => q.Users)
                .Include(q => q.QuerySolutions)
                    .ThenInclude(s => s.Expert)
                .Where(q => q.QuerySolutions.Any())
                .OrderByDescending(q => q.ExpertQueryID)
                .ToListAsync();
        }

        // Save an expert's solution
        public async Task<RepoResultDto> SolvedQuery(QuerySolution rec)
        {
            RepoResultDto res = new RepoResultDto();

            try
            {
                // Check whether the query exists
                var query = await cntx.ExpertQuerys
                    .FirstOrDefaultAsync(q =>
                        q.ExpertQueryID == rec.ExpertQueryID);

                if (query == null)
                {
                    res.IsSuccess = false;
                    res.Message = "Query not found.";
                    return res;
                }

                // Prevent multiple solutions for the same query
                bool alreadySolved = await cntx.QuerySolutions
                    .AnyAsync(s =>
                        s.ExpertQueryID == rec.ExpertQueryID);

                if (alreadySolved)
                {
                    res.IsSuccess = false;
                    res.Message = "This query has already been solved.";
                    return res;
                }

                rec.QuerySolutionDesc = rec.QuerySolutionDesc?.Trim();

                if (string.IsNullOrWhiteSpace(rec.QuerySolutionDesc))
                {
                    res.IsSuccess = false;
                    res.Message = "Please enter a solution.";
                    return res;
                }

                await cntx.QuerySolutions.AddAsync(rec);
                await cntx.SaveChangesAsync();

                res.IsSuccess = true;
                res.Message = "Query solved successfully!";
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }

            return res;
        }
    }
}