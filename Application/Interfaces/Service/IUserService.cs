using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DefaultLogger.Application.DefaultLogger;
using Application.Dto;

namespace Application.Interfaces.Service
{
    public interface IUserService
    {
        Task<Result<UserDto?>> Authenticate(LoginModel model);
        Task<Result<UserDto?>> GetUser(Guid userId);
        Task<bool> DeActivateUser(Guid userId);
        Task<Result<UserDto?>> GetUser(string email);
        Task<Result<UserDto?>> GetUserByUserName(string userName);
        Task<Result<int>> GetTotalUsers();
        Task<Result<int>> GetDeactivatedUser();
        Result<string> SendMessage(string email);
        Task<Result<List<LoginAttempt>>> GetLogs();
        Task<Result<UserDto?>> UpdatePassword(PasswordResetDto dto);
        Task<Result<string?>> RequestPasswordUpdate(string email);
        Task<Result<UserDto?>> VerifyCode(VerifyTwoFactorModel model);
        Task<Result<string?>> VerifyEmail(string email, string token);
        Task<Result<string?>> ToggleTwoFactor(string email);

    }
}
