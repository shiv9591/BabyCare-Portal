using Core;
using Infra.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IUserRepo
    {
        Task<RepoResultDto> SignUp(UserSignUpDto rec);
        Task<LoginUserResultDto> SignIn(LoginDto rec);
        Task<RepoResultDto> ChangePasswod(ChangePasswordDto rec, Int64 id);
        Task<RepoResultDto> EditProfile(User rec, Int64 id);
        Task<User> GetUserByID(Int64 id);
    }
}
