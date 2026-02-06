using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Pichak.ProxyInit
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (string.IsNullOrEmpty(body))
                    throw new MediatorException("InputEmpty", 1038);

                string reqBankCode;
                if (body.StartsWith("["))
                {
                    var reqModels = body.JsonDeserialize<List<RequestModel>>();

                    if (reqModels.Count > dispatcherMessage.ApiOptions["PichakMaxRequestList"].ToSafeInt())
                        throw new MediatorException($"InputNotValidPichakMaxReq {reqModels.Count}", 15);

                    if (reqModels.Select(s => s.BankCode).Distinct().ToList().Count != 1)
                        throw new MediatorException("InputNotValidMultiBankCode", 2125);


                    reqBankCode = reqModels.FirstOrDefault()?.BankCode?.ToLower();
                }
                else
                    reqBankCode = body.JsonDeserialize<RequestModel>()?.BankCode;

                if (string.IsNullOrEmpty(reqBankCode))
                    throw new MediatorException("InputNotValidNotFoundBankCode", 2125);

                var mappings = dispatcherMessage.ApiOptions["EsbBankCodeMappings"]
                .SplitString(",")
                .Select(map => map.SplitString(":"))
                .ToDictionary(d => d[0].ToLower(), d => d[1].ToLower());

                if (!mappings.TryGetValue(reqBankCode, out var mediatorPathKey))
                    throw new MediatorException($"CheckEsbBankCodeMappings:{reqBankCode}", 2125);

                var callerTerminalName = dispatcherMessage.RequestHeaders.GetValue("callerTerminalName")?.FirstOrDefault();
                var callerBranchCode = dispatcherMessage.RequestHeaders.GetValue("callerBranchCode")?.FirstOrDefault();

                if (!string.IsNullOrEmpty(callerTerminalName) && callerTerminalName.ToLower() == "branch")
                {
                    if (!string.IsNullOrEmpty(callerBranchCode) && callerBranchCode.Length < 7)
                    {
                        var length = (reqBankCode + callerBranchCode).Length;
                        var newCallerBranchCode = length < 7 ? reqBankCode + callerBranchCode.PadLeft(7 - length + callerBranchCode.Length, '0') : reqBankCode + callerBranchCode;

                        dispatcherMessage.RequestHeaders["callerBranchCode"] = new[] { newCallerBranchCode };
                    }
                }

                dispatcherMessage.MediatorIndex = dispatcherMessage.MediadtorEndPoints.FindIndex(i => i.ToLower().Contains(mediatorPathKey));
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
