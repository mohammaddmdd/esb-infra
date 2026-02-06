using Mediator.In.Pichak.ProxySelfCall.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Pichak.ProxySelfCall
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (string.IsNullOrEmpty(body))
                {
                    throw new MediatorException("InputEmpty", 1038);
                }

                string requestBankCode;
                if (body.StartsWith("["))
                {
                    var InputRequestModels = body.JsonDeserialize<List<InputRequestModel>>();

                    if (InputRequestModels.Count > dispatcherMessage.ApiOptions["PichakMaxRequestList"].ToSafeInt())
                    {
                        throw new MediatorException($"InputNotValidPichakMaxReq {InputRequestModels.Count}", 15);
                    }

                    if (InputRequestModels.Select(s => s.BankCode).Distinct().ToList().Count != 1)
                    {
                        throw new MediatorException("InputNotValidMultiBankCode", 2125);
                    }

                    requestBankCode = InputRequestModels.FirstOrDefault()?.BankCode?.ToLower();
                }
                else
                {
                    requestBankCode = body.JsonDeserialize<InputRequestModel>()?.BankCode;
                }

                if (string.IsNullOrEmpty(requestBankCode))
                {
                    throw new MediatorException("InputNotValidNotFoundBankCode", 2125);
                }

                var mappings = dispatcherMessage.ApiOptions["EsbBankCodeMappings"]
                    .SplitString(",")
                    .Select(map => map.SplitString(":"))
                    .ToDictionary(d => d[0].ToLower(), d => d[1].ToLower());

                if (!mappings.TryGetValue(requestBankCode, out var mediatorPathKey))
                {
                    throw new MediatorException($"CheckEsbBankCodeMappings:{requestBankCode}", 2125);
                }

                var callerTerminalName = dispatcherMessage.RequestHeaders.GetValue("callerTerminalName")?.FirstOrDefault();
                var callerBranchCode = dispatcherMessage.RequestHeaders.GetValue("callerBranchCode")?.FirstOrDefault();

                if (!string.IsNullOrEmpty(callerTerminalName) && callerTerminalName.ToLower() == "branch")
                {
                    if (!string.IsNullOrEmpty(callerBranchCode) && callerBranchCode.Length < 7)
                    {
                        var length = (requestBankCode + callerBranchCode).Length;
                        var newCallerBranchCode = length < 7 ?
                            requestBankCode + callerBranchCode.PadLeft(7 - length + callerBranchCode.Length, '0') :
                            requestBankCode + callerBranchCode;

                        dispatcherMessage.RequestHeaders["callerBranchCode"] = new[] { newCallerBranchCode };
                    }
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.FlowState = false; 

        }
    }
}