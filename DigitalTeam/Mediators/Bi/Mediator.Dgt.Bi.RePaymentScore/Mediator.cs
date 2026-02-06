using Mediator.Dgt.Bi.RePaymentScore.Models;
using Mediator.Dgt.Bi.RePaymentScore.Shared;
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
using System.Web;

namespace Mediator.Dgt.Bi.RePaymentScore
{
    /// <summary>
    /// ESBDGT-467
    /// سرویس محاسبه امتیاز بازپرداخت بدهی کاربر
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.EndPointModel.EndPointUri =
                HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri).Replace("{ApiKey}", dispatcherMessage.ApiOptions[Settings.Key]);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, logger);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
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
                    throw new MediatorException("RePaymentScoreResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message;
                if ((response.Report?.Any()).GetValueOrDefault(false))
                {
                    if (response.Report?.FirstOrDefault()?.Score != null)
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    else if (response.Report?.FirstOrDefault()?.ErrorCode == BIErrorCode.RecordNotFound)
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFoundGeneral);
                    else
                        message = await requestManager.GetThirdPartyResultMessages(ConstVariables.BiSource, response.Report?.FirstOrDefault()?.ErrorCode.ToSafeString());
                }
                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCode].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (response.Report?.FirstOrDefault() != null && duplicateCodes.Contains(response.Report.FirstOrDefault().ErrorCode.ToSafeString()))
                    message.FaMessage = response.Report?.FirstOrDefault()?.ErrorMsg;

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response.Report?.FirstOrDefault()?.ErrorMsg))
                    message.FaMessage = response.Report?.FirstOrDefault()?.ErrorMsg;

                var isSuccess = (message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFoundGeneral);

                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    response = null;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess).ToSafeJson();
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
