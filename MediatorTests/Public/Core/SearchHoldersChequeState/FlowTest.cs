using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.SearchHoldersChequeState.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchHoldersChequeState
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.SearchHoldersChequeState.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchHoldersChequeState.Mediator>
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
            public async Task Mediator_WhenDataIsInvalidOrListIsEmpty_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1122, result.RsCode);
            }

            #region
            private string GenerateSuccessCoreResponse()
            {
                return @"<list>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>57</bankCode>
    <bankName>پاسارگاد</bankName>
    <chequeNumber>203/15342</chequeNumber>
    <chequeDate>1400/06/21</chequeDate>
    <chequeAmount>1000007</chequeAmount>
    <chequeState> واگذاری داخلی</chequeState>
    <lastRequestState>تایید شده</lastRequestState>
    <lastRequestStateDate>1400/06/20</lastRequestStateDate>
    <totalCount>111</totalCount>
    <rsCode>CHQ_1</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>عملیات با موفقیت انجام شد.</errorMessage>
    <responseTimeMillis>1056828</responseTimeMillis>
    <requestDateTime>1400/10/12-15:00.26.804</requestDateTime>
    <responseDateTime>1400/10/12-15:18.03.632</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>57</bankCode>
    <bankName>پاسارگاد</bankName>
    <chequeNumber>1400/777006</chequeNumber>
    <chequeDate>1400/06/27</chequeDate>
    <chequeAmount>9000</chequeAmount>
    <chequeState> واگذاری داخلی</chequeState>
    <lastRequestState>تایید شده</lastRequestState>
    <lastRequestStateDate>1400/06/26</lastRequestStateDate>
    <totalCount>111</totalCount>
    <rsCode>CHQ_1</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>عملیات با موفقیت انجام شد.</errorMessage>
    <responseTimeMillis>1056828</responseTimeMillis>
    <requestDateTime>1400/10/12-15:00.26.804</requestDateTime>
    <responseDateTime>1400/10/12-15:18.03.632</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
  <com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
    <bankCode>57</bankCode>
    <bankName>پاسارگاد</bankName>
    <chequeNumber>1400/777005</chequeNumber>
    <chequeDate>1400/06/28</chequeDate>
    <chequeAmount>9000</chequeAmount>
    <chequeState> واگذاری داخلی</chequeState>
    <lastRequestState>تایید شده</lastRequestState>
    <lastRequestStateDate>1400/06/27</lastRequestStateDate>
    <totalCount>111</totalCount>
    <rsCode>CHQ_1</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>عملیات با موفقیت انجام شد.</errorMessage>
    <responseTimeMillis>1056828</responseTimeMillis>
    <requestDateTime>1400/10/12-15:00.26.804</requestDateTime>
    <responseDateTime>1400/10/12-15:18.03.632</responseDateTime>
  </com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO>
</list>";
            }

            private string GenerateUnSuccessCoreResponse()
            {
                return @"<list/>";
            }
            #endregion
        }
    }
}
