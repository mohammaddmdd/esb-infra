using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.BTM.GetFilteredPayaTransactionList.Models;
using Mediator.BTM.GetFilteredPayaTransactionList.Shares;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.BTM.GetFilteredPayaTransactionList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = body.JsonDeserialize<InputRequest>();

                var fromRegistrationDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.FromRegistrationDate);
                var toRegistrationDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.ToRegistrationDate);
                var fromTransferDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.FromTransferDate);
                var toTransferDate = dispatcherMessage.GetExtraValue<DateTime?>(MediatorConst.ToTransferDate);

                var outputRequest = OutputRequest.Create(inputRequest, dispatcherMessage.RequestId, fromRegistrationDate, toRegistrationDate, fromTransferDate, toTransferDate);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(MediatorConst.UnknownErrorMessage, (int)ShaparakErrorCode.PublicError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    dispatcherMessage.SetExtraValue(MediatorConst.IsBtmError, true);
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException(MediatorConst.UnknownErrorMessage, (int)ShaparakErrorCode.PublicError);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();

                    if (response is null)
                        throw new MediatorException(MediatorConst.UnknownErrorMessage, (int)ShaparakErrorCode.PublicError);

                    if (response.ResultData is null || !response.ResultData.Any())
                    {
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        dispatcherMessage.EndPointResponse = ((Array[])null).ToSafeJson();
                        dispatcherMessage.FlowState = false;                        
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        var result = SuccessResult.Create(message, response);

                        if (dispatcherMessage.GetExtraValue<bool>(MediatorConst.IsShaparakRequest))
                        {
                            #region UNSUCCESS results

                            var unsuccessPayaTransactionList = result.ResultData.Where(x => !x.IsSuccess).ToList();
                            var unsuccessResult = unsuccessPayaTransactionList != null && unsuccessPayaTransactionList.Any() ? unsuccessPayaTransactionList.ToSafeJson() : string.Empty;

                            dispatcherMessage.SetExtraValue(MediatorConst.UnsuccessPayaTransactions, unsuccessResult);

                            #endregion

                            #region SUCCESS results
                            var successfullPayaTransactionList = result.ResultData.Where(x => x.IsSuccess).ToList();
                            var successResult = successfullPayaTransactionList != null && successfullPayaTransactionList.Any() ? successfullPayaTransactionList.ToSafeJson() : string.Empty;

                            dispatcherMessage.SetExtraValue(MediatorConst.SuccessPayaTransactions, successResult);
                            #endregion
                        }

                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    }

                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(MediatorConst.UnknownErrorMessage, (int)ShaparakErrorCode.PublicError);
            }
        }
    }
}
