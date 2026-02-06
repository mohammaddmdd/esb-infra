using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.BlockPin2Card
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.BlockPin2Card.Mediator>
    {
        [Fact]
        public async Task Mediator_activePin2DebtorCreditor_success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022291000007193""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                          <rsCode>Success</rsCode>
                          <message>عمليات با موفقيت انجام شد</message>
                          <inputData>General</inputData>
                          <coreRSCode></coreRSCode>
                        </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyCardNumber_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""}");

            await Assert.ThrowsAnyAsync<MediatorException>(async () =>
             {
                 await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
             });
        }

        [Fact]
        public async Task Mediator_InactivePin2_BusinessException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022291000007193""}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                <rsCode>BusinessException</rsCode>
                                                <message>رمز دوم کارت فعال نیست</message>
                                                <inputData>General</inputData>
                                                <coreRSCode></coreRSCode>
                                                </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("رمز دوم کارت فعال نیست", DispatcherMessage.EndPointResponse);

        }

        [Fact]
        public async Task Mediator_InvalidCardNumber_RsCode1675()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022291000007193""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                        <rsCode>InvalidInputData</rsCode>
                                                        <message>شماره کارت نامعتبر است</message>
                                                        <inputData>CardPAN</inputData>
                                                        <coreRSCode></coreRSCode>
                                                        </com.fanap.cms.service.valueobjects.ResponseVO>
                                                        ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("شماره کارت نامعتبر است", DispatcherMessage.EndPointResponse);

        }
    }
}
