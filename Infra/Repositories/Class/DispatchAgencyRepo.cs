using Core;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Class
{
    public class DispatchAgencyRepo:IDispatchAgencyRepo
    {
        CompanyContext cntx; public DispatchAgencyRepo(CompanyContext cntx) { this.cntx = cntx; }
        public async Task<List<DispatchAgency>> GetAll()
        { 
            return await this.cntx.DispatchAgencys.ToListAsync();
        }
        public async Task<DispatchAgency> GetById(Int64 id)
        {
            return await this.cntx.DispatchAgencys.FirstOrDefaultAsync(x => x.DispatchAgencyID == id);
        }
        public async Task<RepoResultDto> Add(DispatchAgency rec)
        {
            RepoResultDto res = new RepoResultDto();
            try {
                await this.cntx.DispatchAgencys.AddAsync(rec);
                await this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                res.Message = "Dispatch Agency Added Successfully!!!";
            }
            catch (Exception ex) 
            { 
                res.IsSuccess = false; res.Message = ex.Message;
            }
            return res; 
        }
        public async Task<RepoResultDto> Update(DispatchAgency rec)
        { 
            RepoResultDto res = new RepoResultDto(); 
            try
            {
                this.cntx.DispatchAgencys.Update(rec); 
                await this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                res.Message = "Dispatch Agency Updated Successfully!!!"; }
            catch (Exception ex)
            { 
                res.IsSuccess = false;
                res.Message = ex.Message;
            }
            return res;
        }
        public async Task<RepoResultDto> Delete(Int64 id) 
        {
            RepoResultDto res = new RepoResultDto();
            try 
            {
                var rec = await this.cntx.DispatchAgencys.FirstOrDefaultAsync(x => x.DispatchAgencyID == id);
                if (rec == null)
                {
                    res.IsSuccess = false;
                    res.Message = "Dispatch Agency Not Found";
                    return res;
                } 
                this.cntx.DispatchAgencys.Remove(rec);
                await this.cntx.SaveChangesAsync(); 
                res.IsSuccess = true;
                res.Message = "Dispatch Agency Deleted Successfully!!!";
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
