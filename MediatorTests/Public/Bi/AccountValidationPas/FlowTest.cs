using System.Text;
using System.Threading.Tasks;
using Mediator.In.Bi.AccountValidationPas.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Bi.AccountValidationPas
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Bi.AccountValidationPas.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Bi.AccountValidationPas.Mediator>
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
            public async Task Mediator_WhenDepositNumberIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessBiResponseWhenDepositNumberIsInvalid();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenStartDateIsBiggerThanEndDate_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessBiResponseWhenFromDateIsBiggerThanToDate();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenFromDateIsSoCloseToEndDate_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessBiResponseWhenFromDateIsSoCloseToEndDate();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDepositNumbersEmpty_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessBiResponseWhenDepositNumbersEmpty();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessBiResponse()
            {
                return @"{
                  ""Report"": [
                    {
                     ""ERROR_DESC"": ""موفق"",
                      ""ERROR_CODE"": ""0"",
                      ""RESPONSE"": ""FALSE"",
                      ""DEPOSIT_NUMBER"": ""1.10.10006.4""
                    },
                    {
                      ""ERROR_DESC"": ""موفق"",
                      ""ERROR_CODE"": ""0"",
                      ""RESPONSE"": ""FALSE"",
                      ""DEPOSIT_NUMBER"": ""1.10.10006.4""
                    }
                  ]
                }";
            }

            private string GenerateUnSuccessBiResponseWhenDepositNumberIsInvalid()
            {
                return @"{
                  ""Report"": [
                    {
                                    ""ERROR_DESC"": ""شماره سپرده نامعتبر ميباشد"",
                      ""ERROR_CODE"": ""5"",
                      ""RESPONSE"": "" "",
                      ""DEPOSIT_NUMBER"": ""1.10.10006.40""
                    }
                  ]
                }";
            }

            private string GenerateUnSuccessBiResponseWhenFromDateIsBiggerThanToDate()
            {
                return @"{
                  ""Report"": [
                    {
                      ""ERROR_DESC"": ""تاريخ شروع بزرگتر از تاريخ پايان ميباشد"",
                      ""ERROR_CODE"": ""3"",
                      ""RESPONSE"": "" "",
                      ""DEPOSIT_NUMBER"": """" 
                    }
                  ]
                }";
            }

            private string GenerateUnSuccessBiResponseWhenFromDateIsSoCloseToEndDate()
            {
                return @"{
                  ""Report"": [
                    {
                      ""ERROR_DESC"": ""محاسبه يک سوم دوره امکانپذير نميباشد"",
                      ""ERROR_CODE"": ""6"",
                      ""RESPONSE"": "" "",
                      ""DEPOSIT_NUMBER"": """" 
                    }
                  ]
                }";
            }

            private string GenerateUnSuccessBiResponseWhenDepositNumbersEmpty()
            {
                return @"{
                  ""Report"": [
                    {
                      ""ERROR_DESC"": ""آرايه سپرده خالي ميباشد"",
                      ""ERROR_CODE"": ""4"",
                      ""RESPONSE"": "" "",
                      ""DEPOSIT_NUMBER"": """" 
                    }
                  ]
                }";
            }
            #endregion
        }
    }
}
