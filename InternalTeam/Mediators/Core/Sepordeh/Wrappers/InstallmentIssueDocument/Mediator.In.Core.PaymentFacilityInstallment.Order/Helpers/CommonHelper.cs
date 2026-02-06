using Jose;
using Mediator.In.Core.PaymentFacilityInstallment.Order.Models;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.PaymentFacilityInstallment.Order.Helpers
{
    public static class CommonHelper
    {
        public static void HeaderValidation(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                throw new MediatorException("AccessTokenNotSet", 1038, new List<ErrorItem>() { new ErrorItem() {
                    Code = 3064,
                    ParamName = "AccessToken",
                    ParamPath = "Header"
                    } });
            }
        }

        public static string GetConfig(this DispatcherMessage dispatcherMessage, string configKey)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(configKey, out var configValue) && !string.IsNullOrWhiteSpace(configValue))
                return configValue;
            else
                return dispatcherMessage.ApiOptions[configKey];

        }

        public static string GetUserNameFromToken(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var token = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                token = dispatcherMessage.RequestHeaders["accessToken"].First();
                logger.LogInformation(@$"Request sent with accessToken : {token}");
            }

            var tokenUserName= GetTokenUserName(token, dispatcherMessage, logger);
            if ( !string.IsNullOrEmpty(tokenUserName))
            {
                return tokenUserName;
            }
            else
            {
                logger.LogInformation(@$"Request accessToken does not have username: {token}");
                throw new MediatorException("Request accessToken does not have username",1038);
            }
        }

        public static string GetTokenUserName(string token, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                    return null;

                var tokenParts = token.Split(".");
                if (tokenParts.Any() && !string.IsNullOrEmpty(tokenParts[1]))
                {
                    var payLoad = Base64Url.Decode(tokenParts[1]).ConvertToString().JsonDeserialize<Dictionary<string, object>>();

                    payLoad.TryGetValue("branch_code", out var branchCode);
                    payLoad.TryGetValue("sub", out var username);
                    payLoad.TryGetValue("ip", out var ip);

                    return username.ToSafeString(); 
                    
                }
                return "";
            }
            catch (Exception ex)
            {
                logger.LogError($"TokenDecryptionFailed. Error:{ex.Message}", ex);
                return null;
            }
        }

        public static List<Detail> AddCoreDebtorMetaData(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            if (!inputRequest.SrcSystemMetaData.AnyNotNull())
            {
                return null;
            }

            var metaData = new List<Detail>
            {
                new Detail() { Key = "TrxTypeCode", Value = "01013" },
                new Detail() { Key = "TrxCauseTypeCode", Value = "LRPA" },
                new Detail() { Key = "TrxSrcProductCode", Value = "LOAN" },
                new Detail() { Key = "TrxSrcToolTypeCode", Value = "BANK" },
                new Detail() { Key = "TrxSrcToolId", Value = inputRequest.SrcAccountNumber },
                new Detail() { Key = "TrxNetworkTypeCode", Value = "BankBook" },
                new Detail() { Key = "TrxChannel", Value = "API" },

                new Detail() { Key = "TrxHasAcceptedDoc", Value = "0" },
            };

            if (inputRequest.SrcSystemMetaData.AnyNotNull())
            {
                foreach (var item in inputRequest.SrcSystemMetaData)
                {
                    if (!metaData.Exists(m => m.Key == item.Key))
                    {
                        metaData.Add(item);
                    }
                }
            }
            return metaData;
        }

        public static List<Detail> AddCoreCreditorMetaData(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, ILogger logger)
        {
            if (!inputRequest.DestSystemMetaData.AnyNotNull())
            {
                return null;
            }
            var metaData = new List<Detail>
            {
                new Detail() { Key = "TrxTypeCode", Value = "01013" },
                new Detail() { Key = "TrxCauseTypeCode", Value = "LRPA" },
                new Detail() { Key = "TrxDestProductCode", Value = "LOAN" },
                new Detail() { Key = "TrxDestReceiverName", Value = CommonHelper.GetConfig(dispatcherMessage,"BankName").ToSafeString() },
                new Detail() { Key = "TrxDestReceiverId", Value = CommonHelper.GetConfig(dispatcherMessage,"BankId").ToSafeInt().ToSafeString() },
                new Detail() { Key = "TrxDestToolTypeCode", Value = "BANK" },
                new Detail() { Key = "TrxDestToolId", Value = GetUserNameFromToken(dispatcherMessage, logger) }, 
                new Detail() { Key = "TrxNetworkTypeCode", Value = "BankBook" },
                new Detail() { Key = "TrxChannel", Value = "API" },

                new Detail() { Key = "TrxHasAcceptedDoc", Value = "0" },
            };

            if (inputRequest.DestSystemMetaData.AnyNotNull())
            {
                foreach (var item in inputRequest.DestSystemMetaData)
                {
                    if (!metaData.Exists(m => m.Key == item.Key))
                    {
                        metaData.Add(item);
                    }
                }
            }
            return metaData;
        }
    }
}
