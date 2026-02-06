using Mediator.In.Samsonite.SearchCustomer.Helper;
using Mediator.In.Samsonite.SearchCustomer.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Web;

namespace Mediator.In.Samsonite.SearchCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var token = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.OAUTH.GETTOKEN")?.JsonDeserialize<TokenResponseModel>();
                CommonHelper.AddHeader(dispatcherMessage, token);
                //CommonHelper.ValidateInput(dispatcherMessage, request);
                OutputRequestModel.CreateRequestModel(dispatcherMessage, request);
                var querystrings = new Dictionary<string, string>
                        {
                            {"page","0"},
                            {"size", "10"}
                        };
                dispatcherMessage.EndPointModel.QueryStrings = querystrings;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhandeledInflowExc", ex);
                throw new MediatorException("UnhandeledInflowExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (dispatcherMessage.IsSuccessStatusCode && string.IsNullOrEmpty(response.Error))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, response);
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("SamsonitePanel", response.Status);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhandeledOutflowExc", ex);
                throw new MediatorException("UnhandeledOutflowExc", 0);
            }
        }
    }
}
