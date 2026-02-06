using Mediator.Cms.GetCardInformation.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.Cms.GetCardInformation.Models
{
    public class OutputRequestModel
    {
        public async static Task GenerateOutput(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string cardNumber)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];

            var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
            var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
            var matchedItem = regex.Match(client.CryptographyResponsePublicKey);
            var publicKey = matchedItem.Groups[1].ToString();

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                { "serviceName", "getCardInformation" },
                { "userName", username },
                { "password", password },
                { "cardPAN", cardNumber },
                { "publicKeyStr", publicKey }
            };

            if (dispatcherMessage.ApiOptions["BankName"].ToLower() == "pasargad")
                PodValidation.CheckIsPodCard(cardNumber, dispatcherMessage);
        }
    }
}
