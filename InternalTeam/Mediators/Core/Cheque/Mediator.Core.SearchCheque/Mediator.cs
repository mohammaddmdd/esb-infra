using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mediator.Core.SearchCheque.Models;
using Mediator.Core.SearchCheque.Helpers;

namespace Mediator.Core.SearchCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                var body = dispatcherMessage.GetExtraValue<string>("SearchChequeRequest");
                body = string.IsNullOrEmpty(body) ? dispatcherMessage.BodyBytes.ConvertToString() : body;
                var requestItem = body.JsonDeserialize<InputRequestModel>();

                await Validator.ValidateRequest(requestItem);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.CreateRequest(dispatcherMessage, requestItem);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic serializeResult = null;
            await Policy<dynamic>
                   .Handle<InvalidOperationException>()
                   .FallbackAsync(async (cancellationToken) =>
                       await Policy<dynamic>
                           .Handle<InvalidOperationException>()
                           .FallbackAsync(async (secondCancellationToken) => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                           .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>()))
                   .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

            try
            {
                if (serializeResult is ResponseModel responseModel)
                {
                    if (responseModel.ChequeSearchReturnVO != null && responseModel.ChequeSearchReturnVO.Any())
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel?.ChequeSearchReturnVO.FirstOrDefault()?.RsCode ?? "");
                        if (message.RsCode == 1)
                        {
                            var response = ResultModel.Set(message, responseModel.ChequeSearchReturnVO);
                            dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", response.ResultData?.FirstOrDefault()?.CommittedDepositNumber);
                            dispatcherMessage.SetExtraValue("OldIban", responseModel.ChequeSearchReturnVO.FirstOrDefault()?.OldOwnerIban);
                            dispatcherMessage.EndPointResponse = response.ToJson();
                            dispatcherMessage.SetExtraValue("BranchCode", response.ResultData?.FirstOrDefault()?.OwnerBranchCode);
                        }
                        else
                        {
                            message.FaMessage = responseModel?.ChequeSearchReturnVO.FirstOrDefault()?.ErrorMessage ?? message.FaMessage;
                            dispatcherMessage.EndPointResponse = ResultModel.Set(message).ToJson();
                            dispatcherMessage.FlowState = false;
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1208);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message).ToJson();
                        dispatcherMessage.FlowState = false;
                    }
                }
                else if (serializeResult is List chequeList)
                {
                    if (chequeList.ChequeSearchReturnVO != null && chequeList.ChequeSearchReturnVO.Any())
                        {
                            var message = await requestManager.GetThirdPartyResultMessages("Core", chequeList?.ChequeSearchReturnVO.FirstOrDefault()?.RsCode ?? "");
                            if (message.RsCode == 1)
                            {
                                var response = ResultModel.Set(message, chequeList.ChequeSearchReturnVO);
                                dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", response.ResultData?.FirstOrDefault()?.CommittedDepositNumber);
                                dispatcherMessage.SetExtraValue("OldIban", chequeList.ChequeSearchReturnVO.FirstOrDefault()?.OldOwnerIban);
                                dispatcherMessage.EndPointResponse = response.ToJson();
                                dispatcherMessage.SetExtraValue("BranchCode", response.ResultData?.FirstOrDefault()?.OwnerBranchCode);
                            }
                            else
                            {
                                message.FaMessage = chequeList?.ChequeSearchReturnVO.FirstOrDefault()?.ErrorMessage ?? message.FaMessage;
                                dispatcherMessage.EndPointResponse = ResultModel.Set(message).ToJson();
                                dispatcherMessage.FlowState = false;
                            }
                        }                     
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1208);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message).ToJson();
                        dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    message.FaMessage = model?.errorMessage ?? message.FaMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message).ToJson();
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("SearchChequeResponse", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutflowException", ex);
                throw new MediatorException("OutflowException", 0);
            }
        }
    }
}
