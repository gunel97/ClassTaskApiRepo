using AcademyApiOnion.Application.Dtos.AuthenticationDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyApiOnion.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<JwtResponseModel> CreateToken(JwtRequestModel model);
    }
}
