using Mediator.Cms.IssuePin.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.Cms.IssuePin.Models
{
    internal class OutputRequestModel
    {
        public static async Task<Dictionary<string, string>> CreateAsync(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel inputRequestModel)
        {
            var publicKey = await CreatePublicKeyAsync(dispatcherMessage, requestManager);
            var username = dispatcherMessage.ApiOptions[Consts.CmsUsername];
            var password = dispatcherMessage.ApiOptions[Consts.CmsPassword];

            return new Dictionary<string, string>
            {
                { "serviceName", Consts.ServiceName },
                { "userName", username },
                { "password", password },
                { "cardPAN", inputRequestModel.CardNumber },
                { "pinType", ((int)inputRequestModel.PinType).ToString() },
                { "publicKeyStr", publicKey }
            };
        }

        private static async Task<string> CreatePublicKeyAsync(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
            var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
            var matchedItem = regex.Match(client.CryptographyResponsePublicKey);
            var publicKey = matchedItem.Groups[1].ToString();
            return publicKey;
        }
    }
}
