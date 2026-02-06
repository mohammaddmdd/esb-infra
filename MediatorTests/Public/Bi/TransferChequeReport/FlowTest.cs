using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Bi.TransferChequeReport.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Bi.TransferChequeReport
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Bi.TransferChequeReport.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Bi.TransferChequeReport.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessBiResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenNoRecordFound_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessBiResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1122, result.RsCode);
            }

            #region
            private string GenerateSuccessBiResponse()
            {
                return @"{
  ""Report"": [
    {
      ""CREDITORDEPOSITNUMBER"": ""1.1515.10645.1"",
      ""OWNERDEPOSITNUMORIBAN"": ""IR340570000115100010645601"",
      ""SAYADSERIALNUMBER"": """",
      ""CURRENCYNAME"": ""ريال"",
      ""CHEQUEDEPOSITDATE"": ""1400/09/30-16:41.29.241"",
      ""OWNERBRANCHCODE"": ""1"",
      ""OWNERBRANCHNAME"": ""ستاد"",
      ""OWNERBANKNAME"": ""پاسارگاد"",
      ""CHEQUESTATE"": "" واگذاری داخلی"",
      ""CHEQUEAMOUNT"": ""100000000"",
      ""CHEQUENUMBER"": ""12/123456"",
      ""CHEQUEDATE"": ""1400/10/01"",
      ""CHEQUETYPE"": ""COMMON_CHEQUE""
    }
  ]
}";
            }

            private string GenerateUnSuccessBiResponse()
            {
                return @"{
  ""Report"": []
}";
            }
            #endregion
        }
    }
}
