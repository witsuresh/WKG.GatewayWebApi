using Microsoft.AspNetCore.SignalR;
using WKG.GatewaySSM.Services.Interfaces;

namespace WKG.GatewayWebApi.Core.Services
{
    public class SignalRNotifierService<T> : ISignalRNotifierService where T : Hub
    {
        #region Constants

        const string NOTIFIER = "ReceiveMessage";

        private readonly IHubContext<T> _hubContext;

        #endregion

        #region Constructor

        public SignalRNotifierService(IHubContext<T> hubContext)
        {
            _hubContext = hubContext;
        }


        #endregion

        #region Properties

        public string Method => NOTIFIER;

        #endregion

        #region Public Methods

        public async Task SendMessageAsync<TInput>(string action, TInput data)
        {
            await _hubContext.Clients.All.SendAsync(Method, action, data?.ToJsonText());
        }
        public async Task SendMessageAsync<TInput>(string group, string action, TInput data)
        {
            await _hubContext.Clients.Group(group).SendAsync(Method, action, data?.ToJsonText());
        }
        public async Task SendMessageAsync<TInput>(List<string> groups, string action, TInput data)
        {
            await _hubContext.Clients.Groups(groups).SendAsync(Method, action, data?.ToJsonText());
        }
        ////[HubMethodName("SendMessage")]
        //public async Task SendMessage(string user, string message)
        //{
        //    await Task.CompletedTask;
        //}
        #endregion
    }
}
