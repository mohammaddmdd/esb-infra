using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;


namespace Mediator.ChargeReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                requestModel.FromDate = Regex.Replace(requestModel.FromDate, @"[^\d]", string.Empty);
                requestModel.ToDate = Regex.Replace(requestModel.ToDate, @"[^\d]", string.Empty);

                dispatcherMessage.SetExtraValue("model.Report", requestModel.ChargeType);
                if (IsBadRequest(requestModel))
                    throw new MediatorException("اطلاعات ورودي اشتباه مي باشد.", 1038);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.EndPointModel.EndPointUri += dispatcherMessage.ApiOptions["ChargeReportKey"];
                dispatcherMessage.EndPointModel.QueryStrings =
                    new Dictionary<string, string>{
                {"ACCOUNT_NUMBER",requestModel.AccountNumber },
                {"PAN_V",requestModel.Pan},
                {"RECEIVED_DT_F",requestModel.FromDate},
                {"RECEIVED_DT_V",requestModel.ToDate},
                {"TERMINAL_TYPE_V",requestModel.TerminalType}
                };
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var excpectedChargeType = dispatcherMessage.GetExtraValue<string>("model.Report");

                if (model.Report != null)
                    model.Report = model.Report.Where(a =>
                        string.IsNullOrWhiteSpace(a.CHARG_PRODUCT) ?
                            a.BILLPRODUCT == excpectedChargeType :
                            a.CHARG_PRODUCT == excpectedChargeType);

                if (model.Report != null && model.Report.Count() != 0)
                    dispatcherMessage.EndPointResponse = ResultModel.Set(await requestManager.GetResultMessageByRsCode(1), model).ToSafeJson();
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1016);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode
                    }.ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        private bool IsBadRequest(RequestModel model)
        {
            bool flag = false;
            if (!model.FromDate.IsPersianDateValid(out var FromDate))
                flag = true;
            else if (!model.ToDate.IsPersianDateValid(out var ToDate) && !flag)
                flag = true;
            else if (!flag && FromDate > ToDate)
                flag = true;
            else if (!flag && string.IsNullOrWhiteSpace(model.Pan) && string.IsNullOrWhiteSpace(model.AccountNumber))
                flag = true;

            return flag;
        }
    }
}
