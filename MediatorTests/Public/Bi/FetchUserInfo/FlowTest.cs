using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Bi.FetchUserInfo
{
    public class FlowTest : MediatorInitializer<Mediator.In.Bi.FetchUserInfo.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel
            {
                EndPointUri = "test"
            };
        }

        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
             new object[] {@"{""NationalCode"":""""}"},
             new object[] {@"{""NationalCode"":""197a0696168""}"}
        };


        [Theory]
        [MemberData(nameof(invalidDatas))]
        public async Task Mediator_InvalidData_ThrowException(string input)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });

        }

        [Fact]
        public async Task Mediator_InvalidData_ReturnUnsuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalCode"":""197069""}");
            SystemSettings.RequestManagerOptions.MediatorOptions["FetchUserInfoReportKey"] = "test";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""Report"":[]}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1122", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""NationalCode"":""1970696168""}");
            SystemSettings.RequestManagerOptions.MediatorOptions["FetchUserInfoReportKey"] = "test";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{
  ""Report"": [
    {
      ""FIRST_NAME"": ""بهرام"",
      ""LAST_NAME"": ""مرادي"",
      ""BIRTH_CERTIFICATE_NUMBER"": ""476"",
      ""NATIONAL_CODE"": ""1970696168"",
      ""FATHER_NAME"": ""چراغعلي"",
      ""BIRTH_DATE"": ""1350/12/29"",
      ""SEX_NAME"": ""مرد"",
      ""MARRIAGE_NAME"": ""متأهل"",
      ""EDUCATION_NAME"": ""ديپلم"",
      ""PATRINS"": """",
      ""JOB_NAME"": """",
      ""TYPE_EMPLOYMENT"": """",
      ""SPOUSE_JOB"": """",
      ""INCOME"": ""0"",
      ""DURATION_EMPLOYMENT"": """",
      ""POSTAL_CODE"": """",
      ""STATE_NAME"": """",
      ""CITY_NAME"": """",
      ""ADDRESS"": """",
      ""PHONE_NO"": """",
      ""CELLPHONE_NO"": """",
      ""NECESSARY_PHONE"": """",
      ""EMAIL_ADDRESS"": """",
      ""JOB_PHONE"": """",
      ""PHONE_NUM_SPOUSE_JOB"": """"
    }
  ]
}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
