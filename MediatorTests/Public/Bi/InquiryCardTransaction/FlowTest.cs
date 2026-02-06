using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Bi.InquiryCardTransaction.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Bi.InquiryCardTransaction
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Bi.InquiryCardTransaction.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Bi.InquiryCardTransaction.Mediator>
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
                return @"{ ""Report"":[
                      {
                      ""TRANSACTION_DATE"": ""14000416"",
                      ""TRANSACTION_TIME"": ""182207"",
                      ""CARD_NUMBER"": ""5054161011660358"",
                    ""TRANSACTION_TYPE_NAME"": ""انتقال وجه"",
                    ""AMOUNT"": ""900000"",
                    ""BANK_ACQ_NAME"": ""بانک گردشگری"",
                    ""SECOUND_CARD_NUMBER"": ""6037997393674800"",
                    ""TERMINAL_ID"": ""115"",
                    ""SRC_TRNSEQCNTR"": ""629088"",
                    ""NETWORK_REF_ID"": ""124238901"",
                    ""RESULT_NAME"": ""موفق""
                        }
                      ]}";
            }

            private string GenerateUnSuccessBiResponse()
            {
                return @"{ ""Report"": [] }";
            }
            #endregion
        }
    }
}
