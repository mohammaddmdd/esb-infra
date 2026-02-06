using Mediator.In.Core.ViewMandateInfo.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.ViewMandateInfo
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.ViewMandateInfo.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.ViewMandateInfo.Mediator>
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
            return @"<com.fanap.business.directdebit.valueobjects.MandateInfoServiceVO>
                        <mandateRequestId>1000</mandateRequestId>
                        <registerDate>1399/03/12</registerDate>
                        <referredDocNo>120898ZZ</referredDocNo>
                        <isDebtor>true</isDebtor>
                        <customerNumber>10504</customerNumber>
                        <debtorNationalityName>ایران</debtorNationalityName>
                        <debtorName>زهرا کيهاني</debtorName>
                        <debtorId>0081068621</debtorId>
                        <debtorRegistrationNo>34635</debtorRegistrationNo>
                        <debtorMobileNumber>+98aaa-9121236580</debtorMobileNumber>
                        <debtorPostalCode>1138954326</debtorPostalCode>
                        <debtorAddress>محل کار - تهران - تهران - جردن -   پلاک 33</debtorAddress>
                        <debtorEmailAddress>maede.ghalambor@gmail.com</debtorEmailAddress>
                        <debtorBankName>پاسارگاد</debtorBankName>
                        <debtorIban>IR490572001011100010045028</debtorIban>
                        <debtorBranchCode>1</debtorBranchCode>
                        <creditorNationalityName>ایران</creditorNationalityName>
                        <creditorName>الهام خدابنده لو</creditorName>
                        <creditorNationalCode>0081068621</creditorNationalCode>
                        <creditorRegistrationNo>111111111111111111111</creditorRegistrationNo>
                        <creditorMobileNumber></creditorMobileNumber>
                        <creditorPostalCode>111111111</creditorPostalCode>
                        <creditorAddress></creditorAddress>
                        <creditorEmailAddress>ايميل</creditorEmailAddress>
                        <creditorBankName>توسعه تعاون</creditorBankName>
                        <creditorIban>IR270220180205112452320001</creditorIban>
                        <creditorBranchCode></creditorBranchCode>
                        <creditorId>IR40ZZZIR270220180205112452320001</creditorId>
                        <maxAmount>1000</maxAmount>
                        <periodValue>ماهانه</periodValue>
                        <fromDate>1399/03/20</fromDate>
                        <remainingAmountDepositNumber>1.20.10504.1</remainingAmountDepositNumber>
                        <referredDocTypeValue>قبوض</referredDocTypeValue>
                        <toDate>1399/03/21</toDate>
                        <stateValue>تایید شده</stateValue>
                        <referredDocDate>1399/03/08</referredDocDate>
                        <rsCode>DD_01</rsCode>
                        <transactionCode>-1</transactionCode>
                        <otherValues/>
                        <errorMessage></errorMessage>
                        <responseTimeMillis>3126</responseTimeMillis>
                        <requestDateTime>1400/11/10-09:33.05.583</requestDateTime>
                        <responseDateTime>1400/11/10-09:33.08.709</responseDateTime>
                    </com.fanap.business.directdebit.valueobjects.MandateInfoServiceVO>";
        }
        private static string GenerateUnSuccessCoreResponse()
        {
            return @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                        <rsCode>DD_166</rsCode>
                        <transactionCode>-1</transactionCode>
                        <otherValues/>
                        <errorMessage>درخواستی به شماره10wوجود ندارد</errorMessage>
                        <responseTimeMillis>69</responseTimeMillis>
                        <requestDateTime>1400/11/10-09:34.19.580</requestDateTime>
                        <responseDateTime>1400/11/10-09:34.19.649</responseDateTime>
                    </com.fanap.business.deposit.valueobjects.GeneralVO>";
        }
    }
}
