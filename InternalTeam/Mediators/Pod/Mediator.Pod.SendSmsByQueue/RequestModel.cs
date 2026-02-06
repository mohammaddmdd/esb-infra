using System.Text.RegularExpressions;
using Mediator.Pod.SendSmsByQueue.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using static Mediator.Pod.SendSmsByQueue.RequestModel;

namespace Mediator.Pod.SendSmsByQueue
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string MessageBody { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> MobileNumbers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string SmsType { get; set; }

        public string Scheduler { get; set; }

        public bool IsBadRequest(string bankName, List<string> bankNamesForQueue, DispatcherMessage dispatcherMessage)
        {
            if (bankNamesForQueue.Any(x => string.Equals(x, bankName, StringComparison.OrdinalIgnoreCase)))
            {
                SmsTypeMappings.SmsTypeMap = dispatcherMessage.ApiOptions["PodSmsTypeMap"].SplitString(",")
                   .Select(map => map.SplitString(":"))
                   .ToDictionary(d => d[0], d => long.Parse(d[1]));

                if (!SmsTypeMappings.SmsTypeMap.Keys.Any(x => x.Equals(SmsType, StringComparison.OrdinalIgnoreCase)))
                    return true;
            }

            return MobileNumbers == null || !MobileNumbers.Any() || MobileNumbers.Any(a => !new Regex(@"09[0-9]{9}").IsMatch(a));
        }
        public static class SmsTypeMappings
        {
            public static Dictionary<string, long> SmsTypeMap { get; set; }
        }
        public string CreatePodRequest(string reqId, DispatcherMessage dispatcherMessage, string podToken)
        {
            var reqStep5 = new RequestFifthWrapper
            {
                content = MessageBody,
                mobileNumbers = MobileNumbers,
                scheduler = string.IsNullOrEmpty(Scheduler) ? null : Scheduler
            };
            var options = dispatcherMessage.ApiOptions;

            var providerMappings = options["PodServiceProviderMappings"]
                .ToSafeString().Split(',')
                .Select(a => new
                {
                    SmsType = a.Split(':')[0],
                    providerName = a.Split(':').Length == 2 ? a.Split(':')[1] : ""
                });

            var providerMapping = providerMappings.FirstOrDefault(a => a.SmsType.ToLower() == SmsType.ToLower());
            var smsTypeMap = SmsTypeMappings.SmsTypeMap.FirstOrDefault(x => x.Key.Equals(SmsType, StringComparison.OrdinalIgnoreCase));
            var reqStep4 = new RequestFourthWrapper
            {
                content = reqStep5,
                smsTypeId = smsTypeMap.Value,
                trackerId = reqId,
                serviceName = providerMapping?.providerName.ToSafeString()
            }.ToSafeJson();

            var token = string.IsNullOrEmpty(podToken) ? CommonHelper.GetConfig(dispatcherMessage, "PodToken") : podToken;

            var reqStep3 = new RequestThirdWrapper
            {
                body = reqStep4,
                headers = new RequestHeaders { apiToken = new List<string> { token } },
                method = "POST",
                uri = "/service/sms/"
            }.ToSafeJson();

            var reqStep2 = new RequestSecondWrapper
            {
                content = reqStep3,
                peerName = options["PodSmsPeerName"],
                ttl = options["PodSmsQueueTTL"].ToSafeInt()
            }.ToSafeJson();

            return new RequestFirstWrapper
            {
                content = reqStep2,
                type = 3,
                uniqueId = reqId
            }.ToSafeJson();
        }
    }


    public class RequestHeaders
    {
        public IList<string> apiToken { get; set; }
    }

    public class RequestFifthWrapper
    {
        public string content { get; set; }

        public IList<string> mobileNumbers { get; set; }

        public string scheduler { get; set; }
    }

    public class RequestFourthWrapper
    {
        public RequestFifthWrapper content { get; set; }

        public string sreviceName { get; set; }

        public long smsTypeId { get; set; }

        public string trackerId { get; set; }

        public string serviceName { get; set; }
    }

    public class RequestThirdWrapper
    {
        public string uri { get; set; }

        public string method { get; set; }

        public RequestHeaders headers { get; set; }

        public string body { get; set; }
    }

    public class RequestSecondWrapper
    {
        public string content { get; set; }

        public string peerName { get; set; }

        public long ttl { get; set; }
    }

    public class RequestFirstWrapper
    {
        public int type { get; set; } = 3;

        public string content { get; set; }

        public string uniqueId { get; set; }
    }

    public class SendSmsByChat
    {
        [JsonProperty("mobiles")]
        public List<string> Mobiles { get; set; }

        [JsonProperty("smsTypeId")]
        public long SmsTypeId { get; set; }

        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }

        [JsonProperty("tracker")]
        public string Tracker { get; set; }

        [JsonProperty("messageBody")]
        public string MessageBody { get; set; }

        [JsonProperty("ssoId", NullValueHandling = NullValueHandling.Ignore)]
        public string SsoId { get; set; }

        public static SendSmsByChat Create(string reqId, DispatcherMessage dispatcherMessage, RequestModel request, string ssoId)
        {
            var providerMappings = dispatcherMessage.ApiOptions["PodServiceProviderMappings"]
                .ToSafeString().Split(',')
                .Select(a => new
                {
                    SmsType = a.Split(':')[0],
                    providerName = a.Split(':').Length == 2 ? a.Split(':')[1] : ""
                });

            var providerMapped = providerMappings.FirstOrDefault(a => a.SmsType.ToLower() == request.SmsType.ToLower());
            return new SendSmsByChat
            {
                SmsTypeId = SmsTypeMappings.SmsTypeMap.GetValue(request.SmsType),
                ServiceName = providerMapped?.providerName,
                Mobiles = request.MobileNumbers,
                MessageBody = request.MessageBody,
                Tracker = reqId,
                SsoId = ssoId
            };
        }
    }

    public class SendSmsByChatFirstWrapper
    {
        [JsonProperty("smsRequest")]
        public SendSmsByChat SmsRequest { get; set; }

        public static SendSmsByChatFirstWrapper Create(string reqId, DispatcherMessage dispatcherMessage, RequestModel request, string ssoId)
        {
            return new SendSmsByChatFirstWrapper
            {
                SmsRequest = SendSmsByChat.Create(reqId, dispatcherMessage, request, ssoId)
            };
        }
    }
}