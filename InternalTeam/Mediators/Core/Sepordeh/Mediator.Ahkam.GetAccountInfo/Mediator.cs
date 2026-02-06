using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Polly;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Customer = Mediator.Ahkam.GetAccountInfo.Models.Customer;
using ResultData = Mediator.Ahkam.GetAccountInfo.Models.ResultDataModel;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ahkam.GetAccountInfo.Models;
namespace Mediator.Ahkam.GetAccountInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var depositNumberOrIban = dispatcherMessage.GetExtraValue<string>("DepositNumberOrIBAN");

                if (string.IsNullOrEmpty(depositNumberOrIban) && dispatcherMessage.MediatorNamespaces.Any(a => a.ToLower().Contains("mediator.pichak.issuecheque")))
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(await requestManager.GetResultMessageByRsCode(1161));
                    return;
                }
                if (string.IsNullOrEmpty(depositNumberOrIban))
                    depositNumberOrIban = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>().DepositNumberOrIBAN;

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, depositNumberOrIban);

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic serializedResult = null;
            var endpointResponse = string.Empty;

            if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK)
            {
                try
                {
                    await Policy<dynamic>
                      .Handle<InvalidOperationException>()
                      .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                      .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                    if (serializedResult is ResponseModel accountVo)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("core", accountVo.RsCode);
                        if (message.RsCode == 1)
                        {
                            dispatcherMessage.SetExtraValue("AccountStatusCode", accountVo.AccountStatus.Code);
                            dispatcherMessage.SetExtraValue(dispatcherMessage.GetMediatorName().ToUpper() + "-AVAILABLEAMOUNTFORBLOCK", ResultDataModel.ExtractValueAsDecimal(accountVo.AvailableAmountForBlock));
                            endpointResponse = ResultModel.Create(message, accountVo);
                            dispatcherMessage.SetExtraValue("IsRial", accountVo.IsRial);

                        }
                        else
                        {
                            message.FaMessage = string.IsNullOrEmpty(accountVo.ErrorMessage) ? message.FaMessage : accountVo.ErrorMessage;
                            endpointResponse = ResultModel.Create(message);
                        }
                    }
                    else if (serializedResult is GeneralVO generalModel)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("core", generalModel.rsCode);
                        message.FaMessage = string.IsNullOrEmpty(generalModel.errorMessage) ? message.FaMessage : generalModel.errorMessage;
                        endpointResponse = ResultModel.Create(message);
                    }
                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch("OutFlowException", ex);
                    var depositNumberOrIban = dispatcherMessage.GetExtraValue<string>("DepositNumberOrIBAN");

                    if (string.IsNullOrEmpty(depositNumberOrIban))
                        throw new MediatorException("OutFlowException", 0);
                }
            }
            dispatcherMessage.SetExtraValue("AccountInfoResponse", endpointResponse);
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}