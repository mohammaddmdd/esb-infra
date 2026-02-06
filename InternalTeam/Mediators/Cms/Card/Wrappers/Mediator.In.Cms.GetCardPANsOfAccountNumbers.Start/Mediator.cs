using Mediator.In.Cms.GetCardPANsOfAccountNumbers.Start.Helpers;
using Mediator.In.Cms.GetCardPANsOfAccountNumbers.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.InputValidation(inputRequestModel);
                if (inputRequestModel.AccountNumbers != null && inputRequestModel.AccountNumbers.Any(item => !string.IsNullOrWhiteSpace(item)))
                {
                    dispatcherMessage.SetExtraValue("AccountNumbers", inputRequestModel.AccountNumbers);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Cms.GetCardPANsOfAccountNumbers");
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
                    dispatcherMessage.ContentType = "application/json";
                }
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
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                var message = await requestManager.GetResultMessageByRsCode(responseModel.RsCode);
                if (message.RsCode == 1)
                {
                    var accountNumbers = responseModel.ResultData
                        .Where(item => item.IsSuccess)
                        .Select(item => item.ResultData.DepositNumber)
                        .ToList();
                    if (accountNumbers.Any())
                    {
                        dispatcherMessage.SetExtraValue("AccountNumbers", accountNumbers);
                    }
                    else
                    {
                        var inputRequestModel = dispatcherMessage.GlobalInputBody.JsonDeserialize<InputRequestModel>();
                        foreach (var iban in inputRequestModel.Ibans)
                        {
                            if (!responseModel.ResultData.Any(item => item.ResultData?.IbanNumber == iban))
                            {
                                responseModel.ResultData.Add(new ResultDataModel { ResultData = new InnerResultDataModel { IbanNumber = iban } });
                            }
                        }
                        responseModel.ResultData = responseModel.ResultData.Where(item => !string.IsNullOrEmpty(item.ResultData?.IbanNumber)).ToList();
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    logger.LogInformation(responseModel.ToJson());
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}