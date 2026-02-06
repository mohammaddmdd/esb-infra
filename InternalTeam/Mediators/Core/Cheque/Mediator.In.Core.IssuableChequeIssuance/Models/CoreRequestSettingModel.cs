using Mediator.In.Core.IssuableChequeIssuance.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.IssuableChequeIssuance.Models
{
    internal class CoreRequestSetting
    {
        public string Username { get; set; }

        public string Password { get; set; }

        public string IP { get; set; }

        public string CurrentBranch { get; set; }

        public static CoreRequestSetting Create(DispatcherMessage dispatcherMessage)
        {
            return new CoreRequestSetting()
            {
                Username = dispatcherMessage.ApiOptions[Settings.Username],
                Password = dispatcherMessage.ApiOptions[Settings.Password],
                IP = dispatcherMessage.ApiOptions[Settings.IP],
                CurrentBranch = dispatcherMessage.ApiOptions[Settings.CurrentBranch]
            };
        }
    }
}
