using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Pol.PolNotification
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.RequestHeaders.TryGetValue("x-notification-code", out var notifCode) || string.IsNullOrWhiteSpace(notifCode.FirstOrDefault()))
                    throw new MediatorException("x-notification-code NotSet", 1038);

                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var gregorianDate = dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-gregorian").FirstOrDefault();
                var solarDate = dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-solar").FirstOrDefault();

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
                {
                    {"userName", dispatcherMessage.ApiOptions["CMSHttpUsername"]},
                    {"password", dispatcherMessage.ApiOptions["CMSHttpPassword"]},
                    {"serviceName", "polNotification"},
                    {"notificationCode", requestItem.NotificationCode},
                    {"dateTimeGregorian", gregorianDate},
                    {"dateTimeSolar", solarDate},
                    {"notificationDescription", requestItem.NotificationDescription}
                };
                dispatcherMessage.IsSyncQueueRequest = Convert.ToBoolean(dispatcherMessage.ApiOptions["PolDotinIsSendSyncRequest"]);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException e)
            {
                logger.LogWarning(e.Message);
                SetFailedResponse(dispatcherMessage);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                SetFailedResponse(dispatcherMessage);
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
                        var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                        var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                        if (message.RsCode == 1 || message.RsCode == 18)
                            SetSuccessResponse(dispatcherMessage);
                        else
                            SetFailedResponse(dispatcherMessage);
                    }
                    else
                        SetSuccessResponse(dispatcherMessage);
                }
                else
                    SetFailedResponse(dispatcherMessage);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message,ex);
                SetFailedResponse(dispatcherMessage);
            }

        }

        #region PrivateMethods

        private void SetFailedResponse(DispatcherMessage dispatcherMessage)
        {
            SetResponseTimeHeaders(dispatcherMessage);
            dispatcherMessage.EndPointResponse = new
            {
                StatusCode = 400,
                Message = "Invalid message type",
            }.ToJson();
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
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

        private void SetResponseTimeHeaders(DispatcherMessage dispatcherMessage)
        {
            var timeDifference = DateTime.Now.Subtract(dispatcherMessage.GetExtraValue<DateTime>("RequestEntranceDateTime"));
            DateTime responseGregorianDateTime;
            PersianDateTimeHelper responseSolarDateTime;

            if (bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]))
            {
                var gregorianDate = DateTime.Parse(dispatcherMessage.RequestHeaders.GetValue("x-ip-date-time-gregorian")?.FirstOrDefault());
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
                { "x-ip-date-time-gregorian", new string[] { responseGregorianDateTime.ToString("yyyy-MM-ddTHH:mm:ss") } },
                { "x-ip-date-time-solar", new string[] { responseSolarDateTime.ToString("yyyy-MM-ddTHH:mm:ss") } }
            };
        }

        #endregion

    }
}
