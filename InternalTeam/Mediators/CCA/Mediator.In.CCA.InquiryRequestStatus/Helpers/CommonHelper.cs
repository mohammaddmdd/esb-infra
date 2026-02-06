using Mediator.In.CCA.InquiryRequestStatus.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.In.CCA.InquiryRequestStatus.Helpers
{
    internal class CommonHelper
    {
        public static List<ErrorItem> ValidateInputRequest(InputRequestModel inputRequest)
        {
            var errorList = new List<ErrorItem>();
            if (inputRequest.CustomerNumbers?.Count > 0)
            {
                for (int i = 0; i < inputRequest.CustomerNumbers.Count; i++)
                {
                    if (inputRequest.CustomerNumbers != null && inputRequest.CustomerNumbers[i] != "" && inputRequest.CustomerNumbers[i].Any(ch => !char.IsDigit(ch)))
                    {
                        errorList.Add(new ErrorItem { Code = 1038, ParamName = $"CustomerNumbers", ParamPath = $"CustomerNumbers[{i}]" });
                    }
                }
            }
            return errorList;
        }

        public static async Task SignDataAndAddToHeader(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, IRequestManager requestManager)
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
        }
    }
}
