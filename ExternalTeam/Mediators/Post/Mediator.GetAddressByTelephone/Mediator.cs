using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Security.Cryptography;
using System;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.GetAddressByTelephone
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var requestItem = requestContents.JsonDeserialize<GetAddressRequest>();
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var url = mediatorOptions["PostUrl"];
            var username = mediatorOptions["PostUsername"];
            var password = mediatorOptions["PostPassword"];


            var token = ComputePostCodeHash(password, requestItem.AreaCode, requestItem.TelephoneNo);
            var messageHash = GetSha1(token);

            dispatcherMessage.EndPointModel.EndPointUri = url + $@"/restful/addresses/{requestItem.AreaCode}-{requestItem.TelephoneNo}?u={username}&h={messageHash}";
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "application/json; charset=utf-8";

            dispatcherMessage.EndPointModel.MethodName = "";

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager,
            IBackendCacheService cacheService)
        {
        }

        private static string GetSha1(string input)
        {
            using (var sha1 = new SHA1Managed())
            {
                var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                    sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        public static string ComputePostCodeHash(string password, string param1 = null, string param2 = null, string param3 = null)
        {
            var sb = new StringBuilder(password + "#");
            if (!string.IsNullOrEmpty(param1))
                sb.Append(param1 + "#");
            if (!string.IsNullOrEmpty(param2))
                sb.Append(param2 + "#");
            if (!string.IsNullOrEmpty(param3))
                sb.Append(param3 + "#");
            sb.Append(DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            return sb.ToString();
        }
    }
}
