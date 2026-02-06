using Mediator.In.Samsonite.ReverseIssueDocument.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Samsonite.ReverseIssueDocument
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var token = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.OAUTH.GETTOKEN")?.JsonDeserialize<TokenResponseModel>();


                // acessToken from RequestHeader? 
                if (!string.IsNullOrEmpty(token?.ResultData.AccessToken))
                {

                    if (dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    {
                        dispatcherMessage.RequestHeaders.Remove("Authorization");
                        dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { "Bearer " + token.ResultData.AccessToken });
                        dispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { "Bearer " + token.ResultData.AccessToken });
                    }
                    else
                    {
                        dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { "Bearer " + token.ResultData.AccessToken });
                        dispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { "Bearer " + token.ResultData.AccessToken });

                    }
                }



                dispatcherMessage.SecondaryBodyBytes = new OutputRequestModel()
                {
                    TransactionId = request.TransactionId,
                    BranchCode = request.BranchCode,
                }.ToJson().ConvertToBytes();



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
                var msg = await requestManager.GetThirdPartyResultMessages("SamsonitePanel", response.RsCode.ToSafeString());
                dispatcherMessage.EndPointResponse = new ResultModel()
                {
                    IsSuccess = msg.RsCode == 1,
                    RsCode = msg.RsCode,
                    Message = string.IsNullOrEmpty(response.Message) ? msg.FaMessage : response.Message,

                }.ToJson();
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
