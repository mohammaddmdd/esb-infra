using Mediator.In.Core.GroupPaymentInquiryFromCore.Common;
using Mediator.In.Core.GroupPaymentInquiryFromCore.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.GroupPaymentInquiryFromCore
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
              
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Helper.ValidateRequest(inputRequestModel);
                if (inputRequestModel.LineNumber != null && inputRequestModel.LineNumber >0) 
                    dispatcherMessage.SetExtraValue("ReportType","Record");
                else if(string.IsNullOrEmpty(inputRequestModel.FirstIndex) && string.IsNullOrEmpty(inputRequestModel.LastIndex))
                    dispatcherMessage.SetExtraValue("ReportType", "Batch");
                else
                    dispatcherMessage.SetExtraValue("ReportType", "Paging");

                dispatcherMessage.DbRequest = null;
                dispatcherMessage.DbRequest = OutputRequestModel.Create(inputRequestModel, dispatcherMessage);
                logger.LogInformation(@$"CommandText is : {dispatcherMessage.DbRequest.CommandText}");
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<ResponseModel>>();
                var message = await requestManager.GetResultMessageByRsCode(response == null || !response.Any() ? 1108 : 1);

                if (message.RsCode != 1108)
                {
                    var reportType = dispatcherMessage.GetExtraValue<string>("ReportType");
                  
                var esbTransactionInfo = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.CORE.GROUPPAYMENTINQUIRYTRANSACTION").JsonDeserialize<EsbTransactionInfo>();
                   
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, response, reportType, esbTransactionInfo);
                    
                }
                else
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                   
                    dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
