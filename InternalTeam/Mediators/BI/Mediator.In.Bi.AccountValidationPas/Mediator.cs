using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.Bi.AccountValidationPas.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Bi.AccountValidationPas
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.EndPointModel.EndPointUri += dispatcherMessage.ApiOptions["AccountValidationPasKey"];
                dispatcherMessage.EndPointModel.QueryStrings = GenerateQueryStringRequest(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    if (responseModel.Report.Any() && responseModel.Report.All(x => x.ERROR_CODE == "0"))
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                    }
                    else if(responseModel.Report == null || !responseModel.Report.Any())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        message.FaMessage = responseModel.Report.FirstOrDefault()?.ERROR_DESC;
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        #region Private Methods
        private Dictionary<string, string> GenerateQueryStringRequest(RequestModel requestModel)
        {
            return new Dictionary<string, string>
            {
                {"P_DEPOSIT_NUMBERS",string.Join(",", requestModel.DepositNumbers)},
                {"P_TO_DATE", requestModel.ToDate.Replace("/","")},
                {"P_FROM_DATE", requestModel.FromDate.Replace("/","")}
            };
        }
        #endregion
    }
}
