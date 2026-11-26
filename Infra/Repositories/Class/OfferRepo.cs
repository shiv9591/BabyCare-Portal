using Core;
using Infra.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Class
{
    public class OfferRepo : GenericRepo<Offer>, IOfferRepo
    {
        CompanyContext cntx;

        public OfferRepo(CompanyContext cntx):base(cntx)
        {
            this.cntx = cntx;
        }

    }
}
