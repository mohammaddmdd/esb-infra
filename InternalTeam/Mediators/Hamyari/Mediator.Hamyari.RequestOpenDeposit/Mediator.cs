using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Linq;
 

namespace Mediator.Hamyari.RequestOpenDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            var requestMessage = new
            {
                hamyarCode = requestItem.HamyarCode,
                deposit = requestItem.Deposit,
                depositTypeCode = requestItem.DepositTypeCode,
                amount = requestItem.Amount,
                projectCode = requestItem.ProjectCode,
                customerNumbers = requestItem.CustomerNumbers?.ToArray(),
                incapableCustomerInputModels = requestItem.IncapableCustomerInputModels?.Select(x=> new { number = x.Number , relationType = x.RelationType , portion = x.Portion }).ToList(),
                incapableWithdrawToolsTypes = requestItem.IncapableWithdrawToolsTypes
            }.ToJson();

            if (!dispatcherMessage.RequestHeaders.ContainsKey("ClientIP"))
                dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { dispatcherMessage.ClientIp });
            else
                dispatcherMessage.RequestHeaders["ClientIP"] = new[] { dispatcherMessage.ClientIp };

            dispatcherMessage.SecondaryBodyBytes = requestMessage.ConvertToBytes();
            dispatcherMessage.ContentType = "application/json-patch+json";
            dispatcherMessage.HttpMethod = HttpMethodType.Post;

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;
            try
            {

                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = SetSuccessResultMessage(message, response); 
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", response.ErrorCode.ToString());
                    if(response.ModelStateErrors !=null && response.ModelStateErrors.message!=null && response.ModelStateErrors.message.Any())
                        foreach( var error in response.ModelStateErrors.message ) {
                            response.Message += " - " +error; 
                        }
                    endpointResponse = SetErrorResult(message, response.Message); 
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("CastingExcepion", 0);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";

        }
        private string SetSuccessResultMessage(Message message, SuccessResponseModel successResponse)
        {
            return new ResultModel()
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = new ResultData
                {
                    RequestVersion = successResponse.requestVersion,
                    SerialNumber = successResponse.serialNumber
                }
            }.ToJson();
        }

        private string SetErrorResult(Message message , string errorMessage)
        {
            return new { 
                IsSuccess = false, 
                message.RsCode ,
                Message = errorMessage
            }.ToJson(); 
        }
    }

}
