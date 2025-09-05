using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace WKG.GatewayWebApi.Core.Services.Interfaces
{
    public interface ITokenValidatorService
    {
        Task<bool> ValidateAsync(TokenValidatedContext context);
    }
}
