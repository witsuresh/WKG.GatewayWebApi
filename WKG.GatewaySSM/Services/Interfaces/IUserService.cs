using WKG.GatewaySSM.Model;

namespace WKG.GatewaySSM.Services.Interfaces
{
    public interface IUserService
    {
        Task<bool> HasAccessAsync(string userID);
        Task<User.Info> SigninAsync(User.LoginInput input);
    }
}
