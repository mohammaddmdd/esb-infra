using Mediator.In.Core.InquiryLoanFileNumber.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.InquiryLoanFileNumber
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.InquiryLoanFileNumber.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataInvalid_RerurnUnsuccess()
            {
                DispatcherMessage.SetExtraValue("GetTransactionCodeFromTransactionIdEndPointResponse", GenerateUnsuccessEsbResponse());
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.NotEqual(1, result.RsCode);
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Core.InquiryLoanFileNumber.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnRsCode1()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenTransactionNumberNotFound_ReturnIsSuccessFalse()
            {
                DispatcherMessage.EndPointResponse = GenerateUnsuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.Null(result.ResultData);
                Assert.False(result.IsSuccess);
                Assert.NotEqual(1, result.RsCode);
            }
        }

        private static string GenerateUnsuccessEsbResponse()
        {
            return @"{
    ""IsSuccess"": false,
    ""RsCode"": 1055,
    ""Message"": ""شناسه يکتاي تراکنش يافت نشد""
}";
        }

        private static string GenerateSuccessCoreResponse()
        {
            return @"<list>
  <com.fanap.business.loan.valueobjects.InquiryLoanFileNumberVO>
    <fileNumber>1-967-10074-98</fileNumber>
    <rsCode>LO_01</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage></errorMessage>
    <responseTimeMillis>24599</responseTimeMillis>
    <requestDateTime>1401/02/17-16:29.27.774</requestDateTime>
    <responseDateTime>1401/02/17-16:29.52.373</responseDateTime>
  </com.fanap.business.loan.valueobjects.InquiryLoanFileNumberVO>
</list>";
        }
        
        private static string GenerateUnsuccessCoreResponse()
        {
            return @"<list>
  <com.fanap.business.loan.valueobjects.InquiryLoanFileNumberVO>
    <rsCode>LO_1784</rsCode>
    <transactionCode>-1</transactionCode>
    <otherValues/>
    <errorMessage>با شماره تراکنش وارد شده، پرونده تسهیلات یافت نشد.</errorMessage>
    <responseTimeMillis>22081</responseTimeMillis>
    <requestDateTime>1401/02/18-08:32.07.498</requestDateTime>
    <responseDateTime>1401/02/18-08:32.29.579</responseDateTime>
  </com.fanap.business.loan.valueobjects.InquiryLoanFileNumberVO>
</list>";
        }
    }
}
