using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.Edgham.ContractInquiry.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Edgham.ContractInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = await dispatcherMessage.DeserializeBody<RequestModel>();
                ValidateContractBranchCode(requestModel);
                dispatcherMessage.SecondaryBodyBytes = RequestModel.Set(requestModel, dispatcherMessage).ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("Edgham", responseModel.StatusCode.ToUpper());
                dispatcherMessage.EndPointResponse = message.RsCode == 1 ?
                                                     ResultModel.Set(true, message.RsCode, message.FaMessage, responseModel) :
                                                     ResultModel.Set(false, message.RsCode, responseModel.Description);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }

        private void ValidateContractBranchCode(RequestModel requestModel)
        {
            if (requestModel.BankName.ToUpper() == "SEPAH" && string.IsNullOrWhiteSpace(requestModel.ContractBranchCode))
            {
                throw new MediatorException("ContractBranchCodeIsEmpty", 1038, new List<ErrorItem>
                {
                    new ErrorItem {Code = 2941, ParamName = "ContractBranchCode"}
                });
            }
        }
    }
}
