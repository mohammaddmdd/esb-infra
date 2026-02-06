using Mediator.In.Satna.TransferSatna.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;

namespace Mediator.In.Satna.TransferSatna.Helper
{
    public class CommonHelper
    {
        public static ClientMappingConfigModel GetCoreConfigModel(DispatcherMessage dispatcherMessage, string token, ILogger logger)
        {
            var hasCoreConfigOptions = dispatcherMessage.ApiOptions.TryGetValue("Client-CoreUsecaseRunnerCongifMapping", out var coreConfigOptions);
            List<ClientMappingConfigModel> coreConfigList = null;
            if (hasCoreConfigOptions && !string.IsNullOrEmpty(coreConfigOptions))
            {
                coreConfigList = coreConfigOptions.JsonDeserialize<List<ClientMappingConfigModel>>();
            }
            var tokenItems = GetTokenItems(token, dispatcherMessage, logger);

            if (tokenItems != null && !string.IsNullOrEmpty(tokenItems.Branch))
            {
                return new ClientMappingConfigModel
                {
                    Branch = tokenItems.Branch,
                    Ip = tokenItems.Ip,
                    Username = tokenItems.Username,
                    PersonnelCode = tokenItems.PersonnelCode,
                };
            }
            else if (coreConfigList != null && coreConfigList.Any(x => x.ApiKey == dispatcherMessage.Client.ApiKey))
            {
                var clientConfig = coreConfigList.First(x => x.ApiKey == dispatcherMessage.Client.ApiKey);
                return new ClientMappingConfigModel
                {
                    Branch = clientConfig.Branch,
                    Ip = clientConfig.Ip,
                    ApiKey = dispatcherMessage.Client.ApiKey
                };
            }
            else
            {
                return new ClientMappingConfigModel()
                {
                    Branch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"],
                };
            }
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

        public static void ValidateInputRequest(TransferSatnaRequest inputRequest)
        {
            var discountPercent = inputRequest.DiscountPercent.ToSafeInt();
            if (discountPercent < 0 || discountPercent > 70)
                throw new MediatorException("Invalid DiscountPercent", 1038, new List<ErrorItem>() { new ErrorItem { Code = 1038, ParamName = "DiscountPercent" } });
        }
    }
}
