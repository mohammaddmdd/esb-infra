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
using Mediator.Ex.Safteh.RequestFinalize.Calculator.Shared;
using Mediator.Ex.Safteh.RequestFinalize.Calculator.Models;

//ESBEX-2753
namespace Mediator.Ex.Safteh.RequestFinalize.Calculator
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var bankSign = (dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.BankSignMediator}")?.JsonDeserialize<BankSignInputRequest>()) ?? throw new MediatorException("BankSignResponseIsNotValid", (int)RsCodeType.InvalidServerResponse);
                if (!bankSign.IsSuccess && bankSign.RsCode != (int)RsCodeType.SuccessResult)
                    throw new MediatorException("BankSignResponseIsUnsuccess", (int)RsCodeType.ProblemInBankSignatureTryAgainFewMinutes);
                else
                {
                    if (bankSign.ResultData is null)
                        throw new MediatorException("BankSignResultDataIsNull", (int)RsCodeType.InvalidServerResponse);

                    var outputRequest = OutputRequest.Create(inputRequest, bankSign.ResultData);

                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;                    
                    dispatcherMessage.SetExtraValue(MediatorConst.OutputRequest, outputRequest.ToSafeJson());
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.RequestFinalizeMediator}", outputRequest.ToSafeJson());
                    dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{MediatorConst.TransferSatnaRequest}")?.ConvertToBytes();                    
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
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("TransferSatnaResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("TransferSatnaResponseIsNull", (int)RsCodeType.InvalidServerResponse);
                if (!response.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = Result.Set(response).ToSafeJson();
                    dispatcherMessage.FlowState = false;
                }
                else
                {
                    var body = dispatcherMessage.GetExtraValue<string>(MediatorConst.OutputRequest);
                    if (string.IsNullOrEmpty(body))
                        body = dispatcherMessage.BodyBytes.ConvertToString();

                    //var inputRequest = body.JsonDeserialize<Test>();
                    //var paymentId = await cacheService.QueuePopAsync<long>("Safteh");
                    //var data = Data.Set(inputRequest, response, paymentId);
                    //dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.RequestFinalizeMediator}", data.ToSafeJson());
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Response}-{MediatorConst.TransferSatnaRequest}", dispatcherMessage.EndPointResponse);
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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