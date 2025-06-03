using System.Text;
using Application.DefaultLogger;
using Application.DefaultLogger.Application.DefaultLogger;
using Application.Dto;
using Application.Dto.Extensions;
using Application.Interfaces.Repository;
using Application.Interfaces.Service;
using Application.Interfaces.UnitOfWork;
using Application.Service.Send;
using Konscious.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Application.Service
{
    public class UserService(IUserRepository userRepository, IUnitOfWork unitOfWork, ICustomerRepository customerRepository, IAccountRepository accountRepository, ILogger<UserService> _logger, SendMessage sendMessage, IMemoryCache memoryCache) : IUserService
    {
        public async Task<Result<UserDto?>> Authenticate(LoginModel model)
        {
            var user = await userRepository.GetUser(a => a.UserName == model.Input || a.Email == model.Input && !a.IsDeleted);
            if (user is null)
            {
                _logger.LogWarning("{0} tried To Log In At {1}", model.Input, DateTime.Now.ToString());
                Logger.Log(model.Input, $"Tried Logging In At {DateTime.Now.ToString()}");
                await LoginAttempt.LogAttemptsAsync(model.Input, model.IpAddress, model.Input, "Failed", "Incorrect Email Or UserName");
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "Invalid Credentials",
                    Status = false
                };
            }
            if (HashPassword(model.Password, user.HashSalt) != user.PasswordHash)
            {
                _logger.LogWarning("{0} tried To Log In At {1}", model.Input, DateTime.Now.ToString());
                Logger.Log(model.Input, $"Tried Logging In At {DateTime.Now.ToString()}");
                await LoginAttempt.LogAttemptsAsync(model.Input, model.IpAddress, model.Input, "Failed", "Incorrect Password");
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "Invalid Credentials",
                    Status = false
                };
            }
            if (!user.EmailVerified)
            {
                _logger.LogWarning("{0} tried To Log In At {1}", model.Input, DateTime.Now.ToString());
                Logger.Log(model.Input, $"Tried Logging In At {DateTime.Now.ToString()}");
                await LoginAttempt.LogAttemptsAsync(model.Input, model.IpAddress, model.Input, "Failed", "Unverified Email");
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "Please verify your email before logging in.",
                    Status = false
                };
            }

            if (user.IsTwoFactorEnabled)
            {
                // Generate the 2FA code
                var twoFactorCode = GenerateTwoFactorCode();
                // Save 2FA code and expiration in the database
                user.TwoFactorCode = twoFactorCode;
                user.TwoFactorCodeExpiration = DateTime.UtcNow.AddMinutes(10);
                userRepository.UpdateUserAsync(user);
                await unitOfWork.SaveAsync();
                sendMessage.SendMail("Two-Factor-Authentication", twoFactorCode, user.Email);

                // Return a response to inform the user to check their email
                return new Result<UserDto?>
                {
                    Data = user.AsDto(),
                    Message = "Please enter the 2FA code sent to your email.",
                    Status = true
                };
            }

            // If no 2FA is required, log the user in (return a JWT or session token)
  
            user.LastLoggedIn = DateTime.UtcNow;
            userRepository.UpdateUserAsync(user);
            await unitOfWork.SaveAsync();
            _logger.LogInformation("{0} Successfully To Logged In At {1}", model.Input, DateTime.Now.ToString());
            Logger.Log(model.Input, $"Successfully To Logged In At {DateTime.Now}");

            await LoginAttempt.LogAttemptsAsync(model.Input, model.IpAddress, model.Input, "Success", "");
            return new Result<UserDto?>
            {
                Data = user.AsDto(),
                Message = "You,ve LoggedIn Successfully",
                Status = true
            };

        }
        public string HashPassword(string password, string hashSalt)
        {
            var arrg = new Argon2d(Encoding.UTF8.GetBytes(password));
            arrg.Salt = Encoding.UTF8.GetBytes(hashSalt);
            arrg.Iterations = 10;
            arrg.DegreeOfParallelism = 2;
            arrg.MemorySize = 19000;
            byte[] bytes = arrg.GetBytes(128);
            return Convert.ToBase64String(bytes);
        }

        public async Task<bool> DeActivateUser(Guid userId)
        {
            var check = await userRepository.CheckIfExistsAsync(a => a.Id == userId && !a.IsDeleted);
            if (!check)
            {
                return false;
            }
            var user = await userRepository.GetUser(a => a.Id == userId);
            if (user == null)
            {
                return false;
            }
            var customer = await customerRepository.GetCustomer(a => a.Email == user.Email);
            if (customer == null)
            {
                return false;
            }
            var account = await accountRepository.GetAccount(a => a.CustomerId == customer.Id);
            if (account == null)
            {
                return false;
            }
            account.IsDeleted = true;
            customer.IsDeleted = true;
            user.IsDeleted = true;
            _logger.LogInformation("{0} Account Was Successfully Deactivated At {1}", user.Email, DateTime.Now);
            Logger.Log(user.Email, $"Account Was Successfully Deactivated At {DateTime.Now}");
            await unitOfWork.SaveAsync();
            return true;
        }

        public async Task<Result<UserDto?>> GetUser(Guid userId)
        {
            var user = await userRepository.GetUser(a => a.Id == userId && !a.IsDeleted);
            if (user == null)
            {
                _logger.LogWarning("User With Id:{0} Not Found At {1}", userId, DateTime.Now);
                Logger.Log(userId.ToString(), "User Not Found");
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "User With Id Not Found",
                    Status = false
                };
            }
            _logger.LogInformation("User With Id:{0} Was Found At {1}", userId, DateTime.Now);
            Logger.Log(userId.ToString(), "User Was Found");
            return new Result<UserDto?>
            {
                Data = user.AsDto(),
                Message = "User Was Found",
                Status = true
            };
        }

        public async Task<Result<UserDto?>> GetUser(string email)
        {
            var user = await userRepository.GetUser(a => a.Email == email && !a.IsDeleted);
            if (user == null)
            {
                _logger.LogWarning("User With Email:{0} Not Found At {1}", email, DateTime.Now);
                Logger.Log(email, " Not Found");
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "User With Email Not Found",
                    Status = false
                };
            }
            _logger.LogInformation("User With Email:{0} Was Found At {1}", email, DateTime.Now);
            Logger.Log(email, " Was Found");
            return new Result<UserDto?>
            {
                Data = user.AsDto(),
                Message = "User Was Found",
                Status = true
            };
        }

        public async Task<Result<UserDto?>> GetUserByUserName(string userName)
        {
            var user = await userRepository.GetUser(a => a.UserName == userName && !a.IsDeleted);
            if (user == null)
            {
                _logger.LogWarning("User With Name:{0} Not Found At {1}", userName, DateTime.Now);
                Logger.Log(userName, " Not Found");
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "User With UserName Not Found",
                    Status = false
                };
            }
            _logger.LogInformation("User With Name:{0} Was Found At {1}", userName, DateTime.Now);
            Logger.Log(userName, " Was Found");
            return new Result<UserDto?>
            {
                Data = user.AsDto(),
                Message = "User Was Found",
                Status = true
            };
        }

        public async Task<Result<int>> GetTotalUsers()
        {
            var count = await userRepository.GetAllUsersAsync();
            return new Result<int>
            {
                Data = count.Count,
                Message = "The Total Users is " + count.Count,
                Status = true
            };
        }

        public async Task<Result<int>> GetDeactivatedUser()
        {
            var count = await userRepository.GetAllUsersAsync();
            return new Result<int>
            {
                Data = count.Where(a => a.IsDeleted).Count(),
                Message = "The Total Users is " + count.Where(a => a.IsDeleted).Count(),
                Status = true
            };
        }

        public Result<string> SendMessage(string email)
        {
            var code = new Random().Next(100000, 999999).ToString();
            sendMessage.SendMail("Two-Factor-Authentication Code", $"Your 2FA Code is {code}", email);
            return new Result<string>
            {
                Data = "",
                Message = "Check Your Email For The 2FA Code",
                Status = true
            };

        }

        public async Task<Result<List<LoginAttempt>>> GetLogs()
        {
            var attempts = await LoginAttempt.ReadLoginAttemptsAsync();
            return new Result<List<LoginAttempt>>
            {
                Data = attempts.OrderByDescending(a => a.Timestamp).ToList(),
                Message = "",
                Status = true
            };
        }

        public string GenerateTwoFactorCode()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public async Task<Result<UserDto?>> VerifyCode(VerifyTwoFactorModel model)
        {
            var user = await userRepository.GetUser(a => a.Email == model.Email);

            if (user == null)
            {
                return new Result<UserDto?>
                {
                    Data = null,
                    Message = "User Not Found",
                    Status = false
                };
            }


            if (user.TwoFactorCode == model.TwoFactorCode && user.TwoFactorCodeExpiration > DateTime.UtcNow)
            {
                user.LastLoggedIn = DateTime.UtcNow;
                _logger.LogInformation("{0} Successfully To Logged In At {1}", model.Email, DateTime.Now.ToString());
                Logger.Log(user.Email, $"Successfully To Logged In At {DateTime.Now}");
                userRepository.UpdateUserAsync(user);
                await unitOfWork.SaveAsync();
                await LoginAttempt.LogAttemptsAsync(model.Email, model.IpAddress, user.UserName, "Success", "");
                return new Result<UserDto?>
                {
                    Data = user.AsDto(),
                    Message = "You've Successfully Logged In",
                    Status = true
                };
            }
            _logger.LogWarning("{0} Failed To Logged In At {1}", model.Email, DateTime.Now.ToString());
            Logger.Log(user.Email, $"Failed To Logged In At {DateTime.Now}");

            await LoginAttempt.LogAttemptsAsync(model.Email, model.IpAddress, user.UserName, "Failed", "Invalid Code");
            return new Result<UserDto?>
            {
                Data = user.AsDto(),
                Status = true,
                Message = "2FA Code Has Expired"
            };



        }


        public async Task<Result<string?>> VerifyEmail(string email, string token)
        {
            var user = await userRepository.GetUser(a => a.Email == email);
            if (user == null)
                return new Result<string?>
                {
                    Data = null,
                    Status = true,
                    Message = "User not found"
                };

            if (user.EmailVerified)
            {
                return new Result<string?>
                {
                    Message = "Email already verified",
                    Status = true,
                    Data = null
                };
            }

            if (user.EmailVerificationToken != token || user.EmailVerificationTokenExpiry < DateTime.UtcNow)
            {
                return new Result<string?>
                {
                    Data = null,
                    Status = false,
                    Message = "Invalid or expired verification token"
                };
            }

            user.EmailVerified = true;
            user.EmailVerificationToken = null;
            user.EmailVerificationTokenExpiry = null;
            userRepository.UpdateUserAsync(user);
            await unitOfWork.SaveAsync();

            return new Result<string?>
            {
                Message = "Email verified successfully",
                Status = true,
                Data = null
            };
        }


        public async Task<Result<string?>> ToggleTwoFactor(string email)
        {
            var user = await userRepository.GetUser(a => a.Email == email);
            if (user == null)
            {
                throw new NullReferenceException(nameof(user));
            }
            user.IsTwoFactorEnabled = !user.IsTwoFactorEnabled;
            userRepository.UpdateUserAsync(user);
            await unitOfWork.SaveAsync();
            return new Result<string?>
            {
                Data = "Two-Factor-Enabled",
                Status = true,
                Message = user.IsTwoFactorEnabled ? "Two-Factor-Authentication Enabled" : "Two-Factor-Authentication Disabled"
            };
        }

        public async Task<Result<UserDto?>> UpdatePassword(PasswordResetDto dto)
        {
            if (!memoryCache.TryGetValue($"pwd-reset:{dto.Email}", out string? cachedCode))
            {
                return new Result<UserDto?>
                {
                   Data = null,
                   Message = "Code expired or invalid",
                   Status = false,
                };
            }

            if (dto.Code != cachedCode)
            {
                return new Result<UserDto?>
                {
                    Status = false,
                    Message = "Invalid code",
                    Data = null
                };
            }
            var user = await userRepository.GetUser(u => u.Email == dto.Email);
            if (user == null)
            {
                return new Result<UserDto?>
                {
                    Data = null,
                    Status = true,
                    Message = "User not found"
                };
            }

            user.PasswordHash = HashPassword(dto.NewPassword,user.HashSalt);
            userRepository.UpdateUserAsync(user);
            await unitOfWork.SaveAsync();

            memoryCache.Remove($"pwd-reset:{dto.Email}");

            return new Result<UserDto?>
            {
                Data = user.AsDto(),
                Message = "Password updated successfully",
                Status = true
            };
        }

        public async Task<Result<string?>> RequestPasswordUpdate(string email)
        {
            var user = await userRepository.CheckIfExistsAsync(u => u.Email == email);
            if (!user)
            {
                return new Result<string?>
                {
                    Data = null,
                    Message = "Email not found",
                    Status = false
                };
            }

            var code = new Random().Next(100000, 999999).ToString();


            memoryCache.Set($"pwd-reset:{email}", code, TimeSpan.FromMinutes(10));

            sendMessage.SendMail("Password Reset Code", $"Your code is: {code}", email);
            return new Result<string?>
            {
                Status = true,
                Message = "Code sent To Your Mail",
                Data = "Code sent"
            };

        }
    
    }
}
