using Mediator.In.Insurance.Country.Models;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.Country
{
    public class FlowTest
    {

        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.Country.Mediator>
        {

            public OutflowTest()
            {
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                DispatcherMessage.ApiOptions.Add("CountryExpireDay", "30");

            }


            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }


            [Fact]
            public async Task Mediator_WhenSuccessIsFalseInResponse_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenHttpStatusCodeIsBadRequest_ReturnUnsuccess()
            {
                DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(804, result.RsCode);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"[
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""id"": ""15"",
        ""title"": ""ژاپن"",
        ""centInsurCode"" : ""0""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""id"": ""59"",
        ""title"": ""چين"",
        ""centInsurCode"" : ""0""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""id"": ""54"",
        ""title"": ""پرتغال"",
        ""centInsurCode"" : ""0""
    }
]";

            }

            private string GenerateUnSuccessResponse()
            {
                return @"[
    {
        ""success"": false,
        ""hasError"": true,
        ""validations"": [],
        ""id"": ""15"",
        ""title"": ""ژاپن"",
        ""centInsurCode"" : ""0""
    }
]";
            }

            #endregion

        }
    }
}