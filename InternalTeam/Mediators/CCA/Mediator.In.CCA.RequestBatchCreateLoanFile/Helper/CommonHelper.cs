using AutoMapper.Internal;
using Mediator.In.CCA.RequestBatchCreateLoanFile.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.CCA.RequestBatchCreateLoanFile.Helper
{
    public static class CommonHelper
    {
      public static async Task SignDataAndAddToHeader(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var privateKey = dispatcherMessage.ApiOptions["CCAPrivateKey"];
            var apiKey = dispatcherMessage.ApiOptions["CCAApiKey"];
            Uri uri = new Uri(dispatcherMessage.EndPointModel.EndPointUri);
            var data = $"{dispatcherMessage.HttpMethod.ToString().ToUpper()}#{uri.AbsolutePath}#{apiKey}#".ConvertToBytes()
                .Concat(dispatcherMessage.SecondaryBodyBytes).ToArray();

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

        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if(inputRequestModel.RequestDetails == null || !inputRequestModel.RequestDetails.Any())
            throw new MediatorException("Invalid RequestDetails", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "RequestDetails" } });
        }
        public static string GetGuarantee(this List<string> values)
        {
            if (values != null)
            {
                return string.Join("#", values);
            }
            return "";
        }
    }
}
