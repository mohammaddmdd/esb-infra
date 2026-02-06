using Mediator.In.Core.RegisterMandateRequest.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;


namespace MediatorTests.Public.Core.RegisterMandateRequest
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.RegisterMandateRequest.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                DispatcherMessage.RequestHeaders.Add("Authorization", new string[] { "test" });
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.RegisterMandateRequest.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenGenerateUnSuccessCoreResponse()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenGenerateUnSuccessCoreResponse2()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse2 ();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.report.valueobjects.directdebit.MandateRequestRegistrationServiceVO>
                          <mandateRequestId>000987555</mandateRequestId>
                          <registerDate>1400/11/06</registerDate>
                          <referredDocNo>120898ZZ</referredDocNo>
                          <isDebtor>true</isDebtor>
                          <customerNumber>2010</customerNumber>
                          <debtorNationality>ایران</debtorNationality>
                          <debtorName>elham دخابدده</debtorName>
                          <debtorId>0202162923</debtorId>
                          <debtorRegistrationNo>0</debtorRegistrationNo>
                          <debtorMobileNumber>+98-9127186505</debtorMobileNumber>
                          <debtorPostalCode>3176548911</debtorPostalCode>
                          <debtorAddress>محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد 1</debtorAddress>
                          <debtorEmailAddress>elhamkhodabandelu@gmail.com</debtorEmailAddress>
                          <debtorBankName>پاسارگاد</debtorBankName>
                          <debtorIban>IR490572001011100010045028</debtorIban>
                          <debtorBranchCode>1</debtorBranchCode>
                          <creditorNationality>ایران</creditorNationality>
                          <creditorName>الهام خدابنده لو</creditorName>
                          <creditorNationalCode>0081068621</creditorNationalCode>
                          <creditorRegistrationNo>1</creditorRegistrationNo>
                          <creditorMobileNumber>+98-9350533974</creditorMobileNumber>
                          <creditorPostalCode>11</creditorPostalCode>
                          <creditorAddress>نشانی</creditorAddress>
                          <creditorEmailAddress>ایمیل</creditorEmailAddress>
                          <creditorBankName>توسعه تعاون</creditorBankName>
                          <creditorIban>IR270220180205112452320001</creditorIban>
                          <creditorBranchCode>1</creditorBranchCode>
                          <creditorId>IR40ZZZIR270220180205112452320001</creditorId>
                          <maxAmount>1000</maxAmount>
                          <period>ماهانه</period>
                          <fromDate>1400/11/18</fromDate>
                          <remainingAmountDepositNumber>1.10.2010.2</remainingAmountDepositNumber>
                          <referredDocType>قبوض</referredDocType>
                          <toDate>1400/12/19</toDate>
                          <state>ثبت شده</state>
                          <referredDocDate>1399/03/08</referredDocDate>
                          <rsCode>DD_01</rsCode>
                          <transactionCode>-1</transactionCode>
                          <otherValues/>
                          <errorMessage></errorMessage>
                          <responseTimeMillis>3218</responseTimeMillis>
                          <requestDateTime>1400/11/06-15:15.47.571</requestDateTime>
                          <responseDateTime>1400/11/06-15:15.50.789</responseDateTime>
                    </com.fanap.business.report.valueobjects.directdebit.MandateRequestRegistrationServiceVO>";
        }
        private static string GenerateUnSuccessCoreResponse()
        {
            return @"<com.fanap.business.report.valueobjects.directdebit.MandateRequestRegistrationServiceVO>
                        <rsCode>DD_06</rsCode>
                        <transactionCode>-1</transactionCode>
                        <otherValues/>
                        <errorMessage>شماره درخواست وارد شده تکراری می باشد.</errorMessage>
                        <responseTimeMillis>4521</responseTimeMillis>
                        <requestDateTime>1400/11/06-15:17.13.221</requestDateTime>
                        <responseDateTime>1400/11/06-15:17.17.742</responseDateTime>
                     </com.fanap.business.report.valueobjects.directdebit.MandateRequestRegistrationServiceVO>";
        }

        private static string GenerateUnSuccessCoreResponse2()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                      <rsCode>DD_116</rsCode>
                      <transactionCode>-1</transactionCode>
                      <otherValues/>
                      <errorMessage>فیلد شماره مشتری دارای کاراکتر غیرعددی است</errorMessage>
                      <responseTimeMillis>79</responseTimeMillis>
                      <requestDateTime>1400/11/06-15:18.33.006</requestDateTime>
                      <responseDateTime>1400/11/06-15:18.33.085</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}