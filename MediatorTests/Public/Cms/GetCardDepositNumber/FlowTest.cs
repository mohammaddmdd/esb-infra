using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetCardDepositNumber
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.GetCardDepositNumber.Mediator>
    {
        [Fact]
        public async Task Mediator_validCardNumber_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"": ""5022291000007193""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardDepositsVO>
                                      <rsCode>Success</rsCode>
                                      <message>عمليات با موفقيت انجام شد</message>
                                      <inputData>General</inputData>
                                      <coreRSCode></coreRSCode>
                                      <mainDepositNumber>1.1051.13542.7</mainDepositNumber>
                                      <subsidiaryAccountNumbers>
                                        <string>1.1051.13542.4</string>
                                      </subsidiaryAccountNumbers>
                                    </com.fanap.cms.service.valueobjects.CardDepositsVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyCardNumber_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"": """"}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidCardNumber_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"": ""5022291000007192""}");

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardDepositsVO>
                                                  <rsCode>InvalidInputData</rsCode>
                                                  <message>شماره کارت نامعتبر است</message>
                                                  <inputData>CardPAN</inputData>
                                                  <coreRSCode></coreRSCode>
                                                  <mainDepositNumber></mainDepositNumber>
                                                  <subsidiaryAccountNumbers/>
                                                </com.fanap.cms.service.valueobjects.CardDepositsVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1675", DispatcherMessage.EndPointResponse.Replace('"', ' '));


        }

    }
}
