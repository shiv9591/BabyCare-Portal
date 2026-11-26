using Core;
using Infra.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Class
{
    public class ArticleRepo : IArticleRepo
    {
       CompanyContext cntx;

        public ArticleRepo(CompanyContext context)
        {
            cntx = context;
        }

    
        public async Task<Article> GetById(long id)
        {
            return await cntx.Articles
                .Include(x => x.Expert)
                .Include(x => x.ArticleCategory)
                .FirstOrDefaultAsync(x => x.ArticleID == id);
        }

        public async Task<bool> Add(Article rec)
        {
            await cntx.Articles.AddAsync(rec);
            return await cntx.SaveChangesAsync()>0;
        }

        public async Task Update(Article rec)
        {
            cntx.Articles.Update(rec);
            await cntx.SaveChangesAsync();
        }

        public async Task<bool> Delete(long id)
        {
            var rec = await cntx.Articles.FirstOrDefaultAsync(x=>x.ArticleID == id);

            if (rec == null)
                return false;

            cntx.Articles.Remove(rec);
            return await cntx.SaveChangesAsync()>0;
        }

        public async Task<List<Article>> GetAll()
        {
            return await cntx.Articles
                .Include(a=>a.Expert)
                .Include(a => a.ArticleCategory)
                .OrderByDescending(a=>a.ArticleID) .ToListAsync();
        }
    }
}
