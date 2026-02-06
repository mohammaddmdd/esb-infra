using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace MediatorTests.Sepah.Standard.BillCharge.Charge.SharedHelpers
{
    internal class PrerequisiteProvider
    {
        private const string DefaultSenderName = "sender";
        private const string BillChargeTokenName = "BillChargeToken";
        private const string BillChargeTokenValue = "SomeToken";

        internal static void PrepareDispatcher(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            AddToken(dispatcherMessage, BillChargeTokenName, BillChargeTokenValue);
            AddOption(requestManager, "CifSender", DefaultSenderName).Wait();
        }

        internal static void AddToken(DispatcherMessage dispatcherMessage, string TokenName, string TokenValue) 
        {
            dispatcherMessage.SetExtraValue(TokenName, TokenValue);
            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }

        internal static async Task AddOption(IRequestManager requestManager, string key, string value)
        {
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            mediatorOptions[key] = value;

        }
    }
}