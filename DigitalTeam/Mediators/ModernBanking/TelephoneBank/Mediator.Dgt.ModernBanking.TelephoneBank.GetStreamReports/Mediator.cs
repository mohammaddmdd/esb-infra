using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Helpers;
using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models;
using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Shared;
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

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports
{
    /// <summary>
    /// ESBDGT-394
    /// دریافت گزارش پیغام صوتی ارسال شده (استریمی)
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (inputRequest.Limit.IsExceded(dispatcherMessage.ApiOptions[Settings.MaxLimit].ToSafeInt()))
                    throw new MediatorException(ConstVariables.MaxLimitError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.InvalidValue, ConstVariables.PropertyLimit, ConstVariables.PropertyLimit, null));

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
                    throw new MediatorException("GetStreamReportsResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message = new Message();
                if (response.Success.GetValueOrDefault(false))
                {
                    if ((response.Data?.Items?.Any()).GetValueOrDefault(false))
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFound);
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.ModernBankingTelephoneBankSource, response.Code.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.Code.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                var isSuccess = (message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFound);
                dispatcherMessage.EndPointResponse = Result.Create(response, message, isSuccess).ToSafeJson();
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