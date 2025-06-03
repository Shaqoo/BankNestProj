using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface IAuthService
    {
        string GenerateToken(UserDto model);
    }
}
