using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Pol.PolCallback.Helpers;
using Mediator.Pol.PolCallback.Shared;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Mediator.Pol.PolCallback
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useTimeDifference = bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]);
            try
            {
                dispatcherMessage.SetExtraValue("RequestEntranceDateTime", dispatcherMessage.RequestResponse.RequestDateTime);
                
                if (!dispatcherMessage.RequestHeaders.TryGetValue("x-message-type", out var messageType) || string.IsNullOrWhiteSpace(messageType.FirstOrDefault()))
                {
                    (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
                    throw new MediatorException("InvalidRequestHeaders", 1038, new object[] { MediatorConst.GregorianDateTime, gregorianDateTime, MediatorConst.SolarDateTime, solarDateTime });
                }

                switch (dispatcherMessage.RequestHeaders.GetValue("x-message-type")?.FirstOrDefault()?.ToLower())
                {
                    case MediatorConst.Pain001:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-Pain001-Endpoint");
                        break;
                    case MediatorConst.Pain002:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-Pain002-Endpoint");
                        break;
                    case MediatorConst.Pain007:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-Pain007-Endpoint");
                        break;
                    case MediatorConst.Pain009:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-Pain009-Endpoint");
                        break;
                    case MediatorConst.Acmt024:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-Acmt024-Endpoint");
                        break;                    
                    case MediatorConst.Pacs002:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-Pacs002-Endpoint");
                        break;
                    case MediatorConst.Pacs004:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-Pacs004-Endpoint");
                        break;
                    case MediatorConst.Pacs008:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-Pacs008-Endpoint");
                        break;
                    case MediatorConst.Notification:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-Notification-Endpoint");
                        break;
                    case MediatorConst.AuthorizeRequest:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-AuthorizeRequest-Endpoint");
                        break;
                    case MediatorConst.SyntaxError:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-SyntaxError-Endpoint");
                        break;
                    case MediatorConst.SemanticError:
                        dispatcherMessage.EndPointModel.EndPointUri += CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "Ex-Pol-SemanticError-Endpoint");
                        break;
                    default:
                        {
                            (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
                            throw new MediatorException("InvalidMessageType", 1038, new object[] { MediatorConst.GregorianDateTime, gregorianDateTime, MediatorConst.SolarDateTime, solarDateTime });
                        }
                }
            }            
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
                throw new MediatorException(ex.Message, 0, new object[] { MediatorConst.GregorianDateTime, gregorianDateTime, MediatorConst.SolarDateTime, solarDateTime });
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useTimeDifference = bool.Parse(dispatcherMessage.ApiOptions["PolUseTimeDifference"]);
            try
            {
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                (DateTime gregorianDateTime, DateTime solarDateTime) = SetResponseTimeHeaders(dispatcherMessage, useTimeDifference);
                throw new MediatorException(ex.Message, 0, new object[] { MediatorConst.GregorianDateTime, gregorianDateTime, MediatorConst.SolarDateTime, solarDateTime });
            }
        }

        #region PrivateMethods

        private static (DateTime, DateTime) SetResponseTimeHeaders(DispatcherMessage dispatcherMessage, bool useTimeDifference)
        {
            var timeDifference = DateTime.Now.Subtract(dispatcherMessage.GetExtraValue<DateTime>("RequestEntranceDateTime"));
            DateTime responseGregorianDateTime;
            PersianDateTimeHelper responseSolarDateTime;

            if (useTimeDifference)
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

            return (responseGregorianDateTime, responseSolarDateTime);
        }

        #endregion

    }
}
