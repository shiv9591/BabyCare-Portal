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
    public class SolvedQueryRepo : ISolvedQueryRepo
    {
        private readonly CompanyContext cntx;

        public SolvedQueryRepo(CompanyContext cntx)
        {
            this.cntx = cntx;
        }

        public async Task<List<QuerySolution>> GetAll()
        {
            return await cntx.QuerySolutions
                .Include(s => s.ExpertQuery)
                .Include(s => s.Expert)
                .OrderByDescending(s => s.ExpertQueryID)
                .ToListAsync();
        }

        public async Task<QuerySolution> GetById(long id)
        {
            return await cntx.QuerySolutions
                .Include(s => s.ExpertQuery)
                .Include(s => s.Expert)
                .FirstOrDefaultAsync(s => s.ExpertQueryID == id);
        }

        public async Task<RepoResultDto> Add(QuerySolution rec)
        {
            RepoResultDto res = new RepoResultDto();

            try
            {
                await cntx.QuerySolutions.AddAsync(rec);
                await cntx.SaveChangesAsync();

                res.IsSuccess = true;
                res.Message = "Query Solution Added Successfully!";
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }

            return res;
        }

        public async Task<RepoResultDto> Update(QuerySolution rec)
        {
            RepoResultDto res = new RepoResultDto();

            try
            {
                cntx.QuerySolutions.Update(rec);
                await cntx.SaveChangesAsync();

                res.IsSuccess = true;
                res.Message = "Query Solution Updated Successfully!";
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }

            return res;
        }

        public async Task<RepoResultDto> Delete(long id)
        {
            RepoResultDto res = new RepoResultDto();

            try
            {
                var rec = await cntx.QuerySolutions
                    .FirstOrDefaultAsync(s => s.ExpertQueryID == id);

                if (rec == null)
                {
                    res.IsSuccess = false;
                    res.Message = "Query Solution Not Found!";
                    return res;
                }

                cntx.QuerySolutions.Remove(rec);
                await cntx.SaveChangesAsync();

                res.IsSuccess = true;
                res.Message = "Query Solution Deleted Successfully!";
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