using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Sepah.GetAccountSepah.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Sepah.GetAccountSepah
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Sepah.GetAccountSepah.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Sepah.GetAccountSepah.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnErrorCode12()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessSepahResponse();
                DispatcherMessage.SetExtraValue("PersonCode", "1");
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.Equal(12, result.ErrorCode);
            }

            [Fact]
            public async Task Mediator_WhenPersonCodeIsInvalid_RerurnErrorCode19()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessSepahResponse();
                DispatcherMessage.SetExtraValue("PersonCode", "2");
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.Equal(19, result.ErrorCode);
            }

            [Fact]
            public async Task Mediator_WhenAccountNotFound_ReturnErrorCode4()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessSepahResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.Equal(4, result.ErrorCode);
            }

            #region
            private string GenerateSuccessSepahResponse()
            {
                return @"{
    ""result"": [
        {
                    ""Account"": ""10197990065"",
            ""Balance"": 200.0,
            ""Iban"": ""IR230150000000010197990065"",
            ""Arz"": 1,
            ""CustomerType"": 1
        }
    ],
    ""oprDesc"": ""عملیات با موافقت انجام پذیرفت""
}";
            }

            private string GenerateUnSuccessSepahResponse()
            {
                return @"{
    ""result"": [],
    ""oprDesc"": ""حسابی یافت نشد""
}";
            }
            #endregion
        }
    }
}
