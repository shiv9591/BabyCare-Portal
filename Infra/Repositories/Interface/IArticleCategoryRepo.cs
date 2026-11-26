using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IArticleCategoryRepo
    {
        Task<List<ArticleCategory>> GetAll();

        Task<ArticleCategory> GetById(long id);

        Task<bool> Add(ArticleCategory rec);

        Task Update(ArticleCategory rec);

        Task<bool> Delete(long id);
    }
}
