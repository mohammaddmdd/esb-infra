using Mediator.In.Satna.TransferSatna.GetSamCodeWithBranch.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;

namespace Mediator.In.Satna.TransferSatna.GetSamCodeWithBranch.Helper
{
    internal class CommonHelper
    {
        public static string GetCoreConfigModel(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            string token = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("token"))
            {
                token = dispatcherMessage.RequestHeaders["token"].First();
                logger.LogInformation(@$"Request sent with token : {token}");
            }

            var hasCoreConfigOptions = dispatcherMessage.ApiOptions.TryGetValue("Client-CoreUsecaseRunnerCongifMapping", out var coreConfigOptions);
            List<ClientMappingConfigModel> coreConfigList = null;
            if (hasCoreConfigOptions && !string.IsNullOrEmpty(coreConfigOptions))
            {
                coreConfigList = coreConfigOptions.JsonDeserialize<List<ClientMappingConfigModel>>();
            }

            var BranchCode = GetTokenBranchCode(token, dispatcherMessage, logger);
            string branch = "";

            if (BranchCode != null && !string.IsNullOrEmpty(BranchCode))
            {
                branch = BranchCode;
            }
            else if (coreConfigList != null && coreConfigList.Any(x => x.ApiKey == dispatcherMessage.Client.ApiKey))
            {
                var clientConfig = coreConfigList.First(x => x.ApiKey == dispatcherMessage.Client.ApiKey);
                branch = clientConfig.Branch;
            }
            else
            {
                branch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            }
            return branch;
        }

        public static string GetTokenBranchCode(string token, DispatcherMessage dispatcherMessage, ILogger logger)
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

                    if (branchCode != "")
                    {
                        logger.LogInformation($"TokenDecryption {payLoad.ToSafeJson()}");
                    }

                    if (payLoad != null)
                    {
                        return branchCode.ToSafeString();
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
