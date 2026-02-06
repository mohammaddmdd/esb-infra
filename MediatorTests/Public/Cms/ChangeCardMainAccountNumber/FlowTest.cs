using Mediator.Cms.ChangeCardMainAccountNumber;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.ChangeCardMainAccountNumber
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.ChangeCardMainAccountNumber.Mediator>
    {
        [Fact]
        public async Task With_Valid_Inputs_Should_Extract_Success_Response()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                  'MainAccountNumber':'1.10.10019.5',
                                                  'CardNumber':'5022291200000626',
                                                  'CustomerNo':'10022',
                                                  }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                          <rsCode>Success</rsCode>
                                                          <inputData>General</inputData>
                                                          <message>عمليات با موفقيت انجام شد</message>
                                                          <coreRSCode></coreRSCode>
                                                          </com.fanap.cms.service.valueobjects.ResponseVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task With_Empty_MainAccountNumber_Inputs_Inflow_Method_Should_Throw_MediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                          'MainAccountNumber':'',
                          'CardNumber':'5022291200000626',
                          'CustomerNo':'10019'
                    }");

            await MediatorException();
        }
        [Fact]
        public async Task With_Empty_CardNumber_Inputs_Inflow_Method_Should_Throw_MediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                          'MainAccountNumber':'1.10.10019.5',
                          'CardNumber':'',
                          'CustomerNo':'10019'
                    }");

            await MediatorException();
        }
        [Fact]
        public async Task With_Empty_CustomerNo_Inputs_Inflow_Method_Should_Throw_MediatorException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 
                          'MainAccountNumber':'1.10.10019.5',
                          'CardNumber':'5022291200000626',
                          'CustomerNo':''
                    }");

            await MediatorException();
        }

        [Fact]
        public async Task With_CMS_Success_Response_Esb_Should_Extract_Response_As_Json_Properly()
        {
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                     <rsCode>Success</rsCode>
                                                     <inputData>General</inputData>
                                                     <message>Success</message>
                                                     <coreRSCode></coreRSCode>
                                                   </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task With_CMS_UnSuccess_Response_Esb_Should_Extract_UnSuccess_Response_As_Json_Properly()
        {
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                    <rsCode>BusinessException</rsCode>
                                                    <inputData>General</inputData>
                                                    <message>شماره مشتري وارد شده با دارنده کارت برابر نيست</message>
                                                    <coreRSCode></coreRSCode>
                                                  </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        private async Task MediatorException()
        {
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
