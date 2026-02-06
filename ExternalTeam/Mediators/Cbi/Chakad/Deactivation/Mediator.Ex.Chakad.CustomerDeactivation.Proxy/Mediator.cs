using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.CustomerDeactivation.Proxy.Models;
using Mediator.Ex.Chakad.CustomerDeactivation.Proxy.Shared;
using Mediator.Ex.Chakad.CustomerDeactivation.Proxy.Models.SubModels;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Proxy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var searchCustomerByNumbers = new List<OutputRequest>();
                if (string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode))
                    searchCustomerByNumbers.Add(OutputRequest.Create(nationalCode: inputRequest.CustomerNationalCode));
                else
                {
                    searchCustomerByNumbers.Add(OutputRequest.Create(nationalCode: inputRequest.CustomerNationalCode));
                    searchCustomerByNumbers.Add(OutputRequest.Create(nationalCode: inputRequest.OrganizationNationalCode));
                }

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = CustomerDeactivationConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = searchCustomerByNumbers.ToSafeJson().ConvertToBytes();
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

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                if (response.IsSuccess && response.RsCode == (int)RsCodeType.SuccessResult)
                {
                    if (response.ResultData == null)
                        throw new MediatorException("ResponseResultIsNull", (int)RsCodeType.UnknownError);

                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                    CustomerResult customer = null;
                    OrganizationResult organization = null;
                    foreach (var result in response.ResultData.Where(x => x.IsSuccess && x.RsCode == (int)RsCodeType.SuccessResult))
                    {
                        if (result?.ResultData != null &&
                            !string.IsNullOrWhiteSpace(result.ResultData.Shahab) &&
                            !string.IsNullOrWhiteSpace(result.ResultData.NationalCode) &&
                            !string.IsNullOrWhiteSpace(result.ResultData.CustomerType)
                           )
                        {
                            if (result.ResultData.NationalCode == inputRequest.CustomerNationalCode)
                                customer = CustomerResult.Create(result);

                            else if (result.ResultData.NationalCode == inputRequest.OrganizationNationalCode)
                                organization = OrganizationResult.Create(result);
                        }
                    }

                    if (customer == null)
                        throw new MediatorException("CustomerNotFound!", (int)RsCodeType.UnknownError);

                    if (!string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode) && organization == null)
                        throw new MediatorException("OrganizationNotFound!", (int)RsCodeType.UnknownError);

                    var bankId = dispatcherMessage.ApiOptions["BankId"];
                    var customerInquiryStatusInputRequest = Result.Create(customer, organization, inputRequest, bankId);
                    dispatcherMessage.EndPointResponse = customerInquiryStatusInputRequest.ToSafeJson();
                    dispatcherMessage.SetExtraValue($"{CustomerDeactivationConst.Request}-{CustomerDeactivationConst.DeactivationMediatorName}", dispatcherMessage.EndPointResponse);
                }
                else
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    dispatcherMessage.EndPointResponse = response.ToSafeJson();
                }

                dispatcherMessage.ContentType = CustomerDeactivationConst.JsonContentType;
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