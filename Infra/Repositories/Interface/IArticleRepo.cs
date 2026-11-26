using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IArticleRepo
    {
        Task<List<Article>> GetAll();

        Task<Article> GetById(long id);

        Task<bool> Add(Article rec);

        Task Update(Article rec);

        Task<bool> Delete(long id);
    }
}
