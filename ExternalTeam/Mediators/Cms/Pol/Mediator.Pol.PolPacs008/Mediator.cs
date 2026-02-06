using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Pol.PolPacs008
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                ValidateRequestHeaders(dispatcherMessage);

                var requestModel = await dispatcherMessage.BodyBytes.ConvertToString().XmlDeserialize<RequestModel>();
                requestModel.Validate();

                var requestDictionary = new Dictionary<string, string>()
                {
                    { "serviceName", "polPacs008" },
                    { "userName", dispatcherMessage.ApiOptions["CMSHttpUsername"] },
                    { "password", dispatcherMessage.ApiOptions["CMSHttpPassword"] },
                };

                requestModel.AddToDictionary(requestDictionary);

                dispatcherMessage.EndPointModel.QueryStrings = requestDictionary;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
                dispatcherMessage.IsSyncQueueRequest = Convert.ToBoolean(dispatcherMessage.ApiOptions["PolDotinIsSendSyncRequest"]);
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message);
                SetUnSuccessResponse(dispatcherMessage);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                SetUnSuccessResponse(dispatcherMessage);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if (Convert.ToBoolean(dispatcherMessage.ApiOptions["PolDotinIsSendSyncRequest"]))
                    {
                        var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                        var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                        if (message.RsCode == 1 || message.RsCode == 18)
                            SetSuccessResponse(dispatcherMessage);
                        else
                            SetUnSuccessResponse(dispatcherMessage);
                    }
                    else
                        SetSuccessResponse(dispatcherMessage);
                }
                else
                    SetUnSuccessResponse(dispatcherMessage);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                SetUnSuccessResponse(dispatcherMessage);
            }
        }

        #region Private Methods

        private void ValidateRequestHeaders(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-tx-id", out var txId) || string.IsNullOrWhiteSpace(txId?.FirstOrDefault()))
                throw new MediatorException("x-tx-id header is not set", 1038);

            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-creditor-bic", out var creditorBic) || string.IsNullOrWhiteSpace(creditorBic?.FirstOrDefault()))
                throw new MediatorException("x-creditor-bic header is not set", 1038);

            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-debtor-bic", out var debtorBic) || string.IsNullOrWhiteSpace(debtorBic?.FirstOrDefault()))
                throw new MediatorException("x-debtor-bic header is not set", 1038);

            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-ip-date-time-gregorian", out var gregorian) || string.IsNullOrWhiteSpace(gregorian?.FirstOrDefault()))
                throw new MediatorException("x-ip-date-time-gregorian header is not set", 1038);

            if (!dispatcherMessage.RequestHeaders.TryGetValue("x-ip-date-time-solar", out var solar) || string.IsNullOrWhiteSpace(solar?.FirstOrDefault()))
                throw new MediatorException("x-ip-date-time-solar header is not set", 1038);
        }

        private void SetSuccessResponse(DispatcherMessage dispatcherMessage)
        {
            SetResponseTimeHeaders(dispatcherMessage);

            dispatcherMessage.EndPointResponse = new
            {
                StatusCode = 200,
                Message = "Payment statement was received"
            }.ToJson();
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.FlowState = false;
        }

        private void SetUnSuccessResponse(DispatcherMessage dispatcherMessage)
        {
            SetResponseTimeHeaders(dispatcherMessage);

            dispatcherMessage.EndPointResponse = new
            {
                StatusCode = 400,
                Message = "Invalid message type"
            }.ToJson();

            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.FlowState = false;
        }

        private void SetResponseTimeHeaders(DispatcherMessage dispatcherMessage)
        {
            var timeDifference = DateTime.Now.Subtract(dispatcherMessage.GetExtraValue<DateTime>("RequestEntranceDateTime"));
            DateTime responseGregorianDateTime;
            PersianDateTimeHelper responseSolarDateTime;

            if (bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]))
            {
                var gregorianDate = DateTime.Parse(dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-gregorian")?.FirstOrDefault(g => g.Where(char.IsDigit).Count() == 14));
                var solarDate = PersianDateTimeHelper.Parselong(string.Join("", dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-solar")?.FirstOrDefault(s => s.Where(char.IsDigit).Count() == 14)?.Where(char.IsDigit)?.ToArray() ?? new char[0])?.PadRight(17, '0'));
                responseGregorianDateTime = gregorianDate.Add(timeDifference);
                responseSolarDateTime = solarDate.Add(timeDifference);
            }
            else
            {
                responseGregorianDateTime = DateTime.Now;
                responseSolarDateTime = new PersianDateTimeHelper(responseGregorianDateTime);
            }
            dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
            {
                { "x-ip-date-time-gregorian", new [] { responseGregorianDateTime.ToString("yyyy-MM-ddTHH:mm:ss") } },
                { "x-ip-date-time-solar", new [] { responseSolarDateTime.ToString("yyyy-MM-ddTHH:mm:ss") } }
            };
        }

        #endregion
    }
}
