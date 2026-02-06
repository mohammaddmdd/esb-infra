using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Result.Shared;
using Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Result.Models;
using EsbResult = Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Result.Models.Result;

//ESBEX-2795
namespace Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPayment.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.PromissoryPublishFinalize}")?.JsonDeserialize<PromissoryPublishFinalizeInputRequest>();

                if (inputRequest is null)
                    throw new MediatorException("PromissoryPublishFinalizeIsNull", (int)RsCodeType.UnknownError);
                else if (!inputRequest.IsSuccess)
                    throw new MediatorException("PromissoryPublishFinalizeUnsuccess", (int)RsCodeType.UnknownError);
                else if (inputRequest?.ResultData is null)
                    throw new MediatorException("PromissoryPublishFinalizeResultDataIsNull", (int)RsCodeType.UnknownError);

                inputRequest.ResultData.UnSignedPdf = dispatcherMessage.GetExtraValue<string>(MediatorConst.UnSignedPdf);
                inputRequest.ResultData.RequestId = dispatcherMessage.GetExtraValue<string>(MediatorConst.RequestId);
                inputRequest.ResultData.PaymentId = dispatcherMessage.GetExtraValue<string>(MediatorConst.PaymentId);
                
                var transferSatnaRequestRes = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.TransferSatnaRequest}")?.JsonDeserialize<TransferSatnaRequestInputRequest>();

                if (transferSatnaRequestRes is null && (!dispatcherMessage.StaticValues.TryGetValue(MediatorConst.IsInquiry, out var isInquiry) || !isInquiry.ToSafeBool()))
                    throw new MediatorException("TransferSatnaRequestIsNull", (int)RsCodeType.UnknownError);

                if (!dispatcherMessage.StaticValues.TryGetValue(MediatorConst.ExSaftehV3HovitaVersion, out var version) || string.IsNullOrWhiteSpace(version))
                    version = ((int)VersionType.V1).ToString();

                var result = EsbResult.Set(inputRequest, transferSatnaRequestRes, version.ToSafeInt());

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
    }
}