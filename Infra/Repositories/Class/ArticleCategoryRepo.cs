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
    public class ArticleCategoryRepo:IArticleCategoryRepo
    {
         CompanyContext cntx;

        public ArticleCategoryRepo(CompanyContext context)
        {
            cntx = context;
        }

        public async Task<List<ArticleCategory>> GetAll()
        {
           
            return await cntx.articleCategories
                .OrderBy(x => x.ArticleCategoryID)
                .ToListAsync();
        }

        public async Task<ArticleCategory> GetById(long id)
        {
            return await cntx.articleCategories
                .FirstOrDefaultAsync(x =>
                    x.ArticleCategoryID == id);
        }

        public async Task<bool> Add(ArticleCategory rec)
        {
            await cntx.articleCategories.AddAsync(rec);
            return await cntx.SaveChangesAsync() > 0;
        }

        public async Task Update(ArticleCategory rec)
        {
            cntx.articleCategories.Update(rec);
            await cntx.SaveChangesAsync();
        }

        public async Task<bool> Delete(long id)
        {
            var rec = await GetById(id);

            if (rec == null)
                return false;

            cntx.articleCategories.Remove(rec);
            return await cntx.SaveChangesAsync() > 0;
        }
    }
}
