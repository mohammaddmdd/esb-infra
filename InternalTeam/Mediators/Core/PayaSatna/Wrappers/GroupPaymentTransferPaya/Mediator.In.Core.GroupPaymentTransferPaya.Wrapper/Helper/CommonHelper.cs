using JsonWebToken;
using Mediator.In.Core.GroupPaymentTransferPaya.Wrapper.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text.RegularExpressions;

namespace Mediator.In.Core.GroupPaymentTransferPaya.Wrapper.Helper
{
    internal class CommonHelper
    {
        public static void ValidateInputs(InputRequestModel inputRequest)
        {
            bool isAccountNumber = false;

            if (!string.IsNullOrEmpty(inputRequest.SenderReturnDepositNumber) && inputRequest.SenderReturnDepositNumber.Contains("-"))
            {
                var accountNumberParts = inputRequest.SenderReturnDepositNumber.Split("-");

                foreach (var item in accountNumberParts)
                {
                    if (Regex.IsMatch(item, @"^[a-zA-Z]+$"))
                    {
                        isAccountNumber = true;
                    }
                }
            }
            if (isAccountNumber)
                throw new MediatorException("SenderReturnDepositNumber cannot be the type of account", 5710);
        }

        public static string GetCoreConfigModel(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, ILogger logger)
        {
            var token = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                token = dispatcherMessage.RequestHeaders["accessToken"].First();
                logger.LogInformation(@$"Request sent with accessToken : {token}");
            }

            var tokenItems = GetTokenItems(token, dispatcherMessage, logger);

            if (tokenItems != null && !string.IsNullOrEmpty(tokenItems.Branch))
            {
                return tokenItems.Branch;
            }
            return inputRequest.BranchCode;
        }

        public static ClientMappingConfigModel GetTokenItems(string token, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                    return null;

                var tokenParts = token.Split(".");
                if (tokenParts.Any() && !string.IsNullOrEmpty(tokenParts[1]))
                {
                    var payLoad = Base64Url.Decode(tokenParts[1]).ConvertToString().JsonDeserialize<Dictionary<string, object>>();


                    //if (!payLoad.TryGetValue("user_info", out var userinfo))
                    //{

                    //}
                    //userinfo.ToSafeString().JsonDeserialize<Dictionary<string, object>>().TryGetValue("personnel_code", out var personnelCode);
                    payLoad.TryGetValue("branch_code", out var branchCode);
                    payLoad.TryGetValue("sub", out var username);
                    payLoad.TryGetValue("ip", out var ip);

                    if (branchCode != "")
                    {
                        logger.LogInformation($"TokenDecryption {payLoad.ToSafeJson()}");
                    }

                    if (payLoad != null)
                    {
                        return
                            new ClientMappingConfigModel
                            {
                                Branch = branchCode.ToSafeString(),
                                PersonnelCode = username.ToSafeString(),
                                //Username = username.ToSafeString(),
                                Ip = ip.ToSafeString()
                            };
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                logger.LogError($"TokenDecryptionFailed. Error:{ex.Message}", ex);
                return null;
            }
        }
    }
}