using Infra;
using Infra.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class ReportController : Controller
    {
       public CompanyContext cntx;

        public ReportController(CompanyContext cntx)
        {
            this.cntx = cntx;
        }

        [HttpGet]
        public IActionResult TopSellProd()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> TopSellProd(
           DateTime FromDate, DateTime ToDate)
        {
            if (FromDate.Date > ToDate.Date)
            {
                var res = new List<TopSellingProductDto>();
                ViewBag.Error = "From Date cannot be greater than To Date.";
                return View(res);
            }

            DateTime from = FromDate.Date;
            DateTime to = ToDate.Date.AddDays(1);

            var data = await cntx.ProductOrders
                .Where(o => o.IsPaid == true &&
                            o.OrderDate >= from &&
                            o.OrderDate < to)

                .SelectMany(o => o.ProductOrderDetails)

                .GroupBy(d => new
                {
                    d.ProductID,
                    d.Product.ProductName,
                    d.Product.Store.StoreName
                })

                .Select(g => new TopSellingProductDto
                {
                    ProductName = g.Key.ProductName,
                    StoreName = g.Key.StoreName,
                    TotalQty = g.Sum(x => x.Qty),
                    TotalSellingPrice = g.Sum(x => x.Qty * x.Price)
                })

                .OrderByDescending(x => x.TotalQty)
                .ToListAsync();

            int sr = 1;

            foreach (var item in data)
            {
                item.SrNo = sr++;
            }

            return View(data);
        }

        [HttpGet]
        public IActionResult StoreReport()
        {
            var res = new List<StoreReportDto>();
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> StoreReport(
            DateTime FromDate, DateTime ToDate)
        {
            if (FromDate.Date > ToDate.Date)
            {
                ViewBag.Error = "From Date cannot be greater than To Date.";
                var res = new List<StoreReportDto>();
                return View(res);
            }

            DateTime from = FromDate.Date;
            DateTime to = ToDate.Date.AddDays(1);

            var data = await cntx.ProductOrders
                .Where(o => o.IsPaid == true &&
                            o.OrderDate >= from &&
                            o.OrderDate < to)

                .SelectMany(o => o.ProductOrderDetails)

                .GroupBy(d => new
                {
                    d.Product.StoreID,
                    d.Product.Store.StoreName
                })

                .Select(g => new StoreReportDto
                {
                    StoreName = g.Key.StoreName,

                    SellingAmount = g.Sum(x =>
                        x.Qty * x.Price)
                })

                .OrderByDescending(x => x.SellingAmount)

                .ToListAsync();

            int sr = 1;

            foreach (var item in data)
            {
                item.SrNo = sr++;
            }

            return View(data);
        }
    }
}




