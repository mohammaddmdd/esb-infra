using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Cms.GetCardDepositNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var request = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes).JsonDeserialize<RequestModel>();
            var mediatorOptions = dispatcherMessage.ApiOptions;

            var userName = mediatorOptions["CMSHttpUsername"];
            var password = mediatorOptions["CMSHttpPassword"];

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                {"serviceName","getCardAllDepositNumbers"},
                {"userName",userName},
                {"password",password},
                {"cardPAN",request.CardNumber},
            };
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "application/json";

        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string responseResult;
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardDepositsVO>();
                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

                if (message.RsCode == 1)
                {
                    dispatcherMessage.SetExtraValue("DepositNumber", response.MainDepositNumber);
                    responseResult = SetSuccessMessage(response, message);
                }
                else
                {
                    responseResult = SetUnSuccessMessage(message, response.Message);
                    dispatcherMessage.FlowState = false; 
                }
            }
            catch (Exception ex)
            {

                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                responseResult = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage,
                }.ToJson();
                dispatcherMessage.FlowState = false;

            }
            dispatcherMessage.EndPointResponse = responseResult;
            dispatcherMessage.ContentType = "application/json";
        }

        private string SetSuccessMessage(CardDepositsVO depositsVO, Message message)
        {
            var result = new ResultModel
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                MainDepositNumber = depositsVO.MainDepositNumber, 
                ResultData = new List<AccountNumber>() 
            };

            foreach (var subAccount in depositsVO.SubsidiaryAccountNumbers)
            {
                result.ResultData.Add(new AccountNumber { SubAccountNumber = subAccount.String } );
            }
            return result.ToSafeJson();
        }

        private string SetUnSuccessMessage(Message message, string cmsMessage)
        {
            return new 
            {
                IsSuccess = false,
                message.RsCode,
                Message = cmsMessage
            }.ToJson();
        }
    }
}
