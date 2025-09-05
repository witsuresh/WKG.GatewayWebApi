using WKG.GatewaySSM.Model;
using WKL.Web.Security.Domain;

namespace WKG.GatewayWebApi.Model
{
    public class WKLToken : JwtToken
    {
        public User.Info User { get; set; }
        public SignoutUser Token { get; set; }
    }
}
