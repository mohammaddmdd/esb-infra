using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System;

namespace Mediator.Pod.RegisterPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var model = requestContent.JsonDeserialize<RequestModel>();

            if (IsBadRequest(model))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                dispatcherMessage.EndPointResponse = SetEndpointResult(message.FaMessage, message.RsCode, false);
            }
            else
            {
                var bodyObject = new
                {
                    BILL_IDENTIFIER = model.BillIdentifier,
                    payment_IDENTIFIER = model.PaymentIdentifier,
                    payDate = model.GregorianPayDate + "T" + model.PayTime + "Z",
                    model.BankCode,
                    model.RefCode,
                    model.Amount,
                    ChanelType = model.ChannelType,
                };

                var mediatorOptions = await requestManager.GetMediatorServiceOptions();

                string registerPaymentProductId = "";
                string podToken = "";
                string registerPaymentApiKey = "";


                //var registerPaymentProductId = "41079";
                //var podToken = mediatorOptions["PodToken"];
                //var registerPaymentApiKey = mediatorOptions["RegisterPaymentApiKey"];

                if (dispatcherMessage.ApiOptions.TryGetValue("Dgt-PodPodiumRegisterPayment-scProductId", 
                    out var ScProductId) && !string.IsNullOrEmpty(ScProductId))
                    registerPaymentProductId = ScProductId.ToSafeString();


                if (dispatcherMessage.ApiOptions.TryGetValue("PodiumToken",
                   out var PodiumToken) && !string.IsNullOrEmpty(PodiumToken))
                    podToken = PodiumToken.ToSafeString();


                if (dispatcherMessage.ApiOptions.TryGetValue("Dgt-PodPodiumRegisterPayment-scApiKey",
                    out var ScApiKey) && !string.IsNullOrEmpty(ScApiKey))
                    registerPaymentApiKey = ScApiKey.ToSafeString();


                if (!dispatcherMessage.RequestHeaders.ContainsKey("_token_"))
                    dispatcherMessage.RequestHeaders.Add("_token_", new string[] { podToken });
                else
                    dispatcherMessage.RequestHeaders["_token_"] = new string[] { podToken };

                if (!dispatcherMessage.RequestHeaders.ContainsKey("_token_issuer_"))
                    dispatcherMessage.RequestHeaders.Add("_token_issuer_", new string[] { "1" });
                else
                    dispatcherMessage.RequestHeaders["_token_issuer_"] = new string[] { "1" };

                dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                    {
                         new KeyValuePair<string, string>("scProductId", registerPaymentProductId),
                         new KeyValuePair<string, string>("scApiKey", registerPaymentApiKey),
                         new KeyValuePair<string, string>("body", bodyObject.ToJson())
                    };
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
        }

        private bool IsBadRequest(RequestModel model)
        {
            bool result;

            result = model.BillIdentifier.Length > 13 ||
                 model.PaymentIdentifier.Length > 13 ||
                 model.BankCode.Length > 2 ||
                 model.RefCode.Length > 20 ||
                 model.Amount.Length > 15;

            try
            {
                var payDateTime = model.PayDate.Split(' ');
                var splitedGregorian = payDateTime[0].ToGregorianDate().Split('/');
                var day = splitedGregorian[1].PadLeft(2, '0');
                var month = splitedGregorian[2].PadLeft(2, '0');
                var year = splitedGregorian[0];
                model.GregorianPayDate = year + "-" + month + "-" + day;

                if (payDateTime[1].Replace(":", "").Length < 6)
                    throw new Exception();

                model.PayTime = payDateTime[1];
            }
            catch
            {
                result = true;
            }

            return result;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            string result;
            var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
            if (model.result != null && model.hasError.ToLower() != "true")
            {
                var registerPaymentModel = model.result?.result?.JsonDeserialize<RegisterPaymentModel>();

                if (registerPaymentModel.status == "200")
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    result = SetEndpointResult(message.FaMessage, message.RsCode, true);
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Pod", registerPaymentModel.error.First().errorCode);
                    var errorMessage = string.IsNullOrEmpty(registerPaymentModel.error.FirstOrDefault().errorMsg) ? registerPaymentModel.message : registerPaymentModel.error.FirstOrDefault().errorMsg;
                    result = SetEndpointResult(errorMessage, message.RsCode, false);
                }
            }
            else
            {
                var message = await requestManager.GetThirdPartyResultMessages("Pod", model.errorCode);
                result = SetEndpointResult(model.message, message.RsCode, false);
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
        private string SetEndpointResult(string message, int rsCode, bool isSuccess)
        {
            return new
            {
                IsSuccess = isSuccess,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }
    }
}
