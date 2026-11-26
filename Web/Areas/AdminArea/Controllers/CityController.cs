using Core;
using Infra;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class CityController : Controller
    {

          IAdminRepo repo;
        CompanyContext cntx;

            public CityController(IAdminRepo repo,CompanyContext cntx)
            {
                this.repo = repo;
            this.cntx= cntx;
            }


   
        public async Task<IActionResult> Index()
            {
          
            ViewBag.Countries = new SelectList(
                cntx.Countries.ToList(),
                "CountryID",
                "CountryName"
            );

            var cities = await cntx.Cities
                .Include(x => x.State)
                .ToListAsync();

            return View(cities);


        }


        [HttpGet]
        public IActionResult GetStates(long id)
        {
            var states = cntx.States
                .Where(x => x.CountryID == id)
                .Select(x => new
                {
                    stateID = x.StateID,
                    stateName = x.StateName
                })
                .ToList();

            return Json(states);
        }

        [HttpGet]
        public IActionResult GetCities(long id)
        {
            var cities = cntx.Cities
                .Where(x => x.StateID == id)
                .Select(x => new
                {
                    cityID = x.CityID,
                    cityName = x.CityName
                })
                .ToList();

            return Json(cities);
        }


        [HttpGet]
        public IActionResult GetCityById(long id)
        {
            var city = cntx.Cities
                .Include(x => x.State)
                .Where(x => x.CityID == id)
                .Select(x => new
                {
                    cityID = x.CityID,
                    cityName = x.CityName,
                    stateName = x.State.StateName
                })
                .ToList();

            return Json(city);
        }

        [HttpGet]
            public async Task<IActionResult> Create()
            {
            await LoadStates();
                return View();
            }

            [HttpPost]
            public async Task<IActionResult> Create(City rec)
            {
                if (ModelState.IsValid)
                {
                    await repo.AddCity(rec);

                    return RedirectToAction("Index");
                }
            await LoadStates();

                return View(rec);
            }

            [HttpGet]
            public async Task<IActionResult> Edit(long id)
            {
                var cities = await repo.GetCityById(id);

                if (cities == null)
                {
                    return NotFound();
                }
            await LoadStates();

                return View(cities);
            }

            [HttpPost]
            public async Task<IActionResult> Edit(City rec)
            {
                if (ModelState.IsValid)
                {
                    var result = await repo.UpdateCity(rec);

                    if (result)
                    {
                        return RedirectToAction("Index");
                    }
                }
            await LoadStates();

                return View(rec);
            }

            [HttpGet]
            public async Task<IActionResult> Delete(long id)
            {
                var cities = await repo.GetCityById(id);

                if (cities == null)
                {
                    return NotFound();
                }

                return View(cities);
            }

            [HttpPost, ActionName("Delete")]
            public async Task<IActionResult> DeleteConfirmed(long id)
            {
                await repo.DeleteCity(id);

                return RedirectToAction("Index");
            }

      







        private async Task LoadStates()
        {
            var countries = await repo.GetMfg();

            ViewBag.states = countries
                .Select(x => new SelectListItem
                {
                    Value = x.StateID.ToString(),
                    Text = x.StateName
                })
                .ToList();
        }
    }

    }


