using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetMobileNumByCustomerNum
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetMobileNumByCustomerNum.Mediator>
    {
        [Fact]
        public async Task GetMobileNumByCustomerNum_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber':'431631'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.customer.valueobjects.SearchCustomerCellPhoneVO>
                                                      <cellPhoneNumber>09195645698</cellPhoneNumber>
                                                      <verifiedCellPhoneNumber>false</verifiedCellPhoneNumber>
                                                      <rsCode>CU_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>20280</responseTimeMillis>
                                                      <requestDateTime>1399/04/24-09:46.23.029</requestDateTime>
                                                      <responseDateTime>1399/04/24-09:46.43.309</responseDateTime>
                                                    </com.fanap.business.customer.valueobjects.SearchCustomerCellPhoneVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task GetMobileNumByCustomerNum_EmptyCustomerNumber_RSCode1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber':''}");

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
        public async Task GetMobileNumByCustomerNum_InvalidCustomerNumber_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber':'0'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                                                      <rsCode>EXCEPTION</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>object with key = &apos;customerVO&apos; not found.</errorMessage>
                                                      <responseTimeMillis>21231</responseTimeMillis>
                                                      <requestDateTime>1399/04/24-09:49.49.917</requestDateTime>
                                                      <responseDateTime>1399/04/24-09:50.11.148</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}

