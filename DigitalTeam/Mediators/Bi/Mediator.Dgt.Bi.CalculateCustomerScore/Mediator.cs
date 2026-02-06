using Mediator.Dgt.Bi.CalculateCustomerScore.Models;
using Mediator.Dgt.Bi.CalculateCustomerScore.Shared;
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

namespace Mediator.Dgt.Bi.CalculateCustomerScore
{
    /// <summary>
    /// ESBDGT-634 ESBDGT-783
    /// محاسبه امتیاز باشگاه مشتریان
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.EndPointModel.EndPointUri =
                HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri).Replace("{Key}", dispatcherMessage.ApiOptions[Settings.Key]);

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
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("CalculateCustomerScoreResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message;
                var report = response.Report;
                if (report != null)
                {
                    if (report.Any())
                    {
                        if (report.FirstOrDefault().ErrorCode == BIErrorCode.Success)
                            message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                        else
                            message = await requestManager.GetThirdPartyResultMessages(ConstVariables.BiSource, report.FirstOrDefault().ErrorCode.ToSafeString());
                    }
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFoundGeneral);
                }
                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.UnknownError);

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCode].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (report?.FirstOrDefault() != null && duplicateCodes.Contains(report?.FirstOrDefault()?.ErrorCode.ToSafeString()))
                    message.FaMessage = report?.FirstOrDefault()?.ErrorDesc.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(report?.FirstOrDefault()?.ErrorDesc))
                    message.FaMessage = report?.FirstOrDefault()?.ErrorDesc.ToSafeString();

                var isSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFoundGeneral;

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
                logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}