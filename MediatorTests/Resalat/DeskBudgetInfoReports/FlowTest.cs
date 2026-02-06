using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.DeskBudgetInfoReports
{
    public class FlowTest : MediatorInitializer<Mediator.In.Hamyari.DeskBudgetInfoReports.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel { EndPointUri = "http://10.100.8.106:12102/api/esbpanel/deskBudget/DeskBudgetInfoReports" };
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }

        public static IEnumerable<object[]> invalidDatas = new List<object[]>()
        {
            new object[] {@"{""PageNumber"":"""",""PageSize"":"""",""BankerCode"":""""}"},
            new object[] {@"{""PageNumber"":1,""PageSize"":10,""BankerCode"":""""}"},
            new object[] {@"{""PageNumber"":,""PageSize"":10,""BankerCode"":""300""}"},
            new object[] {@"{""PageNumber"":1,""PageSize"":,""BankerCode"":""300""}"},
            new object[] {@"{""PageNumber"":1,""PageSize"":10,""BankerCode"":""300"",""ExpireDateFrom"":""s""}"},
            new object[] {@"{""PageNumber"":1,""PageSize"":10,""BankerCode"":""300"",""ExpireDateTo"":""s""}"},
            new object[] {@"{""PageNumber"":1,""PageSize"":10,""BankerCode"":""300"",""CreationDateFrom"":""s""}"},
            new object[] {@"{""PageNumber"":1,""PageSize"":10,""BankerCode"":""300"",""CreationDateTo"":""s""}"},

        };

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PageNumber"":1,""PageSize"":10,""BankerCode"":""300""} ");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"[
  {
    ""deskBudgetId"": 40597,
    ""deskCode"": ""300"",
    ""loanType"": {
                ""status"": 0,
      ""name"": ""قرض الحسنه عادی"",
      ""code"": ""110""
    },
    ""amount"": ""20000"",
    ""expireDateTime"": ""1409/09/09 - 17:17:17"",
    ""sumOfConsumedInLoan"": ""0"",
    ""restDeskBudgetAmount"": ""20000"",
    ""createdDateTime"": ""1400/05/31"",
    ""description"": ""اختیارات تست سرویس"",
    ""rowVersion"": 596163
  }
]";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        
        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""PageNumber"":0,""PageSize"":10,""BankerCode"":""300""} ");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"
  {""modelStateErrors"":{""PageNumber"":[""وارد کردن 'شماره صفحه' ضروری است."",""'شماره صفحه' باید بزرگتر یا مساوی '1' باشد.""]},""errorCode"":5,""message"":""لطفا اطلاعات درخواست را به صورت صحیح و کامل وارد کنید.""}";
            DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("لطفا اطلاعات درخواست را به صورت صحیح و کامل وارد کنید", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        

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
    }
}
