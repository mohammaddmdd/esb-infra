using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.In.Cms.IssueAndSellGiftCard.Helpers
{
    public class Generator
    {
        public static async Task<string> CreatePublicKeyAsync(IDispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
            var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
            var matchedItem = regex.Match(client.CryptographyResponsePublicKey);
            var publicKey = matchedItem.Groups[1].ToString();
            return publicKey;
        }
    }
}
