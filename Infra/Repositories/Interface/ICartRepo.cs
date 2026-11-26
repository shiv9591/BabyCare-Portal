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
    public interface ICartRepo
    {
        Task<RepoResultDto> AddToCart(Int64 userid, long prodid,Int64 offerid);

        Task<int> GetCartCount(Int64 userid);
        Task<List<Cart>> GetCart(Int64 userid);

        public Task<RepoResultDto> RemoveCart(Int64 cartid);
        Task<RepoResultDto> UpdateCart(Int64 cartid,Int64 qty);

    }
}
