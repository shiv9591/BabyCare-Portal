using Core;
using Infra.Dto;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IQueryRepo
    {
      
        public Task<List<ExpertQuery>> GetAll();
        public Task<List<ExpertQuery>> GetNewQuery();
        public Task<List<ExpertQuery>> GetSolvedQuery();
        public Task<ExpertQuery> GetQueryById(Int64 id);
        public Task<RepoResultDto> SolvedQuery(QuerySolution rec);
        Task<List<ExpertQuery>> GetMyQuery(long userid);
    }
}
