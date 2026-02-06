using Mediator.In.Bi.InquiryScore.Models;
using Mediator.In.Bi.InquiryScore.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Bi.InquiryScore
{
    /// <summary>
    /// استعلام امتیاز (کاپ کارت)
    /// ESBDGT-164, ESBDGT-479
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, logger);
                dispatcherMessage.EndPointModel.EndPointUri += dispatcherMessage.ApiOptions[Settings.Key];
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("InquiryScoreResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message;
                if (dispatcherMessage.IsSuccessStatusCode && response.Report != null && response.Report.Any())
                {
                    message = response.Report?.FirstOrDefault()?.ErrorCode == BIErrorCode.Success ?
                            await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult) :
                            await requestManager.GetThirdPartyResultMessages(ConstVariables.BISource, response.Report?.FirstOrDefault()?.ErrorCode);
                }
                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (response.Report?.FirstOrDefault() != null && duplicateCodes.Any(response.Report.FirstOrDefault().ErrorCode.ToSafeString().Contains))
                    message.FaMessage = response.Report?.FirstOrDefault()?.ErrorDesc;

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response.Report?.FirstOrDefault()?.ErrorDesc))
                    message.FaMessage = response.Report?.FirstOrDefault()?.ErrorDesc;

                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    response = null;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}