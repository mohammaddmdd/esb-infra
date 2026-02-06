using Mediator.In.Core.ModifyMandateInfo.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.ModifyMandateInfo
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.ModifyMandateInfo.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.ModifyMandateInfo.Mediator>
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
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.report.valueobjects.directdebit.ModifyMandateServiceInfoVO>
  <mandateRequestId>0009875553</mandateRequestId>
  <oldMandateRequestId>0009875553</oldMandateRequestId>
  <referredDocNo>120898ZZ</referredDocNo>
  <isDebtor>true</isDebtor>
  <customerNumber>10504</customerNumber>
  <debtorNationalityName>ایران</debtorNationalityName>
  <debtorName>محمد يکهايي</debtorName>
  <debtorId>0533215595</debtorId>
  <debtorRegistrationNo>34635</debtorRegistrationNo>
  <debtorMobileNumber>+98-9122756454</debtorMobileNumber>
  <debtorPostalCode>1631684858</debtorPostalCode>
  <debtorAddress>محل سکونت - تهران - تهران - جردن - 7 -   پلاک 33 -   طبقه 4 -   واحد 4</debtorAddress>
  <debtorEmailAddress>maede.ghalambor@gmail.com</debtorEmailAddress>
  <debtorBankName>پاسارگاد</debtorBankName>
  <debtorIban>IR490572001011100010045028</debtorIban>
  <debtorBranchCode>1</debtorBranchCode>
  <creditorNationalityName>ایران</creditorNationalityName>
  <creditorName>الهام خدابنده لو</creditorName>
  <creditorNationalCode>0068308809</creditorNationalCode>
  <creditorRegistrationNo>1</creditorRegistrationNo>
  <creditorMobileNumber>+98-9350533974</creditorMobileNumber>
  <creditorPostalCode>11</creditorPostalCode>
  <creditorAddress>نشانی</creditorAddress>
  <creditorEmailAddress>نشانی</creditorEmailAddress>
  <creditorBankName>توسعه تعاون</creditorBankName>
  <creditorIban>IR270220180205112452320001</creditorIban>
  <creditorBranchCode>1</creditorBranchCode>
  <creditorId>IR40ZZZIR270220180205112452320001</creditorId>
  <maxAmount>1000</maxAmount>
  <periodValue>ماهانه</periodValue>
  <fromDate>1400/11/25</fromDate>
  <remainingAmountDepositNumber>1.10.2010.2</remainingAmountDepositNumber>
  <referredDocTypeValue>قبوض</referredDocTypeValue>
  <toDate>1400/11/28</toDate>
  <stateValue>ثبت شده</stateValue>
  <referredDocDate>1399/12/20</referredDocDate>
  <rsCode>DD_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2782</responseTimeMillis>
  <requestDateTime>1400/11/23-10:02.01.140</requestDateTime>
  <responseDateTime>1400/11/23-10:02.03.922</responseDateTime>
</com.fanap.business.report.valueobjects.directdebit.ModifyMandateServiceInfoVO>";
        }
        private static string GenerateUnSuccessCoreResponse()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>DD_190</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>امکان ویرایش برای مجور با شماره درخواست 1000 وجود ندارد.</errorMessage>
  <responseTimeMillis>1176</responseTimeMillis>
  <requestDateTime>1400/11/10-08:52.57.011</requestDateTime>
  <responseDateTime>1400/11/10-08:52.58.187</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}
