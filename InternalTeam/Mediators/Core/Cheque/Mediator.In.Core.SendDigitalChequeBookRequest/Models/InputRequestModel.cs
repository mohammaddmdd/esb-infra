using Mediator.In.Core.SendDigitalChequeBookRequest.Models.SSO;
using Mediator.In.Core.SendDigitalChequeBookRequest.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.Core.SendDigitalChequeBookRequest.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public static (string requestId, string trackingCode) CreateRequestModel(DispatcherMessage dispatcherMessage)
        {
            string requestCode = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModelSSO>().RequestId;
          string signature = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.SSO.INQUIRYDIGITALSIGNATURE")?.JsonDeserialize<ResponseModelSSO>().ResultData.Signature;
            if (string.IsNullOrEmpty(signature))
               throw new MediatorException(".اطلاعات ورودی اشتباه است", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "Signature" } });
            if (string.IsNullOrEmpty(requestCode))
                throw new MediatorException(".اطلاعات ورودی اشتباه است", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "RequestCode" } });
            return (requestCode, signature);
        }
    }
}
