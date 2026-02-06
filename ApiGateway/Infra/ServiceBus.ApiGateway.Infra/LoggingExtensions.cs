using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.IO;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Infra
{
    public static class LoggingExtensions
    {
        //private static readonly Action<ILogger, string, string, string, string, string, Exception> _requestStart;
        //private static readonly Action<ILogger, string, long, int, int, string, string, Exception> _requestEnd;
        private static readonly Action<ILogger, Dictionary<string, object>, Exception> _requestStart;
        private static readonly Action<ILogger, Dictionary<string, object>, Exception> _requestEnd;
        private static readonly Action<ILogger, Exception> _routingStart;
        private static readonly Action<ILogger, int, string, int, string, Exception> _routingInfo;
        private static readonly Action<ILogger, string, string, Exception> _signatureAuthenticationStart;
        private static readonly Action<ILogger, string, Exception> _deprecatedPathAndQuery;
        private static readonly Action<ILogger, string, string, string, string, Exception> _dataToSign;
        private static readonly Action<ILogger, string, Exception> _jwtAuthenticationStart;
        private static readonly Action<ILogger, string, string, Exception> _jwtTokenPayload;
        private static readonly Action<ILogger, int, string, Exception> _successfulAuthentication;
        private static readonly Action<ILogger, Exception> _invalidAuthenticationSchema;
        private static readonly Action<ILogger, Exception> _redirectRequestStart;
        private static readonly Action<ILogger, int, Exception> _infoOfPreparingRedirect;

        private static readonly Action<ILogger, string, string, string, int, Exception> _esbSendResponse;
        private static readonly Action<ILogger, string, Exception> _jwtAuthenticationError;
        private static readonly Action<ILogger, string, Exception> _signatureAuthenticationError;
        private static readonly Action<ILogger, Exception> _remoteIpAddressIsInCDNs;
        private static readonly Action<ILogger, string, Exception> _callGetAsyncMethodFromCacheStore;
        private static readonly Action<ILogger, string, TimeSpan?, Exception> _callSetAsyncMethodFromCacheStore;
        private static readonly Action<ILogger, string, Exception> _callRemoveAsyncMethodFromCacheStore;
        private static readonly Action<ILogger, string, object, Exception> _callGetSetMembersAsyncMethodFromCacheStore;
        private static readonly Action<ILogger, string, object, Exception> _callSetHashAsyncMethodFromCacheStore;
        private static readonly Action<ILogger, string, object, Exception> _callGetHashAsyncMethodFromCacheStore;
        private static readonly Action<ILogger, string, string, Exception> _callHashIncrementAsyncMethodFromCacheStore;

        private static readonly Action<ILogger, string, Exception> _callGetAsyncMethodFromCacheItem;
        private static readonly Action<ILogger, string, TimeSpan?, Exception> _callSetAsyncMethodFromCacheItem;
        private static readonly Action<ILogger, string, Exception> _callRemoveAsyncMethodFromCacheItem;
        private static readonly Action<ILogger, string, object, Exception> _callGetSetMembersAsyncMethodFromCacheItem;
        private static readonly Action<ILogger, string, object, Exception> _callSetHashAsyncMethodFromCacheItem;
        private static readonly Action<ILogger, string, object, Exception> _callGetHashAsyncMethodFromCacheItem;
        private static readonly Action<ILogger, string, string, Exception> _callHashIncrementAsyncMethodFromCacheItem;



        private static readonly Action<ILogger, string, Exception> _cifAuthenticationStart;
        private static readonly Action<ILogger, string, Exception> _aesKeyEncryption;
        private const int _prefixEventId = 500;
        private static readonly Action<ILogger, string, Exception> _OAuth2AuthneticationStart;
        private static readonly Action<ILogger, string, Exception> _invalidJwtToken;


        static LoggingExtensions()
        {
            //_requestStart = LoggerMessage.Define<string, string, string, string, string>(
            //    LogLevel.Information,
            //    new EventId(_prefixEventId + 1, "RequestStart"),
            //    "Request {HttpMethod} {Uri} from {IpAddress} - {ClientIpAddress} - started. Headers: ({headers})");

            //long totalTime, int moduleId, int moduleApiId, string esbServiceCallTimes,string proxyServiceCallTimes, string arrivalDateTime , string requestAddress
            //_requestEnd = LoggerMessage.Define<string, long, int, int, string, string>(
            //    LogLevel.Information,
            //    new EventId(_prefixEventId + 2, "RequestEnd"),
            //   "Request Ended ReqUrl:{requestAddress} - TotalTime:{TotalTime}ms - ModuleId:{moduleId} - ModuleApiId:{moduleApiId} - EsbServiceCallTimes:{esbServiceCallTimes} - ProxyServiceCallTimes:{proxyServiceCallTimes}");

            _requestStart = LoggerMessage.Define<Dictionary<string, object>>(LogLevel.Information, new EventId(_prefixEventId + 1, "ReqStart"), "ReqStart:{obj}");

            _requestEnd = LoggerMessage.Define<Dictionary<string, object>>(LogLevel.Information, new EventId(_prefixEventId + 2, "ReqEnd"), "ReqEnd:{obj}");

            _routingStart = LoggerMessage.Define(
                LogLevel.Debug,
                new EventId(_prefixEventId + 3, "RoutingStart"),
                "RoutingMiddleware started");

            _routingInfo = LoggerMessage.Define<int, string, int, string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 4, "RoutingInfo"),
                "Found routing. Module: ({ModuleId}), {ModuleName}, ModuleApi: ({ModuleApiId}), {ModuleApiName}");

            _signatureAuthenticationStart = LoggerMessage.Define<string, string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 5, "SignatureAuthenticationStart"),
                "SignAuthHandler started. apiKey: {ApiKey}, sig: {SignatureLog}");

            _deprecatedPathAndQuery = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 6, "DeprecatedPathAndQuery"),
                "Deprecated Path&Query. ApiKey: {DeprecatedApiKey}");

            _dataToSign = LoggerMessage.Define<string, string, string, string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 7, "DataToSign"),
                "DataToSign is MethodType: {MethodType}, Path&Query: {PathAndQuery}, ApiKey: {ApiKey}, ReqBody: {RequestBody}");

            _jwtAuthenticationStart = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 8, "JwtAuthenticationStart"),
                "JwtAuthHandler started. auth:{Authorization}");

            _jwtTokenPayload = LoggerMessage.Define<string, string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 9, "JWTTokanPayload"),
                "ApiKey:{ApiKey}, RequestToken: {RequestToken}");

            _successfulAuthentication = LoggerMessage.Define<int, string>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 10, "SuccessfulAuthentication"),
                "Success auth. client: {ClientId}, schema: {AuthenticationSchema}");

            _invalidAuthenticationSchema = LoggerMessage.Define(
                LogLevel.Warning,
                new EventId(_prefixEventId + 11, "InvalidAuthenticationSchema"),
                "Invalid Auth Schema");

            _redirectRequestStart = LoggerMessage.Define(
                LogLevel.Trace,
                new EventId(_prefixEventId + 12, "RedirectRequestStart"),
                "RedirectMiddleware started");

            _infoOfPreparingRedirect = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 13, "InfoOfPreparingRedirect"),
                "Preparing req. SubscriptionApi ({SubscriptionApiId})");

            _esbSendResponse = LoggerMessage.Define<string, string, string, int>(
                LogLevel.Information,
                new EventId(_prefixEventId + 15, "ESBSendResponse"),
                "Sent response.ContentType:{ ResponseContentType}, Encoding:{ResponseContentEncoding}"
                + "Content: {ResponseContent}, StatusCode:{ResponseStatusCode}");

            _jwtAuthenticationError = LoggerMessage.Define<string>(
                LogLevel.Warning,
                new EventId(_prefixEventId + 16, "JWTAuthenticationError"),
                "{Message}");

            _signatureAuthenticationError = LoggerMessage.Define<string>(
                LogLevel.Warning,
                new EventId(_prefixEventId + 17, "SignatureAuthenticationError"),
                "{Message}");

            _remoteIpAddressIsInCDNs = LoggerMessage.Define(
                LogLevel.Warning,
                new EventId(_prefixEventId + 18, "RemoteIpAddressIsInCDNs"),
                "IsInCdns");

            _callGetAsyncMethodFromCacheStore = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 19, "CallGetAsyncMethodFromCacheStore"),
                "GetAsync method called. Key({Key})");

            _callSetAsyncMethodFromCacheStore = LoggerMessage.Define<string, TimeSpan?>(
               LogLevel.Information,
               new EventId(_prefixEventId + 20, "CallSetAsyncMethodFromCacheStore"),
               "SetAsync method called. Key({Key}) # Expiry:{@Expiry}");

            _callRemoveAsyncMethodFromCacheStore = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 21, "CallRemoveAsyncMethodFromCacheStore"),
                "RemoveAsync method called. Key({Key})");

            _callGetSetMembersAsyncMethodFromCacheStore = LoggerMessage.Define<string, object>(
                LogLevel.Information,
                new EventId(_prefixEventId + 22, "CallGetSetMembersAsyncMethodFromCacheStore"),
                "GetSetMembersAsync called. Key({Key}), Result:{@Result}");

            _callSetHashAsyncMethodFromCacheStore = LoggerMessage.Define<string, object>(
                LogLevel.Information,
                new EventId(_prefixEventId + 23, "CallSetHashAsyncMethodFromCacheStore"),
                "SetHashAsync called. Key({Key}), HashEntry:{@HashEntry}");

            _callGetHashAsyncMethodFromCacheStore = LoggerMessage.Define<string, object>(
                LogLevel.Information,
                new EventId(_prefixEventId + 24, "CallGetHashAsyncMethodFromCacheStore"),
                "GetHashAsync called. Key({Key}), Result:{@Result}");

            _callHashIncrementAsyncMethodFromCacheStore = LoggerMessage.Define<string, string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 25, "CallHashIncrementAsyncMethodFromCacheStore"),
                "HashInc called. Key({Key}), Field:{@Field}");



            _callGetAsyncMethodFromCacheItem = LoggerMessage.Define<string>(
            LogLevel.Debug,
            new EventId(_prefixEventId + 19, "CallGetAsyncMethodFromCacheItem"),
            "GetAsync method called. Key({Key})");

            _callSetAsyncMethodFromCacheItem = LoggerMessage.Define<string, TimeSpan?>(
               LogLevel.Information,
               new EventId(_prefixEventId + 20, "CallSetAsyncMethodFromCacheItem"),
               "SetAsync method called. Key({Key}) # Expiry:{@Expiry}");

            _callRemoveAsyncMethodFromCacheItem = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 21, "CallRemoveAsyncMethodFromCacheItem"),
                "RemoveAsync method called. Key({Key})");

            _callGetSetMembersAsyncMethodFromCacheItem = LoggerMessage.Define<string, object>(
                LogLevel.Information,
                new EventId(_prefixEventId + 22, "CallGetSetMembersAsyncMethodFromCacheItem"),
                "GetSetMembersAsync called. Key({Key}), Result:{@Result}");

            _callSetHashAsyncMethodFromCacheItem = LoggerMessage.Define<string, object>(
                LogLevel.Information,
                new EventId(_prefixEventId + 23, "CallSetHashAsyncMethodFromCacheItem"),
                "SetHashAsync called. Key({Key}), HashEntry:{@HashEntry}");

            _callGetHashAsyncMethodFromCacheItem = LoggerMessage.Define<string, object>(
                LogLevel.Information,
                new EventId(_prefixEventId + 24, "CallGetHashAsyncMethodFromCacheItem"),
                "GetHashAsync called. Key({Key}), Result:{@Result}");

            _callHashIncrementAsyncMethodFromCacheItem = LoggerMessage.Define<string, string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 25, "CallHashIncrementAsyncMethodFromCacheItem"),
                "HashInc called. Key({Key}), Field:{@Field}");




            _cifAuthenticationStart = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 26, "CIFAuthenticationStart"),
                "CIFAuthHandler started. Nickname:{Nickname}");

            _aesKeyEncryption = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 27, "AesKeyEncryption"),
                "AesKeyEnc done. key: {KeyValue}");

            _OAuth2AuthneticationStart = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 28, "OAuth2AuthneticationStart"),
                "OAuth2Handler started. Token:{token}");

            _invalidJwtToken = LoggerMessage.Define<string>(
                LogLevel.Error,
                new EventId(_prefixEventId + 28, "TokenDecryptionFailed"),
                "Oauth2 authenticationhHandler. Error:{Message}");

        }

        public static void RequestStart(this ILogger logger, string httpMethod, string uri, string IpAddress, string clientIpAddress, string headers, string connectionId)
        {
            uri = uri.RemoveQueryStringKeys();

            var dic = new Dictionary<string, object>()
            {
                {"RequestAddress",uri },
                {"HttpMethod",httpMethod },
                {"SenderIpAddress", IpAddress },
                {"clientIpAddress",clientIpAddress },
                {"Headers",headers },
                {"ConnectionId", connectionId}
            };
            _requestStart(logger, dic, null);

            //_requestStart(logger, httpMethod, uri, IpAddress, clientIpAddress, headers, null);
        }
        public static void RequestEnd(this ILogger logger, long totalTime, string requestAddress, RequestResponseModel model = null, int? statusCode = 400, string rsCode = "", long backendCachTime = 0, long requestCacheTime = 0 )
        {
            var dic = new Dictionary<string, object>()
            {
                {"RequestAddress",requestAddress },
                {"TotalTime",totalTime },
                {"ModuleId",model?.Module?.Id ?? 0 },
                {"ModuleApiId", model?.Module?.RequestModuleApi?.Id ?? 0 },
                {"EsbResponseTimes", model?.EsbResponseTimes ?? "0" },
                {"ProxyResponseTimes",model?.ProxyResponseTimes ?? "0" },
                {"EsbResponseTotalTimes", model?.EsbResponseTimes.SumTotalTimes() ?? "0" },
                {"ProxyResponseTotalTimes",model?.ProxyResponseTimes.SumTotalTimes() ?? "0" },
                {"StatusCode",statusCode },
                {"ProxyIp",model?.EsbResponseMessage?.ProxyIP},
                {"ProxyEndPointUrl",model?.EsbResponseMessage?.ProxyEndPointUrl},
                {"ClientId",model?.Client?.Id},
                {"RsCode",rsCode},
                {"BackendCachTime",backendCachTime},
                {"RequestCacheTime",requestCacheTime}
            };
            _requestEnd(logger, dic, null);
            // _requestEnd(logger, $"{requestAddress} - StatusCode:{statusCode}", totalTime, model?.Module?.Id ?? 0, model?.Module?.RequestModuleApi?.Id ?? 0, model?.EsbResponseTimes ?? "NoServiceCall", model?.ProxyResponseTimes ?? "NoServiceCall", null);
        }

        public static string SumTotalTimes(this string times)
        {
            int sumTotal = 0;
            if (!string.IsNullOrWhiteSpace(times))
            {
                if (!times.Contains(";"))
                {
                    foreach (var item in times.Split(","))
                        sumTotal = CalculateTime(sumTotal, item);
                }
                else if (!times.Contains(","))
                {
                    foreach (var item in times.Split(";"))
                        sumTotal = CalculateTime(sumTotal, item);
                }

                return sumTotal.ToSafeString();
            }
            else
                return null;
        }

        private static int CalculateTime(int sumTotal, string time)
        {
            if (time.Contains(":"))
                sumTotal += time.SplitString(":")[1].ToSafeInt();
            else
                sumTotal += time.ToSafeInt();
            return sumTotal;
        }

        //public static string SumTotalTimes(this string times)
        //{
        //    if (!string.IsNullOrWhiteSpace(times))
        //        return (times.SplitString(",")?.Sum(x => x.ToSafeInt())).ToSafeString();
        //    else
        //        return null;
        //}

        public static void RoutingStart(this ILogger logger)
        {
            _routingStart(logger, null);
        }
        public static void RoutingInfo(this ILogger logger, int moduleId, string moduleName, int moduleApiId, string moduleApiName)
        {
            _routingInfo(logger, moduleId, moduleName, moduleApiId, moduleApiName, null);
        }
        public static void SignatureAuthenticationStart(this ILogger logger, string apiKey, string signatureLog)
        {
            _signatureAuthenticationStart(logger, apiKey, signatureLog, null);
        }
        public static void DeprecatedPathAndQuery(this ILogger logger, string apiKey)
        {
            _deprecatedPathAndQuery(logger, apiKey, null);
        }
        public static void DataToSign(this ILogger logger, string methodType, string pathAndQuery, string apiKey, byte[] requestBodyBytes, List<string> noLogItems, string contentType)
        {
            string requestBody = requestBodyBytes.GetRequestBodyLogMessage(noLogItems, contentType);
            pathAndQuery = pathAndQuery.RemoveQueryStringKeys(noLogItems);
            _dataToSign(logger, methodType, pathAndQuery, apiKey, requestBody, null);
        }
        public static void JWTAuthenticationStart(this ILogger logger, string authorization)
        {
            _jwtAuthenticationStart(logger, authorization, null);
        }
        public static void JWTTokenPayload(this ILogger logger, string apikey, string requestToken)
        {
            _jwtTokenPayload(logger, apikey, requestToken, null);
        }
        public static void SuccessfulAuthentication(this ILogger logger, int clientId, string authenticationSchema)
        {
            _successfulAuthentication(logger, clientId, authenticationSchema, null);
        }
        public static void InvalidAuthenticationSchema(this ILogger logger)
        {
            _invalidAuthenticationSchema(logger, null);
        }
        public static void RedirectRequestStart(this ILogger logger)
        {
            _redirectRequestStart(logger, null);
        }
        public static void InfoOfPreparingRedirect(this ILogger logger, int subscriptionApiId)
        {
            _infoOfPreparingRedirect(logger, subscriptionApiId, null);
        }

        public static void ESBSendResponse(this ILogger logger, string responseContentType, string responseContentEncoding, string responseContent, int statusCode)
        {
            _esbSendResponse(logger, responseContentType, responseContentEncoding, responseContent, statusCode, null);
        }
        public static void JWTAuthenticationError(this ILogger logger, Exception exception)
        {
            _jwtAuthenticationError(logger, exception.Message, exception);
        }
        public static void SignatureAuthenticationError(this ILogger logger, Exception exception)
        {
            _signatureAuthenticationError(logger, exception.Message, exception);
        }
        public static void RemoteIpAddressIsInCDNs(this ILogger logger, Exception exception)
        {
            _remoteIpAddressIsInCDNs(logger, null);
        }
        public static void CallGetAsyncMethodFromCacheStore(this ILogger logger, string key, object result)
        {
            _callGetAsyncMethodFromCacheStore(logger, key, null);
        }
        public static void CallSetAsyncMethodFromCacheStore(this ILogger logger, string key, TimeSpan? expiry)
        {
            _callSetAsyncMethodFromCacheStore(logger, key, expiry, null);
        }
        public static void CallRemoveAsyncMethodFromCacheStore(this ILogger logger, string key)
        {
            _callRemoveAsyncMethodFromCacheStore(logger, key, null);
        }
        public static void CallGetSetMembersAsyncMethodFromCacheStore(this ILogger logger, string key, object result)
        {
            _callGetSetMembersAsyncMethodFromCacheStore(logger, key, result, null);
        }
        public static void CallSetHashAsyncMethodFromCacheStore(this ILogger logger, string key, object result)
        {
            _callSetHashAsyncMethodFromCacheStore(logger, key, result, null);
        }
        public static void CallGetHashAsyncMethodFromCacheStore(this ILogger logger, string key, object result)
        {
            _callGetHashAsyncMethodFromCacheStore(logger, key, result, null);
        }
        public static void CallHashIncrementAsyncMethodFromCacheStore(this ILogger logger, string key, string field)
        {
            _callHashIncrementAsyncMethodFromCacheStore(logger, key, field, null);
        }


        public static void CallGetAsyncMethodFromCacheItem(this ILogger logger, string key, object result, LogState? logState)
        {
            //_callGetAsyncMethodFromCacheItem(logger, key, null);

            logger.LogWithState(
                message: $"GetAsync method called. Key({key})",
                logState: logState,
                eventId: new EventId(_prefixEventId + 19, "CallGetAsyncMethodFromCacheItem")
                );
		}
        public static void CallSetAsyncMethodFromCacheItem(this ILogger logger, string key, TimeSpan? expiry, LogState? logState)
        {
            //_callSetAsyncMethodFromCacheItem(logger, key, expiry, null);

			logger.LogWithState(
				message: $"SetAsync method called. Key({key}) # Expiry:{expiry}",
				logState: logState,
				eventId: new EventId(_prefixEventId + 20, "CallSetAsyncMethodFromCacheItem")
				);
		}
        public static void CallRemoveAsyncMethodFromCacheItem(this ILogger logger, string key)
        {
            _callRemoveAsyncMethodFromCacheItem(logger, key, null);
        }
        public static void CallGetSetMembersAsyncMethodFromCacheItem(this ILogger logger, string key, object result)
        {
            _callGetSetMembersAsyncMethodFromCacheItem(logger, key, result, null);
        }
        public static void CallSetHashAsyncMethodFromCacheItem(this ILogger logger, string key, object result)
        {
            _callSetHashAsyncMethodFromCacheItem(logger, key, result, null);
        }
        public static void CallGetHashAsyncMethodFromCacheItem(this ILogger logger, string key, object result)
        {
            _callGetHashAsyncMethodFromCacheItem(logger, key, result, null);
        }
        public static void CallHashIncrementAsyncMethodFromCacheItem(this ILogger logger, string key, string field)
        {
            _callHashIncrementAsyncMethodFromCacheItem(logger, key, field, null);
        }



        public static void OAuth2AuthneticationStart(this ILogger logger, string token)
        {
            _OAuth2AuthneticationStart(logger, token, null);
        }

        public static void OAuth2TokenDecryptionFailed(this ILogger logger, Exception exception)
        {
            _invalidJwtToken(logger, exception.Message, exception);
        }


        #region CIF Authentication
        public static void CIFAuthenticationStart(this ILogger logger, string nickname)
        {
            _cifAuthenticationStart(logger, nickname, null);
        }
        #endregion


        #region Harim
        public static void AesKeyEncryption(this ILogger logger, string keyValue)
        {
            _aesKeyEncryption(logger, keyValue, null);
        }
        #endregion
    }
}
