using Core;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Class
{
    public class UserRepo : IUserRepo
    {
        CompanyContext cntx;

        public UserRepo(CompanyContext cntx)
        {
            this.cntx = cntx;
        }

        public async Task<RepoResultDto> ChangePasswod(ChangePasswordDto rec, long id)
        {
            RepoResultDto res = new RepoResultDto();
            var oldrec = this.cntx.Users.Find(id);
            if (oldrec.Password == rec.OldPassword)
            {
                if (rec.NewPassword == rec.RetypePassword)
                {

                    oldrec.Password = rec.NewPassword;
                    this.cntx.SaveChanges();
                    res.IsSuccess = true;
                    res.Message = "Password Changed Successfully!";
                }
                else
                {
                    res.IsSuccess = false;
                    res.Message = "New and Retype Password are not Same!";
                }
            }
            else
            {

                res.IsSuccess = false;
                res.Message = "Invalid Old Password";
            }

            return res;
        }

        public async Task<RepoResultDto> EditProfile(User rec, long id)
        {
            RepoResultDto rep = new RepoResultDto();
            try
            {
                var oldrec = await this.cntx.Users.FindAsync(id);
                oldrec.FirstName = rec.FirstName;
                oldrec.LastName = rec.LastName;
                oldrec.Address = rec.Address;
                oldrec.EmailID = rec.EmailID;
                oldrec.MobileNo = rec.MobileNo;
                oldrec.Password= rec.Password;

                await this.cntx.SaveChangesAsync();
                rep.IsSuccess = true;
                rep.Message = "Profile Edited Successfully!";
                return rep;
            }
            catch (Exception ex)
            {
                rep.IsSuccess = false;
                rep.Message = ex.Message;
                return rep;
            }
        }

        public async Task<User> GetUserByID(long id)
        {
            return await this.cntx.Users.FindAsync(id);
        }

       

        public async Task<RepoResultDto> SignUp(UserSignUpDto rec)
        {

            RepoResultDto result = new RepoResultDto();
            try
            {
                User urec = new User()
                {
                    Address = rec.Address,
                    EmailID = rec.EmailID,
                    FirstName = rec.FirstName,
                    LastName = rec.LastName,
                    MobileNo = rec.MobileNo,
                    Password = rec.Password,
                };
                await cntx.Users.AddAsync(urec);
                await cntx.SaveChangesAsync();
                result.IsSuccess = true;
                result.Message = "User Singned Up!!!!";
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<LoginUserResultDto> SignIn(LoginDto rec)
        {
            LoginUserResultDto res = new LoginUserResultDto();
            var ures = await this.cntx.Users
                .SingleOrDefaultAsync(
                p => p.EmailID == rec.EmailID &&
                p.Password == rec.Password);


            if (ures != null)
            {
                res.IsLoggedIn = true;

                res.LoggedInUserId = ures.UserID;
                res.LoggedInName = ures.EmailID;
            }
            else
            {
                res.IsLoggedIn = false;
                res.Messege = "Invalid User Email ID and Password";
            }
            return res;
        }
    }
}
