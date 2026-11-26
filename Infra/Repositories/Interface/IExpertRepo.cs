using Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IExpertRepo
    {
        Task<List<Expert>> GetAll();

        Task<Expert> GetById(Int64 id);

        Task<bool> Add(Expert rec);

        Task Update(Expert model);

        Task<bool> Delete(Int64 id);

        Task<Expert> Login(string email, string password);
        Task<bool> ChangePassword(
          Int64 expertId,
          string oldPassword,
          string newPassword
      );
    }
}