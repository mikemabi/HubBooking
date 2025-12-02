using HubBooking.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Application.Interfaces
{
    public interface IUserAccountService
    {
        Task<(bool, string)> CreateUser(SignupModel model);
        Task<string> Login(SignInModel model);
    }
}
