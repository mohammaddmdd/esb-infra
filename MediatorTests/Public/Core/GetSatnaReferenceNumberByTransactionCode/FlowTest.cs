using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetSatnaReferenceNumberByTransactionCode
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetSatnaReferenceNumberByTransactionCode.Mediator>
    {
        [Fact]
        public async Task Mediator_GetSatnaReferenceNumberByTransactionCode_succeess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionCode': '0.0.0.0:8070$616_1579938437575_admin_10.20.11.141_1'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.satna.valueobjects.C2CReturnVO>
                                                      <userReferenceNumber>9811050571000001</userReferenceNumber>
                                                      <rsCode>SATNA_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>5647</responseTimeMillis>
                                                      <requestDateTime>1399/06/04-17:34.33.686</requestDateTime>
                                                      <responseDateTime>1399/06/04-17:34.39.333</responseDateTime>
                                                    </com.fanap.business.satna.valueobjects.C2CReturnVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_GetSatnaReferenceNumberByTransactionCode_IfTransactionCodeIsEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'TransactionCode': ''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task Mediator_GetSatnaReferenceNumberByTransactionCode_IfTrnsactionCodeNotExist()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionCode': '0.0.0.0:8070$616_1579938437575_admin_10.20.11.141_1'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.business.satna.valueobjects.C2CReturnVO>
                                                      <rsCode>SATNA_79</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>شماره تراکنش نامعتبر است</errorMessage>
                                                      <responseTimeMillis>983</responseTimeMillis>
                                                      <requestDateTime>1399/06/04-17:36.43.945</requestDateTime>
                                                      <responseDateTime>1399/06/04-17:36.44.928</responseDateTime>
                                                    </com.fanap.business.satna.valueobjects.C2CReturnVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }



    }
}
