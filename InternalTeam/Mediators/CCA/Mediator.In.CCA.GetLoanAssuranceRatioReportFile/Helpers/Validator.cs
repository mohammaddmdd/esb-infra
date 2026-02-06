using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.In.CCA.GetLoanAssuranceRatioReportFile.Helpers
{
    internal class Validator
    {
        public static async Task ValidateTokenAsync(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var privateKey = dispatcherMessage.ApiOptions["CCAPrivateKey"];
            var apiKey = dispatcherMessage.ApiOptions["CCAApiKey"];

            var uri = new Uri(dispatcherMessage.GetEndPoint());
            var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var data = $@"{dispatcherMessage.HttpMethod.ToString().ToUpper()}#{pathAndQuery}#{apiKey}#".ConvertToBytes().Concat(dispatcherMessage.SecondaryBodyBytes).ToArray();
            var signedData = await requestManager.SignRsa(privateKey, data, "SHA1", null);


            if (!dispatcherMessage.RequestHeaders.ContainsKey("Signature"))
                dispatcherMessage.RequestHeaders.Add("Signature", new[] { signedData });
            else
                dispatcherMessage.RequestHeaders["Signature"] = new[] { signedData };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("ApiKey"))
                dispatcherMessage.RequestHeaders.Add("ApiKey", new[] { apiKey });
            else
                dispatcherMessage.RequestHeaders["ApiKey"] = new[] { apiKey };

            if (dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].FirstOrDefault().ToString() };
        }
    }
}
