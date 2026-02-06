using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;

namespace Mediator.In.SSO.InquiryDigitalSignature.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequest, string organizationCode)
        {
            var guidPartOne = string.IsNullOrEmpty(inputRequest.ClientId) ? organizationCode : inputRequest.ClientId;
            var outputDic = new Dictionary<string, object>
            {
                { "request_id" , inputRequest.RequestId },
                { "guid" , $"{guidPartOne}-{DateTime.Now:yyyyMMddHHmmss}02-{inputRequest.RequestId}"},
                { "request_type", 2 },
                { "client_id", inputRequest.ClientId }
            };

            if (!string.IsNullOrEmpty(inputRequest.TrackingCode))
                outputDic.Add("tracking_code", inputRequest.TrackingCode);

            return outputDic.ToJson().ConvertToBytes();
        }
    }
}
