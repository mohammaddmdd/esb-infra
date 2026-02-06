using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.CoreCcsInquiry.EstelamChequeDetails
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            //dispatcherMessage/*.EndPointRequests.ToJson();*/
            // string jsonRequest = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            //string jsonRequest = "{\"CustomerType\":\"1\",\"IdentificationNumber\":\"0062953591\"}";
            //logger.LogInformation(new EventId(41, "MediatorLogInput"), $"Mediator input Content:{jsonRequest}");
            //dispatcherMessage.ContentType = "application/json; charset=utf-8";
            //dispatcherMessage.HttpMethod = HttpMethodType.Get;
            //var requestItem = jsonRequest.JsonDeserialize<EstelamChequeDetailsRequest>();
            //dispatcherMessage.EndPointModel.MethodName += "?CustomerType=" + requestItem.customerType+ "&IdentificationNumber="+requestItem.IdentificationNumber;
        }

        public class Error
        {
            public string ErrorCd { get; set; }
            public string ErrorDsc { get; set; }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var ee = dispatcherMessage.EndPointResponse.JsonDeserialize<Rootobject>();

            if (ee.errors != null)
                dispatcherMessage.EndPointResponse = ee.ToJson();
            else
                dispatcherMessage.EndPointResponse = new NRootobject
                {
                    message = ee.data?.returnValue == null ? ee.data?.errorMsg : ee.message,
                    code =  ee.data?.returnValue == null ? ee.data?.errorCode : ee.code, 
                    bouncedChequeCount = ee.data?.returnValue?.chequeItem.Length ?? 0,
                    hasBouncedCheque = ee.data?.returnValue != null && ee.data?.returnValue?.chequeItem.Length != 0,
                    errors = ee.errors,
                    chequeDetailsInfo = ee.data?.returnValue != null ?
                        new NChequedetailsinfo
                        {
                            cdSbt = ee.data.returnValue.cdSbt,
                            chequeItem = ee.data.returnValue.chequeItem,
                            dtSbt = ee.data.returnValue.dtSbt,
                            errorCode = ee.data.errorCode,
                            errorMsg = ee.data.errorMsg,
                            hasError = ee.data.hasError,
                            idno = ee.data.returnValue.idno,
                            name = ee.data.returnValue.name,
                            noSbt = ee.data.returnValue.noSbt,
                        } : null
                }.ToJson();



            dispatcherMessage.ContentType = "application/json";
        }

    }
}