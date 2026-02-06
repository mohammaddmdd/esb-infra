using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetPayaEndToEndIdByTransactionCode
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetPayaEndToEndIdByTransactionCode.Mediator>
    {
        [Fact]
        public async Task Mediator_GetPayaEndToEndIdByTransactionCode_succeess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionCode': '0.0.0.0:8080$224_1578149742617_admin_10.20.11.112_100'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
                                                      <cts>
                                                        <com.fanap.business.ach.valueobjects.CTRequestReturnResult>
                                                          <id>0</id>
                                                          <endToEndId>9810140572486297</endToEndId>
                                                          <rsCode>ACH_01</rsCode>
                                                          <transactionCode>-1</transactionCode>
                                                          <otherValues/>
                                                          <errorMessage></errorMessage>
                                                          <responseTimeMillis>0</responseTimeMillis>
                                                          <requestId></requestId>
                                                        </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
                                                      </cts>
                                                      <rsCode>ACH_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>6053</responseTimeMillis>
                                                      <requestDateTime>1399/06/05-15:03.30.229</requestDateTime>
                                                      <responseDateTime>1399/06/05-15:03.36.282</responseDateTime>
                                                    </com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_GetPayaEndToEndIdByTransactionCode_IfTransactionCodeIsEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'TransactionCode': ''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task Mediator_GetPayaEndToEndIdByTransactionCode_IfTrnsactionCodeNotExist()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionCode': '1.0.0.0:8080$224_1578149742617_admin_10.20.11.112_100'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
                                                      <rsCode>ACH_17</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>کد تراکنش داده شده نامعتبر است</errorMessage>
                                                      <responseTimeMillis>5928</responseTimeMillis>
                                                      <requestDateTime>1399/06/05-15:11.59.425</requestDateTime>
                                                      <responseDateTime>1399/06/05-15:12.05.353</responseDateTime>
                                                    </com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }



    }
}
