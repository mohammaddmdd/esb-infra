using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetEconomicalSection
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetEconomicalSection.Mediator>
    {
        [Fact]
        public async Task Mediator_GetEconomicalSection_succeess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'LoanTypeCode': '145669'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.service.shared.serviceobjects.EconomicalSectionListVO>
                                                      <economicalSectionVOS>
                                                        <com.fanap.service.shared.serviceobjects.EconomicalSectionVO>
                                                          <code>5</code>
                                                          <name>اقتصادي 33</name>
                                                        </com.fanap.service.shared.serviceobjects.EconomicalSectionVO>
                                                        <com.fanap.service.shared.serviceobjects.EconomicalSectionVO>
                                                          <code>12346</code>
                                                          <name>اقتصادي ضمانت نامه</name>
                                                        </com.fanap.service.shared.serviceobjects.EconomicalSectionVO>
                                                        <com.fanap.service.shared.serviceobjects.EconomicalSectionVO>
                                                          <code>22</code>
                                                          <name>اقتصادي دي دي</name>
                                                        </com.fanap.service.shared.serviceobjects.EconomicalSectionVO>
                                                      </economicalSectionVOS>
                                                      <rsCode>LO_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>1607</responseTimeMillis>
                                                      <requestDateTime>1399/06/12-09:12.53.812</requestDateTime>
                                                      <responseDateTime>1399/06/12-09:12.55.419</responseDateTime>
                                                    </com.fanap.service.shared.serviceobjects.EconomicalSectionListVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_GetEconomicalSection_IfLoanTypeCodeIsEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'LoanTypeCode': ''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task Mediator_GetEconomicalSection_IfLoanTypeCodeNotExist()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'LoanTypeCode': '11111145669'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.service.shared.serviceobjects.EconomicalSectionListVO>
                                                      <rsCode>LO_98</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>1763</responseTimeMillis>
                                                      <requestDateTime>1399/06/12-09:14.49.407</requestDateTime>
                                                      <responseDateTime>1399/06/12-09:14.51.170</responseDateTime>
                                                    </com.fanap.service.shared.serviceobjects.EconomicalSectionListVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
