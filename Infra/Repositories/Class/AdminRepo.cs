using Core;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories.Class
{
    public class AdminRepo : IAdminRepo
    {

        CompanyContext cntx;

        public AdminRepo(CompanyContext cntx)
        {
            this.cntx = cntx;
        }
        public async Task<LoginAdminResultDto> Login(LoginDto rec)
        {
            LoginAdminResultDto res = new LoginAdminResultDto();
            var ures = await this.cntx.Admins
                .SingleOrDefaultAsync(
                p => p.EmailID == rec.EmailID &&
                p.Password == rec.Password);


            if (ures != null)
            {
                res.IsLoggedIn = true;

                res.LoggedInAdminId = ures.AdminID;
                res.LoggedInAdminName = ures.EmailID;
            }
            else
            {
                res.IsLoggedIn = false;
                res.Messege = "Invalid Admin Email ID and Password";
            }
            return res;

        }

        public Task<bool> SignIn(AdminDto rec)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Country>> GetCountries()
        {
            return await cntx.Countries
                .OrderBy(x => x.CountryName)
                .ToListAsync();
        }

        public async Task<Country> GetCountryById(long id)
        {
            return await cntx.Countries
                .FirstOrDefaultAsync(x => x.CountryID == id);
        }

        public async Task<bool> AddCountry(Country rec)
        {
            cntx.Countries.Add(rec);

            await cntx.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateCountry(Country rec)
        {
            var country = await cntx.Countries
                .FirstOrDefaultAsync(x => x.CountryID == rec.CountryID);

            if (country == null)
                return false;

            country.CountryName = rec.CountryName;

            await cntx.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteCountry(long id)
        {
            var country = await cntx.Countries
                .FirstOrDefaultAsync(x => x.CountryID == id);

            if (country == null)
                return false;

            cntx.Countries.Remove(country);

            await cntx.SaveChangesAsync();

            return true;
        }
        public async Task<List<State>> GetMfg()
        {
            return await cntx.States
                .Include(x => x.Country)
                .OrderBy(x => x.StateName)
                .ToListAsync();
        }

        public async Task<State> GetStateById(long id)
        {
            return await cntx.States.FirstOrDefaultAsync(x => x.StateID == id);

        }

        public async Task<bool> AddMfg(State rec)
        {
            cntx.States.Add(rec);
            await cntx.SaveChangesAsync();
            return true;


        }

        public async Task<bool> UpdateState(State rec)
        {
            var state = await cntx.States.FirstOrDefaultAsync(x => x.StateID == rec.StateID);

            if (state == null)
                return false;

            state.StateName = rec.StateName;

            await cntx.SaveChangesAsync();
            return true;

        }

        public async Task<bool> DeleteState(long id)
        {
            var state = await cntx.States.FirstOrDefaultAsync(x => x.StateID == id);

            if (state == null)
                return false;

            cntx.States.Remove(state);
            await cntx.SaveChangesAsync();
            return true;
        }
       public async Task<List<City>> GetCities()
        {
           return await cntx.Cities 
                .Include(x=>x.State)
                .OrderBy(x=>x.CityName)
                .ToListAsync();
        }

        public async Task<City> GetCityById(long id)
        {
            return await cntx.Cities.FirstOrDefaultAsync(x => x.CityID == id);
        }
        public async Task<bool> AddCity(City rec)
        {
            cntx.Add(rec);
            await cntx.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteCity(long id)
        {
            var city = await cntx.Cities.FirstOrDefaultAsync(x => x.CityID == id);

            if (city == null)
                return false;

            cntx.Cities.Remove(city);
            await cntx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateCity(City rec)
        {
            var city = await cntx.Cities.FirstOrDefaultAsync(x => x.CityID == rec.CityID);

            if (city == null)
                return false;

            city.CityName = rec.CityName;

            await cntx.SaveChangesAsync();
            return true;

        }

        public async Task<bool> ChangePassword(string email, string oldPassword, string newPassword)
        {
            var admin = await cntx.Admins
       .FirstOrDefaultAsync(x => x.EmailID == email);

            if (admin == null)
                return false;

            if (admin.Password != oldPassword)
                return false;

            admin.Password = newPassword;

            await cntx.SaveChangesAsync();

            return true;
        }


    }

}
