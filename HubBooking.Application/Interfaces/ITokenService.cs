using HubBooking.Core.Entities;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HubBooking.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user, List<string> roles);
    }

}
