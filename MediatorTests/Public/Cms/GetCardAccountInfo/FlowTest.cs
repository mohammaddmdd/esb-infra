using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.GetCardAccountInfo
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.GetCardAccountInfo.Mediator>
    {
        [Fact]
        public void GetCardAccountInfo_GetData_Successful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':'5022297300000754'}");

            Task.Run(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                }).Wait();

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardAccountDetailInfo>
                                                      <rsCode>Success</rsCode>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <inputData>General</inputData>
                                                      <coreRSCode></coreRSCode>
                                                      <creditLimit>5.0E7</creditLimit>
                                                      <openToBuy>5.0E7</openToBuy>
                                                      <mainDebitAmt>0.0</mainDebitAmt>
                                                      <feeDebitAmt>0.0</feeDebitAmt>
                                                      <interestDebitAmt>18.0</interestDebitAmt>
                                                      <suspendDebitAmt>0.0</suspendDebitAmt>
                                                      <totalDebitAmt>18.0</totalDebitAmt>
                                                      <expireDate>1400/02/10</expireDate>
                                                      <mainFacilityAmt>0.0</mainFacilityAmt>
                                                      <interestFacilityAmt>0.0</interestFacilityAmt>
                                                      <surchargeFacilityAmt>0.0</surchargeFacilityAmt>
                                                      <totalFacilityAmt>0.0</totalFacilityAmt>
                                                      <discountAmount>0.0</discountAmount>
                                                      <totalPayableAmount>18.0</totalPayableAmount>
                                                      <totalPayableAmountWithoutDiscount>18.0</totalPayableAmountWithoutDiscount>
                                                      <lastStatementTotalDebitAndTotalInstallmentAmt>18.0</lastStatementTotalDebitAndTotalInstallmentAmt>
                                                      <nextStatementTotalDebitAndTotalInstallmentAmt>18.0</nextStatementTotalDebitAndTotalInstallmentAmt>
                                                    </com.fanap.cms.service.valueobjects.CardAccountDetailInfo>";
            Task.Run(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }).Wait();

            Assert.Contains(" RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task GetCardAccountInfo_EmptyCardNumber_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':''}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
                       {
                           await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                       });
        }


        [Fact]
        public async Task GetCardAccountInfo_CoreException_RsCode1773()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':'5022297300000754'}");


            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardAccountDetailInfo>
                                                    <rsCode>CoreResponseException</rsCode>
                                                    <message>خطای سمت کر</message>
                                                    <inputData></inputData>
                                                    <coreRSCode>exception</coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.CardAccountDetailInfo>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("خطای سمت کر", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }
    }
}

