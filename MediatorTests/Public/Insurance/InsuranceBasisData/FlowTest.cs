using Mediator.In.Insurance.InsuranceBasisData.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.InsuranceBasisData
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Insurance.InsuranceBasisData.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.InsuranceBasisData.Mediator>
        {
            public OutflowTest()
            {
                DispatcherMessage.RequestResponse.IncomingHttpRequestBody = @"{
    ""ServiceCode"": 1
}";
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
            }

            [Fact]
            public async Task Mediator_WhenSuccessIsTrue_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenSuccessIsFalse_RerurnUnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenHtttpStatusCodeNotOk_RerurnUnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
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
        ""rangID"": 73,
        ""naam"": ""سفيد روغني""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""rangID"": 489,
        ""naam"": ""test""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""rangID"": 85,
        ""naam"": ""گيلاسي متاليك""
    },
    {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""rangID"": 1,
        ""naam"": ""سفيد""
    },
    {
    ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""rangID"": 44,
        ""naam"": ""گوجه اي""
    }
]";
            }

            private string GenerateUnSuccessResponse()
            {
                return @"[
    {
        ""success"": false,
        ""hasError"": false,
        ""validations"": [],
        ""rangID"": 44,
        ""naam"": ""گوجه اي""
    }
]";
            }
            #endregion
        }
    }
}
