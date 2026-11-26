using Core;
using Infra.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IAdminRepo
    {
        Task<LoginAdminResultDto> Login(LoginDto rec);

        Task<bool> SignIn(AdminDto rec);

        // Country Method
        Task<List<Country>> GetCountries();

        Task<Country> GetCountryById(long id);

        Task<bool> AddCountry(Country rec);

        Task<bool> UpdateCountry(Country rec);

        Task<bool> DeleteCountry(long id);
        
        // State Method
        Task<List<State>> GetMfg();

        Task<State> GetStateById(long id);

        Task<bool> AddMfg(State rec);

        Task<bool> UpdateState(State rec);

        Task<bool> DeleteState(long id);

        // city method

        Task<List<City>> GetCities();
        Task<City> GetCityById(long id);

        Task<bool> AddCity(City rec);

        Task<bool> UpdateCity(City rec);

        Task<bool> DeleteCity(long id);


        Task<bool> ChangePassword(string email, string oldPassword, string newPassword);
    }
}
