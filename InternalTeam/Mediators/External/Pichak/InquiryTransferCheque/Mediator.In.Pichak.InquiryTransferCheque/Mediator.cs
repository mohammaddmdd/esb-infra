using Mediator.In.Pichak.InquiryTransferCheque.Models;
using Mediator.In.Pichak.InquiryTransferCheque.Models.InquiryTransferModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Threading.Tasks;
using static Mediator.In.Pichak.InquiryTransferCheque.Models.InquiryTransferModels.InquiryTransferResponseModel;

namespace Mediator.In.Pichak.InquiryTransferCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var searchRealCustomerByNationalCodeResponseModel = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}").JsonDeserialize<SearchRealCustomerByNationalCodeResponseModel>();

                if (searchRealCustomerByNationalCodeResponseModel?.ResultData == null)
                {
                    if (searchRealCustomerByNationalCodeResponseModel == null)
                    {
                        logger.LogInformation($"SearchRealCustomerByNationalCode responseModel is null");
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = SearchRealCustomerByNationalCodeResponseModel.Create(message);
                        return;
                    }
                    dispatcherMessage.EndPointResponse = searchRealCustomerByNationalCodeResponseModel.ToJson();
                    return;
                }

                else
                {
                    var InquiryTransferChequeStart = dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.IN.PICHAK.INQUIRYTRANSFERCHEQUE.START").JsonDeserialize<InquiryTransferChequeStartRequestModel>();

                    dispatcherMessage.SecondaryBodyBytes = InquiryTransferRequestModel.CreateRequest(searchRealCustomerByNationalCodeResponseModel.ResultData.Shahab, InquiryTransferChequeStart).ToJson().ConvertToBytes();

                    dispatcherMessage.ContentType = "application/json";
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
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResultModel>().ToJson();
                }
                else
                    dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<UnSuccessResultModel>().ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
