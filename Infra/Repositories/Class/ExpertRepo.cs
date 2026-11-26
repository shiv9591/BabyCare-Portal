using Core;
using Infra.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories
{
    public class ExpertRepo : IExpertRepo
    {
       CompanyContext context;

        public ExpertRepo(CompanyContext context)
        {
            this.context = context;
        }


        // GET ALL
        public async Task<List<Expert>> GetAll()
        {
            return await context.Experts
                .OrderBy(x => x.ExpertID)
                .ToListAsync();
        }


      
        public async Task<Expert> GetById(Int64 id)
        {
            return await context.Experts
                .FirstOrDefaultAsync(x => x.ExpertID == id);
        }


     
        public async Task<bool> Add(Expert rec)
        {
           await context.Experts.AddAsync(rec);
            //await context.SaveChangesAsync();
            //return true;


            int result = await context.SaveChangesAsync();
            return result > 0;
        }

        public async Task Update(Expert model)
        {
            context.Experts.Update(model);
            await context.SaveChangesAsync();
        }
        public async Task<bool> Delete(Int64 id)
        {
            var rec = await context.Experts
                .FirstOrDefaultAsync(x => x.ExpertID == id);

            if (rec == null)
            {
                return false;
            }

            context.Experts.Remove(rec);

            await context.SaveChangesAsync();

            return true;
        }

        public async Task<Expert> Login(string email, string password)
        {
            return await context.Experts
                .FirstOrDefaultAsync(x =>
                    x.EmailID == email &&
                    x.Password == password &&
                    x.IsActive
                   );
        }

        public async Task<bool> ChangePassword(
     Int64 expertId,
     string oldPassword,
     string newPassword)
        {
            Expert expert = await context.Experts
                .FirstOrDefaultAsync(x =>
                    x.ExpertID == expertId &&
                    x.Password == oldPassword);

            if (expert == null)
            {
                return false;
            }

            expert.Password = newPassword;

            await context.SaveChangesAsync();

            return true;
        }
    }
}