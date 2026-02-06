using Microsoft.Extensions.Logging;
using Simulator.Shared.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Extensions;
using System.Globalization;

namespace Simulator.Infrastructure
{
    public class AuthenticationHandler : IAuthenticationHandler
    {
        public async Task<HandlerResult<bool>> AuthenticateAsync(Dictionary<string, string[]> requestHeaders, string sharedSecret, ILogger logger)
        {
            try
            {
                string authHeader = requestHeaders["Authorization"].FirstOrDefault();

                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Basic"))
                {
                    string encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
                    string usernamePassword = Encoding.UTF8.GetString(Convert.FromBase64String(encodedUsernamePassword));
                    var splitedValues = usernamePassword.Split(':');
                    var username = splitedValues[0];
                    var password = splitedValues[1];

                    var splittedPassword = password.Split(',');
                    var unixTimestamp = splittedPassword[1];
                    var hashUnixTimestamp = splittedPassword[2];

                    if (ToHMAC_SHA256(unixTimestamp, sharedSecret) == hashUnixTimestamp)
                        return await HandlerResultSuccess<bool>.Create(true);

                    return await HandlerResultFailed<bool>.Create(message: "AuthorizationFailed", data: false);
                }
                else
                    return await HandlerResultFailed<bool>.Create(message: "TheAuthorizationHeaderIsEitherEmptyOrIsn'tBasic.", data: false);
            }
            catch (Exception ex)
            {
                logger.LogError("AuthorizationExc:" + ex.Message);
                return await HandlerResultFailed<bool>.Create(message: "AuthorizationFailed:" + ex.Message, data: false);
            }
        }
        public async Task<HandlerResult<bool>> BasicAuthenticateAsync(Dictionary<string, string[]> requestHeaders, string username, string password, ILogger logger)
        {
            try
            {
                string authHeader = requestHeaders["Authorization"].FirstOrDefault();

                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Basic"))
                {
                    string encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
                    string usernamePassword = Encoding.UTF8.GetString(Convert.FromBase64String(encodedUsernamePassword));
                    var splitedValues = usernamePassword.Split(':');

                    var headerUsername = splitedValues[0];
                    var headerPassword = splitedValues[1];

                    var splittedPassword = headerPassword.Split(',');
                    var generatedAuth = CreateBasicAuth(username, password);
                    if (generatedAuth == authHeader)
                        return await HandlerResultSuccess<bool>.Create(true);

                    return await HandlerResultFailed<bool>.Create(message: "AuthorizationFailed", data: false);
                }
                else
                    return await HandlerResultFailed<bool>.Create(message: "TheAuthorizationHeaderIsEitherEmptyOrIsn'tBasic.", data: false);
            }
            catch (Exception ex)
            {
                logger.LogError("AuthorizationExc:" + ex.Message);
                return await HandlerResultFailed<bool>.Create(message: "AuthorizationFailed:" + ex.Message, data: false);
            }
        }
        public async Task<HandlerResult<bool>> SahandBasicAuthenticateAsync(Dictionary<string, string[]> requestHeaders, string username, string sharedSecret, ILogger logger)
        {
            try
            {
                string authHeader = requestHeaders["Authorization"].FirstOrDefault();

                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Basic"))
                {
                    string encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
                    string usernameSharedsecret = Encoding.UTF8.GetString(Convert.FromBase64String(encodedUsernamePassword));// Test:v1,1684948908,9F1F8BEEF804B89EADBD89F744E7B732DB7E0AB7074609DC0D0EF0567D5CF203
                    var splitedValues = usernameSharedsecret.Split(':');

                    var headerUsername = splitedValues[0];
                    var headerSharedSec = splitedValues[1];

                    var splittedSharedSecret = headerSharedSec.Split(',');
                    var unixTimestamp = splittedSharedSecret[1];
                    var generatedAuth = CreateSahandBasicAuth(username, sharedSecret, unixTimestamp);
                    if (generatedAuth == authHeader)
                        return await HandlerResultSuccess<bool>.Create(true);

                    return await HandlerResultFailed<bool>.Create(message: "AuthorizationFailed", data: false);
                }
                else
                    return await HandlerResultFailed<bool>.Create(message: "TheAuthorizationHeaderIsEitherEmptyOrIsn'tBasic.", data: false);
            }
            catch (Exception ex)
            {
                logger.LogError("AuthorizationExc:" + ex.Message);
                return await HandlerResultFailed<bool>.Create(message: "AuthorizationFailed:" + ex.Message, data: false);
            }
        }

        private static string ToHMAC_SHA256(string message, string secret)
        {
            var encoding = new UTF8Encoding();
            var key = encoding.GetBytes(secret);
            var myhmacsha256 = new HMACSHA256(key);
            var byteArray = encoding.GetBytes(message);
            var stream = new MemoryStream(byteArray);
            var result = myhmacsha256.ComputeHash(stream)
                .Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());

            return result;
        }
        private string CreateBasicAuth(string username, string password)
        {
            var auth = $"{username}:{password}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";
            return authBasic;
        }
        private string CreateSahandBasicAuth(string username, string sharedSecret, string unixTimestamp)
        {
            var password = "v1," + unixTimestamp + "," + unixTimestamp.ToHMAC_SHA256(sharedSecret);
            var authorization = $"Basic {Convert.ToBase64String((username + ":" + password).ConvertToBytes())}";
            return authorization;
        }
    }
}
