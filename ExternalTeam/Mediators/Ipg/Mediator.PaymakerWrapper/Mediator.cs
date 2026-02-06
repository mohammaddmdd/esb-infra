using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Mediator.PaymakerWrapper
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestData = JsonConvert.DeserializeObject<Dictionary<string, object>>(requestContents);
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var payMakersTerminalId = mediatorOptions["PayMakersTerminalId"];
            var payMakersMerchantId = mediatorOptions["PayMakersMerchantId"];
            var validateSrcCardIssuer = mediatorOptions["ValidateSrcCardIssuer"].ToSafeBool();
            var srcCardNum = requestData["SourceCardNumber"].ToSafeString();

            if (validateSrcCardIssuer)
            {
                var firstBin = mediatorOptions["FirstBin"];
                var secondBin = mediatorOptions["SecondBin"];

                if (!srcCardNum.StartsWith(firstBin) && !srcCardNum.StartsWith(secondBin))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1214);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                }
            }

            if (!requestData.ContainsKey("MerchantCode") || string.IsNullOrWhiteSpace(requestData["MerchantCode"].ToSafeString()))
                requestData["MerchantCode"] = payMakersMerchantId.ToSafeInt();

            if (!requestData.ContainsKey("TerminalCode") || string.IsNullOrWhiteSpace(requestData["TerminalCode"].ToSafeString()))
                requestData["TerminalCode"] = payMakersTerminalId.ToSafeInt();

            requestData["Terminal"] = ModernTerminal.PayMakers;

            if (!requestData.ContainsKey("AppName") || string.IsNullOrWhiteSpace(requestData["AppName"].ToSafeString()))
                requestData["AppName"] = dispatcherMessage.Client.Name;

            if (requestData.ContainsKey("Pin2"))
                requestData["Pin2"] = string.IsNullOrEmpty(requestData["Pin2"].ToSafeString()) ? "11111" : requestData["Pin2"];
            else
                requestData["Pin2"] = "11111";

            if (requestData.ContainsKey("Cvv2"))
                requestData["Cvv2"] = string.IsNullOrEmpty(requestData["Cvv2"].ToSafeString()) ? "123" : requestData["Cvv2"];
            else
                requestData["Cvv2"] = "123";

            if (requestData.ContainsKey("ExpireMonth"))
                requestData["ExpireMonth"] = string.IsNullOrEmpty(requestData["ExpireMonth"].ToSafeString()) ? "12" : requestData["ExpireMonth"];
            else
                requestData["ExpireMonth"] = "12";

            if (requestData.ContainsKey("ExpireYear"))
                requestData["ExpireYear"] = string.IsNullOrEmpty(requestData["ExpireYear"].ToSafeString()) ? "99" : requestData["ExpireYear"];
            else
                requestData["ExpireYear"] = "99";

            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(requestData.ToJson());
        }
    }
}