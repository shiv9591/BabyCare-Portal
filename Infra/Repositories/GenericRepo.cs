using Infra.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class GenericRepo<T>:IGeneric<T> where T:class
    {
        CompanyContext db;
        public GenericRepo(CompanyContext db)
        {
            this.db = db;
        }

        public async Task<RepoResultDto> Delete(long id)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                var rec = await this.db.Set<T>().FindAsync(id);
                this.db.Set<T>().Remove(rec);
                await this.db.SaveChangesAsync();

                result.IsSuccess = true;
                result.Message = "Record Deleted Successfully!";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<List<T>> GetAll()
        {
            return await this.db.Set<T>().ToListAsync();
        }

        public async Task<T> GetByID(long id)
        {
            return await this.db.Set<T>().FindAsync(id);
        }

        public async Task<RepoResultDto> Insert(T entity)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                await this.db.Set<T>().AddAsync(entity);
                await this.db.SaveChangesAsync();
                result.IsSuccess = true;
                result.Message = "Record Inserted Successfully!!";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<RepoResultDto> Update(T entity)
        {
            RepoResultDto result = new RepoResultDto();
            try
            {
                this.db.Entry(entity).State = EntityState.Modified;
                await this.db.SaveChangesAsync();
                result.IsSuccess = true;
                result.Message = "Record Updated Successfully!!";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = ex.Message;
            }
            return result;
        }

    }
}
