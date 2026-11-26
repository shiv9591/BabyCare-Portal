using Core;
using Infra.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface ISolvedQueryRepo
    {
        Task<List<QuerySolution>> GetAll();
        Task<QuerySolution> GetById(Int64 id);
        Task<RepoResultDto> Add(QuerySolution rec);
        Task<RepoResultDto> Update(QuerySolution rec);
        Task<RepoResultDto> Delete(Int64 id);
    }
}
