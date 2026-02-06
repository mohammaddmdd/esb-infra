using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using Mediator.Ex.SamaCheque.AddCustomer.Models;
using HeaderHelper = Mediator.Ex.SamaCheque.AddCustomer.Helper.HeaderHelper;

namespace Mediator.Ex.SamaCheque.AddCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeaderOutputRequest(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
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
                Message message;
                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())?.Body?.AddCustomerResponse?.AddCustomerResult;

                if (response == null)
                    throw new MediatorException("AddCustomerResponseIsNull", 1651);

                if (response.IsValid)
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.SetSuccess(await requestManager.GetResultMessageByRsCode(1), response).ToJson();
                }
                else
                {
                    var errorList = response?.ErrorList?.Errors;
                    message = await requestManager.GetResultMessageByRsCode(1651);

                    if (errorList == null || !errorList.Any())
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.SetFailed(message, response).ToJson();
                    }
                    else if (errorList.Count == 1 && string.IsNullOrWhiteSpace(errorList[0].Field))
                    {
                        message = await requestManager.GetThirdPartyResultMessages("SamaCheque", errorList[0].ErrorCode);
                        dispatcherMessage.EndPointResponse = ResultModel.SetFailed(message, response).ToJson();
                    }
                    else
                    {
                        var inputProps = ExtractInputProperties();
                        var mappedErrorItems = (await Task.WhenAll(errorList.Select(e => ConvertToErrorItem(requestManager, inputProps, e)))).ToList();
                        dispatcherMessage.EndPointResponse = ResultModel.SetFailed(message, response, mappedErrorItems).ToJson();
                    }
                }

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.ResponseHeaders = null;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void CalculateHeaderOutputRequest(DispatcherMessage dispatcherMessage)
        {
            HeaderHelper.AddSoapHeader(dispatcherMessage);
            HeaderHelper.AddAuthHeader(dispatcherMessage);
        }

        private async Task<ErrorItem> ConvertToErrorItem(IRequestManager requestManager, List<string> props, Error error)
        {
            var errorMessage = await requestManager.GetThirdPartyResultMessages("SamaCheque", error.ErrorCode);

            return new ErrorItem()
            {
                Code = errorMessage.RsCode,
                Desc = errorMessage.FaMessage,
                ParamName = error.Field,
                ParamPath = props.FirstOrDefault(p => p.IndexOf(error.Field, StringComparison.OrdinalIgnoreCase) >= 0) ?? error.Field
            };
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>()
                     {
                        "Customer.CustomerType",
                        "Customer.Gender",
                        "Customer.IdCheque",
                        "Customer.NationalId",
                        "Customer.PersonType",
                        "Customer.ShahabId",
                        "RequestInfo"
                     };
        }

        #endregion
    }
}
