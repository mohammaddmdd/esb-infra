using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Bi.GetPersonnelInfo.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Bi.GetPersonnelInfo
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Bi.GetPersonnelInfo.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Bi.GetPersonnelInfo.Mediator>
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
      ""EMPLOYEE_NAME"": ""آئین نوذری"",
      ""PERSONNEL_CODE"": ""6821"",
      ""NATIONAL_CODE"": """",
      ""BIRTH_DATE"": ""1372/06/23"",
      ""SEX_NAME"": ""زن"",
      ""MARRIAGE_NAME"": ""مجرد"",
      ""WORKING_STATUS_NAME"": ""کارآموز(شاغل موقت)"",
      ""JOB_NAME"": ""کارآموز"",
      ""ADDRESS"": """",
      ""CELLPHONE_NUMBER"": ""09132087257"",
      ""DEPARTMENT_CODE"": ""1306"",
      ""STATE_NAME"": ""اصفهان"",
      ""CITY_NAME"": ""اصفهان"",
      ""SUPERVISOR_NAME"": ""منطقه مركز كشور"",
      ""DEPARTMENT_NAME"": ""بزرگمهر اصفهان""
    }
  ]
}";
            }

            private string GenerateUnSuccessBiResponse()
            {
                return @"{ ""Report"": [] }";
            }
            #endregion
        }
    }
}
