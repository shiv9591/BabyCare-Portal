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
    public interface IOrderRepo
    {
        public Task<RepoResultDto> PlaceOrder(Int64 userid, PaymentModeEnum paymentmode);
       public Task<List<ProductOrder>> GetAll();
        public Task<List<ProductOrder>> GetNewOrders();
        public Task<List<ProductOrder>> GetDispatchOrders();
        public Task<ProductOrder> GetOrderById(Int64 id);
        public Task<RepoResultDto> DispatchOrder(OrderDispatch rec);
        Task<List<ProductOrder>> GetMyOrders(long userid);
    }
}
