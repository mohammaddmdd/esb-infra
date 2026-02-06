using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Shares;
using Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models;

namespace Mediator.Ex.Safteh.FinalizePublishRequest.Calculator
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var bankSign = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.BankSignMediator}")?.JsonDeserialize<BankSignInputRequest>();

                if (bankSign == null)
                    throw new MediatorException("BankSignResponseIsNotValid", (int)RsCodeType.InvalidServerResponse);

                if (!bankSign.IsSuccess && bankSign.RsCode != (int)RsCodeType.SuccessResult)
                    throw new MediatorException("BankSignResponseIsUnsuccess", (int)RsCodeType.FinalizePublishRequestPromissory);
                else
                {
                    if (bankSign.ResultData == null)
                        throw new MediatorException("BankSignResultDataIsNull", (int)RsCodeType.InvalidServerResponse);

                    var outputRequest = OutputRequest.Create(inputRequest, bankSign.ResultData);
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.FinalizePublishRequestPromissoryMediator}", outputRequest.ToSafeJson());
                    dispatcherMessage.SetExtraValue($"outputRequest", outputRequest.ToSafeJson());
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response is null)
                    throw new MediatorException("TransferSatnaResponseIsNull", 4129);
                else
                {
                    if (!response.IsSuccess)
                        dispatcherMessage.EndPointResponse = Result.Set(response).ToSafeJson();
                    else
                    {
                        var body = dispatcherMessage.GetExtraValue<string>("outputRequest");
                        if (string.IsNullOrEmpty(body))
                            body = dispatcherMessage.BodyBytes.ConvertToString();

                        var inputRequest = body.JsonDeserialize<Test>();
                        var paymentId = await cacheService.QueuePopAsync<long>("Safteh");
                        var data = Data.Set(inputRequest, response, paymentId);
                        dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.SAFTEH.FINALIZEPUBLISHREQUESTPROMISSORY", data.ToSafeJson());
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}