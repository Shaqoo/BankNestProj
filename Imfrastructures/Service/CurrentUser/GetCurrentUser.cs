using System.Security.Claims;
using Application.Interfaces.Service;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services.CurrentUser
{
    public class GetCurrentUser : ICurrentUser
    {
        private readonly HttpContextAccessor _contextAccessor;

        public GetCurrentUser(HttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public string? GetCurrentUserId()
        {
            var userId = _contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return userId;
        }
    }
}
