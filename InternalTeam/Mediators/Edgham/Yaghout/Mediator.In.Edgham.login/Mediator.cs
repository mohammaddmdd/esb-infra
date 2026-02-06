using System;
using System.Threading.Tasks;
using System.Xml;
using Mediator.In.Edgham.login.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using static Mediator.In.Edgham.login.Models.ResultModel;

namespace Mediator.In.Edgham.login
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var bankName = dispatcherMessage.GetExtraValue<string>("BankName");
                var redisKey = bankName + "YaghoutSessionIdKey";
                dispatcherMessage.SetExtraValue("RedisKey", redisKey);

                var sessionIdObject = await cacheService.GetKey<string>(redisKey);

                SessionObject sessionIdDeserializedObject = null;
                if (!string.IsNullOrEmpty(sessionIdObject))
                    sessionIdDeserializedObject = sessionIdObject.JsonDeserialize<SessionObject>();

                var totalSessionIdExpiration = dispatcherMessage.ApiOptions["YaghoutTotalSessionIdExpiration"];
                double totalExpiration = default;
                if (!string.IsNullOrEmpty(totalSessionIdExpiration))
                    totalExpiration = double.Parse(totalSessionIdExpiration);

                if (sessionIdDeserializedObject == null || sessionIdDeserializedObject.InitialDateTime.AddMilliseconds(totalExpiration) < DateTime.Now)
                {
                    var redisLock = bankName + "YaghoutLock";
                    dispatcherMessage.SetExtraValue("RedisLock", redisLock);
                    await cacheService.GetLock(redisLock);
                    dispatcherMessage.SetExtraValue("SetLock", true);
                    sessionIdObject = await cacheService.GetKey<string>(redisKey);
                    sessionIdDeserializedObject = null;

                    if (!string.IsNullOrEmpty(sessionIdObject))
                        sessionIdDeserializedObject = sessionIdObject.JsonDeserialize<SessionObject>();

                    if (sessionIdDeserializedObject == null || sessionIdDeserializedObject.InitialDateTime.AddMilliseconds(totalExpiration) < DateTime.Now)
                    {
                        SendRequestToYaghout(dispatcherMessage);
                        return;
                    }
                }
                await SetSessionId(dispatcherMessage, cacheService, sessionIdDeserializedObject);
            }
            catch (MediatorException)
            {
                var redisLock = dispatcherMessage.GetExtraValue<string>("RedisLock");
                if (!string.IsNullOrEmpty(redisLock))
                    await cacheService.ReleaseLock(redisLock);
                throw;
            }
            catch (Exception exception)
            {
                var redisLock = dispatcherMessage.GetExtraValue<string>("RedisLock");
                if (!string.IsNullOrEmpty(redisLock))
                    await cacheService.ReleaseLock(redisLock);

                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);

                    var sessionIdXmlObject = xmlDoc.GetElementsByTagName("sessionId");
                    var sessionId = sessionIdXmlObject?.Item(0)?.InnerText;

                    if (!string.IsNullOrEmpty(sessionId))
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, sessionId);
                        dispatcherMessage.SetExtraValue("SessionId", sessionId);

                        var expiry = dispatcherMessage.ApiOptions["YaghoutCacheExpireDate"];
                        var redisKey = dispatcherMessage.GetExtraValue<string>("RedisKey");
                        await cacheService.SetAsync(redisKey, new { SessionId = sessionId, InitialDateTime = DateTime.Now }.ToJson(),
                        TimeSpan.FromMilliseconds(double.Parse(expiry)));
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                        dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                    dispatcherMessage.FlowState = false;
                }

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            finally
            {

                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("RedisLock"));
                dispatcherMessage.ContentType = "application/json";
            }
        }

        #region Private Methods
        private static async Task SetSessionId(DispatcherMessage dispatcherMessage, IBackendCacheService cacheService, SessionObject sessionObject)
        {
            if (dispatcherMessage.GetExtraValue<bool>("SetLock"))
                await cacheService.ReleaseLock(dispatcherMessage.GetExtraValue<string>("RedisLock"));

            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.SetExtraValue("SessionId", sessionObject.SessionId);
            dispatcherMessage.SetExtraValue("SessionInitialDateTime", sessionObject.InitialDateTime);
        }

        private void SendRequestToYaghout(DispatcherMessage dispatcherMessage)
        {
            var delay = dispatcherMessage.ApiOptions["YaghoutLoginServiceDelay"];
            if (!string.IsNullOrEmpty(delay))
                Task.Delay(int.Parse(delay)).Wait();
            dispatcherMessage.SecondaryBodyBytes = GenerateXmlRequest(dispatcherMessage).ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private string GenerateXmlRequest(DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.GetExtraValue<string>("YaghoutUserName");
            var password = dispatcherMessage.GetExtraValue<string>("YaghoutPassword");

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ser=""http://service.yaghut.modern.tosan.com/"">
   <soapenv:Header/>
    <soapenv:Body>
        <ser:loginStatic>
            <!--Optional:-->
             <context>
                <!--Zero or more repetitions:-->
                  <data>
                     <!--Optional:-->
                      <key ></key>
                      <!--Optional:-->
                       <value></value>
                    </data>
                 </context>
                 <!--Optional:-->
                  <request>
                     <!--Optional:-->
                      <password>{password}</password>
                      <username>{username}</username>
                   </request>
                </ser:loginStatic>
              </soapenv:Body>
            </soapenv:Envelope>";
        }
        #endregion
    }
}
