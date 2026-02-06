using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Models;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Shares;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.SubModels;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var OutputRequestList = new List<OutputRequest>();
                if (inputRequest.CustomerNumbers != null && inputRequest.CustomerNumbers.Any())
                    foreach (var customerNumber in inputRequest.CustomerNumbers)
                        OutputRequestList.Add(OutputRequest.Create(customerNumber: customerNumber));
                else
                    foreach (var nationalCode in inputRequest.NationalCodes)
                        OutputRequestList.Add(OutputRequest.Create(nationalCode: nationalCode));

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.SecondaryBodyBytes = OutputRequestList.ToSafeJson().ConvertToBytes();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsNull", (int)RsCodeType.UnknownError);

                var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>()) ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                if (response.IsSuccess && response.RsCode == (int)RsCodeType.SuccessResult)
                {
                    if (response.ResultData == null || !response.ResultData.Any())
                        throw new MediatorException("ResponseResultIsNull", (int)RsCodeType.UnknownError);

                    if (response.ResultData.All(x => !x.IsSuccess))
                    {
                        var errors = new List<ErrorItemWithValue>();
                        foreach (var error in response.ResultData)
                        {
                            errors.Add(new ErrorItemWithValue()
                                {
                                    Code = error.RsCode,
                                    Desc = error.Message
                                });
                        }
                        throw new MediatorException("AllItemsOfResultDataIsUnsuccess!", (int)RsCodeType.InputDataIsInvalid, errors);
                    }

                    var customers = new List<Customer>();
                    foreach (var result in response.ResultData.Where(x => x.IsSuccess && x.RsCode == (int)RsCodeType.SuccessResult))
                    {
                        if (result.ResultData != null && !string.IsNullOrWhiteSpace(result.ResultData.Shahab) && !string.IsNullOrWhiteSpace(result.ResultData.NationalCode) && !string.IsNullOrWhiteSpace(result.ResultData.CustomerType))
                            customers.Add(Customer.Create(result));
                    }

                    if (customers == null || !customers.Any())
                        throw new MediatorException("ThereAreNotAnyCustomers!", (int)RsCodeType.InputDataIsInvalid);

                    var customerInquiryStatusResult = Result.Create(customers);
                    dispatcherMessage.EndPointResponse = customerInquiryStatusResult.ToSafeJson();
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.CustomerInquiryStatusMediatorName}", dispatcherMessage.EndPointResponse);
                }
                else
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    dispatcherMessage.EndPointResponse = response.ToSafeJson();
                }

                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}