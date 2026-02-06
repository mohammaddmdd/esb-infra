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

namespace Mediator.In.Edgham.InstallmentPaymentProxy
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
              
                var mappings = dispatcherMessage.ApiOptions["BankName-EsbServiceMappings"]
                .SplitString(",")
                .Select(map => map.SplitString(":"))
                .ToDictionary(d => d[0].ToLower(), d => d[1].ToLower());

                if (!mappings.TryGetValue(requestModel.BankName.ToLower(), out var servicePath))
                    throw new MediatorException($"Check BankName-EsbServiceMappings:{requestModel.BankName}", 1038);

                RequestValidation(requestModel, requestModel.BankName.ToLower());

                if (!dispatcherMessage.RequestHeaders.ContainsKey("IsFromProxy"))
                    dispatcherMessage.RequestHeaders.Add("IsFromProxy", new[] { "true" });
                else
                    dispatcherMessage.RequestHeaders["IsFromProxy"] = new[] { "true" };

                dispatcherMessage.SetExtraValue("EsbApiKey", dispatcherMessage.Client.ApiKey);
                dispatcherMessage.MediadtorEndPoints[1] = string.Concat(dispatcherMessage.MediadtorEndPoints[1], servicePath);
                dispatcherMessage.IsPreMediationStep = true;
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

        private void RequestValidation(RequestModel requestModel, string bankName)
        {
            switch (bankName)
            {
                case "ansar":
                case "mehr_e_eghtesad":
                case "hekmat_e_iranian":
                    if (string.IsNullOrEmpty(requestModel.SourceDepositType))
                        throw new MediatorException("", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "SourceDepositType" } });
                    break;

                case "kowsar":
                case "ghavamin":
                    if (string.IsNullOrEmpty(requestModel.SourceDepositType))
                        throw new MediatorException("", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "SourceDepositType" } });
                    if (string.IsNullOrEmpty(requestModel.DesDepositNumber))
                        throw new MediatorException("", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "DesDepositNumber" } });

                    break;

                case "sepah":
                    if (string.IsNullOrEmpty(requestModel.InstallmentCount))
                        throw new MediatorException("", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "InstallmentCount" } });
                    if (string.IsNullOrEmpty(requestModel.InstallmentNumber))
                        throw new MediatorException("", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "InstallmentNumber" } });
                    if (string.IsNullOrEmpty(requestModel.BranchCode))
                        throw new MediatorException("", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "BranchCode" } });
                    break;
            }
        }
    }
}
