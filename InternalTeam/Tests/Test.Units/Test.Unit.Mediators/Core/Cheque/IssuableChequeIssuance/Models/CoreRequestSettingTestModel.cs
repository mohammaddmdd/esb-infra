using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Core.Cheque.IssuableChequeIssuance.Shared;

namespace Test.Unit.Mediators.Core.Cheque.IssuableChequeIssuance.Models
{
    internal class CoreRequestSettingTest
    {
        public string Username { get; set; }

        public string Password { get; set; }

        public string IP { get; set; }

        public string CurrentBranch { get; set; }

        public static CoreRequestSettingTest Create(DispatcherMessage dispatcherMessage)
        {
            return new CoreRequestSettingTest()
            {
                Username = dispatcherMessage.ApiOptions[Settings.Username],
                Password = dispatcherMessage.ApiOptions[Settings.Password],
                IP = dispatcherMessage.ApiOptions[Settings.IP],
                CurrentBranch = dispatcherMessage.ApiOptions[Settings.CurrentBranch]
            };
        }
    }
}
