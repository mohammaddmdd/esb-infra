using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.CustomerDeactivation.Result.Shared;
using Mediator.Ex.Chakad.CustomerDeactivation.Result.Models;
using Mediator.Ex.Chakad.CustomerDeactivation.Result.Models.SubModels;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var queueResponse = dispatcherMessage.GetExtraValue<string>($"{CustomerDeactivationConst.Response}-{CustomerDeactivationConst.QueueMediatorName}")?.JsonDeserialize<QueueResponse>();
                if (queueResponse == null)
                    throw new MediatorException("QueueResponseIsNull", (int)RsCodeType.UnknownError);

                if (queueResponse.StatusCode != HttpStatusCode.OK)
                    throw new MediatorException("StatusCodeIsNotOk", (int)RsCodeType.UnknownError);

                var coreResponse = queueResponse?.Body.JsonDeserialize<Response>();
                if (coreResponse == null)
                    throw new MediatorException("BodyResponseIsNull", (int)RsCodeType.UnknownError);

                if (coreResponse.IsSuccess && coreResponse.RsCode == (int)RsCodeType.SuccessResult)
                {
                    if (coreResponse.ResultData == null)
                        throw new MediatorException("ResponseResultIsNull", (int)RsCodeType.UnknownError);

                    var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                    CustomerResult customer = null;
                    OrganizationResult organization = null;
                    foreach (var result in coreResponse.ResultData.Where(x => x.IsSuccess && x.RsCode == (int)RsCodeType.SuccessResult))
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

                    dispatcherMessage.IsPreMediationStep = true;
                    var bankId = dispatcherMessage.ApiOptions["BankId"];
                    var customerInquiryStatusInputRequest = Models.Result.Create(customer, organization, inputRequest, bankId);
                    dispatcherMessage.EndPointResponse = customerInquiryStatusInputRequest.ToSafeJson();
                    dispatcherMessage.SetExtraValue($"{CustomerDeactivationConst.Request}-{CustomerDeactivationConst.DeactivationMediatorName}", dispatcherMessage.EndPointResponse);
                }
                else
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    dispatcherMessage.EndPointResponse = coreResponse.ToSafeJson();
                }
                dispatcherMessage.ContentType = CustomerDeactivationConst.JsonContentType;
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
    }
}
