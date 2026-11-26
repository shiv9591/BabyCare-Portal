using Core;
using Infra.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IDispatchAgencyRepo
    {
        Task<List<DispatchAgency>> GetAll(); 
        Task<DispatchAgency> GetById(Int64 id);
        Task<RepoResultDto> Add(DispatchAgency rec);
        Task<RepoResultDto> Update(DispatchAgency rec); 
        Task<RepoResultDto> Delete(Int64 id);
    }
}
