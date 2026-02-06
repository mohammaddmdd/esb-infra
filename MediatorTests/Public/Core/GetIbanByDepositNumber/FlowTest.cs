using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetIbanByDepositNumber
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetIbanByDepositNumber.Mediator>
    {
        [Fact]
        public async Task Mediator_validDepositNumber_Successful()
        {
           
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'DepositNumber':'1.10.2010.52'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.service.valueobjects.IBANInfoVO>
                                                      <iban>IR100570000101000002010052</iban>
                                                      <rsCode>DE_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>1030</responseTimeMillis>
                                                      <requestDateTime>1400/01/07-10:40.38.425</requestDateTime>
                                                      <responseDateTime>1400/01/07-10:40.39.455</responseDateTime>
                                                    </com.fanap.business.deposit.service.valueobjects.IBANInfoVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_EmptyDepositNumber_ThrowException()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'DepositNumber':''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
    }
}
