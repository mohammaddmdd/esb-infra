using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.In.Satna.SearchSatnaDetailsFromCore.Models;
using ServiceBus.ApiGateway.Core.Business.Models;


namespace Mediator.In.Satna.SearchSatnaDetailsFromCore
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.INQUIRYSATNA.START");

                var requestModel = !string.IsNullOrEmpty(inputRequest) ?
                    inputRequest.JsonDeserialize<InputRequestModel>() :
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (!string.IsNullOrEmpty(requestModel.TransactionId))
                {
                    var tranKind = dispatcherMessage.GetExtraValue<string>("TransactionKind");
                    var kind = TransactionKind.Satna;
                    
                    if (!string.IsNullOrEmpty(requestModel.TypeId) && requestModel.TypeId.ToLower() == "b2c")
                        kind = TransactionKind.SatnaB2C;
                    else if (!string.IsNullOrEmpty(tranKind))
                    {
                        if (Enum.TryParse(tranKind, out TransactionKind transactionkind))
                        {
                            kind = transactionkind;
                        }
                    }
                    var trxResult = await requestManager.GetRequestTransactionId(dispatcherMessage, requestModel.TransactionId, kind);
                    if (trxResult.IsSuccess)
                        requestModel.TransactionId = trxResult.RequestTransactionId;
                    else
                        throw new MediatorException("Error in Get RequestTrxId", trxResult.RsCode);
                }

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, requestModel);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            
            {
                dynamic deserializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (deserializedResult is ResponseModel responseModel)
                {
                    Message message;
                    if (responseModel.C2CReturnVOList?.C2CReturnVO != null && responseModel.C2CReturnVOList.C2CReturnVO.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1122);
                        if (!string.IsNullOrEmpty(responseModel.errorMessage))
                        {
                        message.FaMessage = responseModel.errorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var generalModel = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";

                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
