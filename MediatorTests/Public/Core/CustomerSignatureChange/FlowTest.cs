using System;
using System.Collections.Generic;
using System.Text;
using UnitTest.Infrastructure;
using Mediator.Core.GetBailInfo;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Core.CustomerSignatureChange
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.CustomerSignatureChange.Mediator>
    {
        [Fact]
        public async Task Mediator_CustomerSignatureChange_succeess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'CustomerNumber': '10006','Signature': 'QUJDRA=='}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.CustomerDocsVO>
                                                  <customerNumber>10006</customerNumber>
                                                  <rsCode>CU_01</rsCode>
                                                  <transactionCode>-1</transactionCode>
                                                  <otherValues/>
                                                  <errorMessage></errorMessage>
                                                  <responseTimeMillis>2528</responseTimeMillis>
                                                  <requestDateTime>1399/06/04-12:25.12.316</requestDateTime>
                                                  <responseDateTime>1399/06/04-12:25.14.844</responseDateTime>
                                                </com.fanap.business.customer.valueobjects.CustomerDocsVO>
                                                ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_CustomerSignatureChange_IfSignatureIsEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '10006', 'Signature':''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_CustomerSignatureChange_IfSignatureIsNotBase641038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '10006', 'Signature':'111QUJDRA=='}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_CustomerSignatureChange_IfCustomerNumberIsEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber': '', 'Signature':'ABC'}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_CustomerSignatureChange_IfCustomerNotExist()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'CustomerNumber': '33333','Signature': 'QUJDRA=='}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.CustomerDocsVO>
                                                  <customerNumber>18886</customerNumber>
                                                  <rsCode>CU_98</rsCode>
                                                  <transactionCode>-1</transactionCode>
                                                  <otherValues/>
                                                  <errorMessage>شماره مشتری معتبر نیست
                                                شماره مشتری معتبر نیست</errorMessage>
                                                  <responseTimeMillis>1513</responseTimeMillis>
                                                  <requestDateTime>1399/06/04-12:57.09.622</requestDateTime>
                                                  <responseDateTime>1399/06/04-12:57.11.135</responseDateTime>
                                                </com.fanap.business.customer.valueobjects.CustomerDocsVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1673", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }



    }
}
