using System;
using System.Collections.Generic;
using System.Text;
using UnitTest.Infrastructure;
using Mediator.Core.GetBailInfo;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Core.GetTransactionCodeFromTransactionId
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetTransactionCodeFromTransactionId.Mediator>
    {
        [Fact]
        public async Task Mediator_Succeess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionId': 'C3109-E4cbf30f908dc4b92a92f71cca0e02bbe-2759'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.service.management.serviceobjects.ServiceTransactionReturnVO>
                                                              <transactionId>C3109-E4cbf30f908dc4b92a92f71cca0e02bbe-2759</transactionId>
                                                              <transactionNumber>0.0.0.0:8080$98_1584537152023_admin_10.20.11.112_100</transactionNumber>
                                                              <date>1398/12/28</date>
                                                              <time>16:42:32.023</time>
                                                              <ipAddress>10.20.11.112</ipAddress>
                                                              <authorityUid>admin</authorityUid>
                                                              <serviceName>register-ct-request</serviceName>
                                                              <usecaseList>false</usecaseList>
                                                              <rsCode>MA_01</rsCode>
                                                              <transactionCode>-1</transactionCode>
                                                              <otherValues/>
                                                              <errorMessage></errorMessage>
                                                              <responseTimeMillis>5850</responseTimeMillis>
                                                              <requestDateTime>1399/07/13-09:34.46.518</requestDateTime>
                                                              <responseDateTime>1399/07/13-09:34.52.368</responseDateTime>
                                                            </com.fanap.service.management.serviceobjects.ServiceTransactionReturnVO>
                                                            ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_NotFound_RsCode1055()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{ 'TransactionId': 'C3109-E4cbf30f908dc4b92a92f71cca0e02bbe-27591'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"<com.fanap.service.management.serviceobjects.ServiceTransactionReturnVO>
                                                      <rsCode>MA_04</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>1029</responseTimeMillis>
                                                      <requestDateTime>1399/07/13-09:40.29.123</requestDateTime>
                                                      <responseDateTime>1399/07/13-09:40.30.152</responseDateTime>
                                                    </com.fanap.service.management.serviceobjects.ServiceTransactionReturnVO>";
            DispatcherMessage.MediatorNamespace = "Mediator.Core.GetTransactionCodeFromTransactionId".ToUpper();
            DispatcherMessage.MediatorNamespaces = new List<string> { DispatcherMessage.MediatorNamespace };
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1055", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator__IfNullOrEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'TransactionId': ''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

    }
}
