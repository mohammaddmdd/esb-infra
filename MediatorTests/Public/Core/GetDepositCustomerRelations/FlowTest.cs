using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetDepositCustomerRelations
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetDepositCustomerRelations.Mediator>
    {
        [Fact]
        public async Task GetDepositCustomerRelations_Shared_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'DepositNumberOrIban':'201.20.10010.1'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.DepositRelationsVO>
                                                          <relationList>
                                                            <com.fanap.business.deposit.valueobjects.DepositRelationVO>
                                                              <customerNumber>21</customerNumber>
                                                              <portion>50</portion>
                                                              <relationType>صاحب سپرده و امضاء</relationType>
                                                            </com.fanap.business.deposit.valueobjects.DepositRelationVO>
                                                            <com.fanap.business.deposit.valueobjects.DepositRelationVO>
                                                              <customerNumber>10059</customerNumber>
                                                              <portion>50</portion>
                                                              <relationType>صاحب سپرده</relationType>
                                                            </com.fanap.business.deposit.valueobjects.DepositRelationVO>
                                                          </relationList>
                                                          <rsCode>DE_01</rsCode>
                                                          <transactionCode>-1</transactionCode>
                                                          <otherValues/>
                                                          <errorMessage></errorMessage>
                                                          <responseTimeMillis>7269</responseTimeMillis>
                                                          <requestDateTime>1399/04/22-18:22.23.448</requestDateTime>
                                                          <responseDateTime>1399/04/22-18:22.30.717</responseDateTime>
                                                        </com.fanap.business.deposit.valueobjects.DepositRelationsVO>
                                                        ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.True(DispatcherMessage.EndPointResponse.Contains("IsSuccess :true") &&
                        DispatcherMessage.EndPointResponse.Contains("IsShared :true"));
        }

        [Fact]
        public async Task GetDepositCustomerRelations_NotShared_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'DepositNumberOrIban':'1.10.10006.1'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.DepositRelationsVO>
                                                      <relationList>
                                                        <com.fanap.business.deposit.valueobjects.DepositRelationVO>
                                                          <customerNumber>10006</customerNumber>
                                                          <portion>100</portion>
                                                          <relationType>صاحب سپرده و امضاء</relationType>
                                                        </com.fanap.business.deposit.valueobjects.DepositRelationVO>
                                                      </relationList>
                                                      <rsCode>DE_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>6053</responseTimeMillis>
                                                      <requestDateTime>1399/04/22-18:31.43.620</requestDateTime>
                                                      <responseDateTime>1399/04/22-18:31.49.673</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.DepositRelationsVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.True(DispatcherMessage.EndPointResponse.Contains("IsSuccess :true") &&
                        DispatcherMessage.EndPointResponse.Contains("IsShared :false"));
        }

        [Fact]
        public async Task GetDepositCustomerRelations_EmptyDepositNumberOrIban_RSCode1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'DepositNumberOrIban':''}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

            DispatcherMessage.EndPointResponse = @"{
                                                        ""RsCode"": 1038,
                                                        ""Message"": ""اطلاعات ورودي اشتباه مي باشد."",
                                                        ""IsSuccess"": false
                                                    }";

            Assert.Contains("1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }


        [Fact]
        public async Task GetDepositCustomerRelations_InvalidDepositNumberOrIban_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'DepositNumberOrIban':'0'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.DepositRelationsVO>
                                                      <rsCode>DE_06</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>سپرده یافت نشد</errorMessage>
                                                      <responseTimeMillis>468</responseTimeMillis>
                                                      <requestDateTime>1399/04/22-18:35.28.474</requestDateTime>
                                                      <responseDateTime>1399/04/22-18:35.28.942</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.DepositRelationsVO>
                                                    ";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}

