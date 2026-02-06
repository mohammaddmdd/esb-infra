using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Shares;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Models;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Models.SubModels;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var queueResult = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.QueueMediatorName}")?.JsonDeserialize<QueueResult>();
                if (queueResult == null)
                    throw new MediatorException("QueueResultIsNull.", (int)RsCodeType.UnknownError);

                if (queueResult.StatusCode != HttpStatusCode.OK)
                    throw new MediatorException("StatusCodeIsNotOk.", (int)RsCodeType.UnknownError);

                var bodyResult = queueResult?.Body.JsonDeserialize<BodyResult>();
                if (bodyResult == null)
                    throw new MediatorException("BodyResultIsNull.", (int)RsCodeType.UnknownError);

                if (bodyResult.IsSuccess && bodyResult.RsCode == (int)RsCodeType.SuccessResult)
                {
                    if (bodyResult.ResultData == null || !bodyResult.ResultData.Any())
                        throw new MediatorException("ResponseResultIsNull", (int)RsCodeType.UnknownError);
                    var customers = new List<Customer>();
                    foreach (var result in bodyResult.ResultData.Where(x => x.IsSuccess && x.RsCode == (int)RsCodeType.SuccessResult))
                    {
                        if (result.ResultData != null && !string.IsNullOrWhiteSpace(result.ResultData.Shahab) && !string.IsNullOrWhiteSpace(result.ResultData.NationalCode) && !string.IsNullOrWhiteSpace(result.ResultData.CustomerType))
                            customers.Add(Customer.Create(result));
                    }

                    if (customers == null || !customers.Any())
                        throw new MediatorException("ThereAreNotAnyCustomers!", (int)RsCodeType.UnknownError);

                    dispatcherMessage.IsPreMediationStep = true;
                    var customerInquiryStatusInputRequest = CustomerInquiryStatusInputRequest.Create(customers);
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.CustomerInquiryStatusMediatorName}", customerInquiryStatusInputRequest.ToSafeJson());

                }
                else
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    dispatcherMessage.EndPointResponse = bodyResult.ToSafeJson();
                }
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
