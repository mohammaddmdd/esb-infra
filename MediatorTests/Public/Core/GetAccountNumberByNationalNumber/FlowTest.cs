using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetAccountNumberByNationalNumber
{
    public class FlowTest : MediatorInitializer<Mediator.Core.GetAccountNumberByNationalNumber.Mediator>
    {
        [Fact]
        public async Task GetAccountNumberByNationalNumber_GetData_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'NationalCode':'0083063811'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.CustomerDepositListVO>
                                                      <DepositList>
                                                        <string>1.1121.10006.5</string>
                                                        <string>1.1121.10006.10</string>
                                                        <string>1.1121.10006.22</string>
                                                        <string>1.1121.10006.33</string>
                                                        <string>1.1121.10006.35</string>
                                                      </DepositList>
                                                      <rsCode>DE_01</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage></errorMessage>
                                                      <responseTimeMillis>29235</responseTimeMillis>
                                                      <requestDateTime>1399/04/08-08:15.30.743</requestDateTime>
                                                      <responseDateTime>1399/04/08-08:15.59.978</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.CustomerDepositListVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains(" RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' ')); 
        }

        [Fact]
        public async Task GetAccountNumberByNationalNumber_EmptyNationalCode_RSCode1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'NationalCode':''}");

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
        public async Task GetAccountNumberByNationalNumber_InvalidNationalCode_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'NationalCode':'00'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.CustomerDepositListVO>
                                                      <rsCode>DE_218</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>مشتری با کد ملی وارد شده در سامانه موجود نمی باشد یا غیر فعال است.</errorMessage>
                                                      <responseTimeMillis>6973</responseTimeMillis>
                                                      <requestDateTime>1399/04/21-11:56.59.028</requestDateTime>
                                                      <responseDateTime>1399/04/21-11:57.06.001</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.CustomerDepositListVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}

