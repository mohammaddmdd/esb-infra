using Mediator.In.Ach.TransferPaya.Enums;
using Mediator.In.Ach.TransferPaya.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Mediator.In.Ach.TransferPaya.Helper
{
    public class CommonHelper
    {
        public static void ValidateInputRequest(InputRequestModel inputRequest)
        {
            if (string.IsNullOrEmpty(inputRequest.DetailType))
                inputRequest.DetailType = "GPAC";

            if (!Enum.TryParse(typeof(DetailTypeEnumNew), inputRequest.DetailType, out object detailType) || !Enum.IsDefined(typeof(DetailTypeEnumNew), detailType))
                throw new MediatorException("Invalid DetailType", 1038, new List<ErrorItem>() { new ErrorItem { Code = 1038, ParamName = "DetailType" } });

            var discountPercent = inputRequest.DiscountPercent.ToSafeInt();
            if ( discountPercent < 0 || discountPercent > 100)
                throw new MediatorException("Invalid DiscountPercent", 1038, new List<ErrorItem>() { new ErrorItem { Code = 1038, ParamName = "DiscountPercent" } });
        }

        public static ClientMappingConfigModel GetCoreConfigModel(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, ILogger logger)
        {
            var token = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                token = dispatcherMessage.RequestHeaders["accessToken"].First();
                logger.LogInformation(@$"Request sent with accessToken : {token}");
            }

            var hasCoreConfigOptions = dispatcherMessage.ApiOptions.TryGetValue("Client-CoreUsecaseRunnerCongifMappingPaya", out var coreConfigOptions);
            List<ClientMappingConfigModel> coreConfigList = null;
            if (hasCoreConfigOptions && !string.IsNullOrEmpty(coreConfigOptions))
            {
                coreConfigList = coreConfigOptions.JsonDeserialize<List<ClientMappingConfigModel>>();
            }
            var tokenItems = GetTokenItems(token, dispatcherMessage, logger);
            if (!string.IsNullOrEmpty(inputRequest.BranchUsername) && !string.IsNullOrEmpty(inputRequest.BranchCode) && string.IsNullOrEmpty(inputRequest.BranchPassword))
            {
                return new ClientMappingConfigModel
                {
                    Username = inputRequest.BranchUsername,
                    Branch = inputRequest.BranchCode
                }; 
            }
            else if (tokenItems != null && !string.IsNullOrEmpty(tokenItems.Branch))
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

                   
                    //if (!payLoad.TryGetValue("user_info", out var userinfo))
                    //{

                    //}
                    //userinfo.ToSafeString().JsonDeserialize<Dictionary<string, object>>().TryGetValue("personnel_code", out var personnelCode);
                    payLoad.TryGetValue("branch_code", out var branchCode);
                    payLoad.TryGetValue("sub", out var username);
                    payLoad.TryGetValue("ip", out var ip);

                    if(branchCode != "")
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
