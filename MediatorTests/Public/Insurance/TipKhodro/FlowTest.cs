using Mediator.In.Insurance.TipKhodro.Models;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.TipKhodro
{
    public class FlowTest
    {

        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.TipKhodro.Mediator>
        {


            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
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
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                DispatcherMessage.ApiOptions.Add("InsuranceTypeResponseExpireDate", "2592000000");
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
                Assert.Equal(1775, result.RsCode);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"[
                     {
                     ""success"": true,
                     ""hasError"": false,
                     ""validations"": [],
                     ""tipID"": 9411,
                     ""tip"": ""تريلر بونكر ولوو اف 12"",
                     ""systemID"": 141,
                     ""brandID"": 305,
                     ""brand"": ""ولوو"",
                     ""noeVasilehID"": 3,
                     ""zarfiat"": 2
                     },
                     {
                     ""success"": true,
                     ""hasError"": false,
                     ""validations"": [],
                     ""tipID"": 9412,
                     ""tip"": ""تريلر چادري ولوو اف 12"",
                     ""systemID"": 141,
                     ""brandID"": 305,
                     ""brand"": ""ولوو"",
                     ""noeVasilehID"": 3,
                     ""zarfiat"": 2
                     },
                     {
                     ""success"": true,
                     ""hasError"": false,
                     ""validations"": [],
                     ""tipID"": 9422,
                     ""tip"": ""کمپرسي ماك"",
                     ""systemID"": 26,
                     ""brandID"": 22,
                     ""brand"": ""ماک"",
                     ""noeVasilehID"": 3,
                     ""zarfiat"": 2
                     },
                     {
                     ""success"": true,
                     ""hasError"": false,
                     ""validations"": [],
                     ""tipID"": 9428,
                     ""tip"": ""کاميون کشنده وايت کاماندر"",
                     ""systemID"": 51,
                     ""brandID"": 45,
                     ""brand"": ""وايت"",
                     ""noeVasilehID"": 3,
                     ""zarfiat"": 2
                     },
                     {
                        ""success"": true,
                     ""hasError"": false,
                     ""validations"": [],
                     ""tipID"": 9435,
                     ""tip"": ""تريلر ولوو"",
                     ""systemID"": 141,
                     ""brandID"": 305,
                     ""brand"": ""ولوو"",
                     ""noeVasilehID"": 3,
                     ""zarfiat"": 2
                     }]
                    ";
            }

            private string GenerateUnSuccessResponse()
            {
                return @"[
                      
                     {
                        ""success"": false,
                     ""hasError"": true,
                     ""validations"": [],
                     ""tipID"": 9435,
                     ""tip"": ""تريلر ولوو"",
                     ""systemID"": 141,
                     ""brandID"": 305,
                     ""brand"": ""ولوو"",
                     ""noeVasilehID"": 3,
                     ""zarfiat"": 2
                     }]
                    ";
            }

            #endregion

        }
    }
}
