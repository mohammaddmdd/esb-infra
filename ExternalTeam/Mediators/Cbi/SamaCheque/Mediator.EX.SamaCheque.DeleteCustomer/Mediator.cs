using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.SamaCheque.DeleteCustomer.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.SamaCheque.DeleteCustomer.Shared;
using Mediator.Ex.SamaCheque.DeleteCustomer.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.SamaCheque.DeleteCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequestModel = OutputRequest.Create(inputRequestModel);
                HeadersHelper.AddHeaders(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequestModel.ConvertToBytes();
                dispatcherMessage.ContentType = SamaDeleteCustomerConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>())?.Body?.DeleteCustomerResponse?.DeleteCustomerResult;

                if (response == null)
                    throw new MediatorException("ResponseNull", (int)ResultCodeType.OperationFailedProblem);

                Message message;
                List<ErrorItem> errorList = null;
                if (response.IsValid)
                    message = await requestManager.GetResultMessageByRsCode((int)ResultCodeType.SuccessResult);
                else
                {
                    if (response?.ErrorList?.Errors?.Count == 1 && string.IsNullOrWhiteSpace(response.ErrorList.Errors[0].Field))
                        message = await requestManager.GetThirdPartyResultMessages("SamaCheque", response.ErrorList.Errors[0].ErrorCode);
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)ResultCodeType.OperationFailedProblem);
                        errorList = await CalculateErrorListAsync(requestManager, response);
                    }
                }

                dispatcherMessage.EndPointResponse = Result.Create(response, message, errorList).ToSafeJson();
                dispatcherMessage.ContentType = SamaDeleteCustomerConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        public async Task<List<ErrorItem>> CalculateErrorListAsync(IRequestManager requestManager, DeleteCustomerResult response)
        {
            List<ErrorItem> errorList = null;

            if (response.ErrorList?.Errors != null && response.ErrorList.Errors.Any())
            {
                var pathList = new List<string>
                {
                    "Customer.CustomerType",
                    "Customer.NationalId",
                    "Customer.Gender",
                    "Customer.IdCheque",
                    "Customer.PersonType",
                    "Customer.ShahabId",
                    "RequestInfo"
                };
                errorList = new List<ErrorItem>();

                foreach (var item in response.ErrorList.Errors)
                {
                    var errorMessage = await requestManager.GetThirdPartyResultMessages("SamaCheque", item.ErrorCode);

                    errorList.Add(new ErrorItem
                    {
                        Code = errorMessage.RsCode,
                        Desc = errorMessage.FaMessage,
                        ParamName = item.Field,
                        ParamPath = pathList.FirstOrDefault(f => f.IndexOf(item.Field, StringComparison.OrdinalIgnoreCase) >= 0) ?? item.Field
                    });
                }
            }

            return errorList;
        }

        #endregion
    }
}
