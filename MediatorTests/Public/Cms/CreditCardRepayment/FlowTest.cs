using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Cms.CreditCardRepayment
{
    public class FlowTest : MediatorInitializer<Mediator.Cms.CreditCardRepayment.Mediator>
    {

        [Fact]
        public async Task CreditCardRepayment_SuccessFul()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':'5022297300000754','Amount':1,'DepositNumber':'1.20.11801.1' }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardAccountDetailInfo>
                                                      <rsCode>Success</rsCode>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <inputData>General</inputData>
                                                      <coreRSCode></coreRSCode>
                                                      <creditLimit>5.0E7</creditLimit>
                                                      <openToBuy>5.0E7</openToBuy>
                                                      <mainDebitAmt>0.0</mainDebitAmt>
                                                      <feeDebitAmt>0.0</feeDebitAmt>
                                                      <interestDebitAmt>19.0</interestDebitAmt>
                                                      <suspendDebitAmt>0.0</suspendDebitAmt>
                                                      <totalDebitAmt>19.0</totalDebitAmt>
                                                      <expireDate>1400/02/10</expireDate>
                                                      <mainFacilityAmt>0.0</mainFacilityAmt>
                                                      <interestFacilityAmt>0.0</interestFacilityAmt>
                                                      <surchargeFacilityAmt>0.0</surchargeFacilityAmt>
                                                      <totalFacilityAmt>0.0</totalFacilityAmt>
                                                      <discountAmount>0.0</discountAmount>
                                                      <totalPayableAmount>19.0</totalPayableAmount>
                                                      <totalPayableAmountWithoutDiscount>19.0</totalPayableAmountWithoutDiscount>
                                                      <lastStatementTotalDebitAndTotalInstallmentAmt>19.0</lastStatementTotalDebitAndTotalInstallmentAmt>
                                                      <nextStatementTotalDebitAndTotalInstallmentAmt>19.0</nextStatementTotalDebitAndTotalInstallmentAmt>
                                                    </com.fanap.cms.service.valueobjects.CardAccountDetailInfo>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains(" RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));


        }

        [Fact]
        public async Task CreditCardRepayment_CardPanEmpty_unSuccessful()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':'','Amount':1,'DepositNumber':'1.20.11801.1' }");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public void CreditCardRepayment_GreateAmount_RsCode1772()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':'5022297300000754','Amount':10000000,'DepositNumber':'1.20.11801.1' }");

            Task.Run(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }).Wait();


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardAccountDetailInfo>
                                                                  <rsCode>InvalidInputData</rsCode>
                                                                  <message>مبلغ پرداخت بیش تر از کل بدهی پرونده در این لحظه می باشد</message>
                                                                  <inputData>GreatAmount</inputData>
                                                                  <coreRSCode></coreRSCode>
                                                                </com.fanap.cms.service.valueobjects.CardAccountDetailInfo>";

            Task.Run(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }).Wait();

            Assert.Contains("RsCode :1772", DispatcherMessage.EndPointResponse.Replace('"', ' '));


        }

        [Fact]
        public void CreditCardRepayment_CoreException_RsCode1773()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CardNumber':'5022297300000754','Amount':1,'DepositNumber':'1.20.11801.1' }");

            Task.Run(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }).Wait();


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardAccountDetailInfo>
                                                                  <rsCode>CoreResponseException</rsCode>
                                                                  <message>نمایش خطای کر</message>
                                                                  <inputData></inputData>
                                                                  <coreRSCode></coreRSCode>
                                                                </com.fanap.cms.service.valueobjects.CardAccountDetailInfo>";

            Task.Run(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }).Wait();

            Assert.Contains("RsCode :1773", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("نمایش خطای کر", DispatcherMessage.EndPointResponse.Replace('"', ' '));


        }

        [Fact]
        public async Task CreditCardRepayment_SuccessWithoutLoanFile()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CardNumber"":""5022297300000754"",""Amount"":1,""DepositNumber"":""1.20.11801.1"" }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.CardAccountDetailInfo>
                                                      <rsCode>Success</rsCode>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <inputData>General</inputData>
                                                      <coreRSCode></coreRSCode>
                                                      <creditLimit>5.0E7</creditLimit>
                                                      <openToBuy>5.0E7</openToBuy>
                                                      <mainDebitAmt>0.0</mainDebitAmt>
                                                      <feeDebitAmt>0.0</feeDebitAmt>
                                                      <interestDebitAmt>19.0</interestDebitAmt>
                                                      <suspendDebitAmt>0.0</suspendDebitAmt>
                                                      <totalDebitAmt>19.0</totalDebitAmt>
                                                      <expireDate>1400/02/10</expireDate>
                                                    </com.fanap.cms.service.valueobjects.CardAccountDetailInfo>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains(" RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));


        }

    }
}
