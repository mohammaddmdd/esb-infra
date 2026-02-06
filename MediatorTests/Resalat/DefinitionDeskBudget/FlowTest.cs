using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.DefinitionDeskBudget
{
    public class FlowTest : MediatorInitializer<Mediator.In.Hamyari.DefinitionDeskBudget.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }

        public static IEnumerable<object[]> invalidData = new List<object[]>()
        {
            new object[] { @"{
    ""ExpireDate"": """",
    ""ExpireTime"": ""12:34:56"",
    ""Description"": ""اختیارات تست سرویس"",
    ""DeskCode"": ""300"",
    ""LoanTypeCode"": ""110"",
    ""Amount"": 20000,
    ""BankerCode"":""1""
}"},
            new object[] { @"{
    ""ExpireDate"": ""1409/09/09"",
    ""ExpireTime"": """",
    ""Description"": ""اختیارات تست سرویس"",
    ""DeskCode"": ""300"",
    ""LoanTypeCode"": ""110"",
    ""Amount"": 20000,
    ""BankerCode"":""1""
}"},
            new object[] { @"{
    ""ExpireDate"": ""1409/09/09"",
    ""ExpireTime"": ""12:34:56"",
    ""Description"": ""اختیارات تست سرویس"",
    ""DeskCode"": """",
    ""LoanTypeCode"": ""110"",
    ""Amount"": 20000,
    ""BankerCode"":""1""
}"},
            new object[] { @"{
    ""ExpireDate"": ""1409/09/09"",
    ""ExpireTime"": ""12:34:56"",
    ""Description"": ""اختیارات تست سرویس"",
    ""DeskCode"": ""300"",
    ""LoanTypeCode"": """",
    ""Amount"": 20000,
    ""BankerCode"":""1""
}"},
            new object[] { @"{
    ""ExpireDate"": ""1409/09/09"",
    ""ExpireTime"": ""12:34:56"",
    ""Description"": ""اختیارات تست سرویس"",
    ""DeskCode"": ""300"",
    ""LoanTypeCode"": ""110"",
    ""Amount"": ,
    ""BankerCode"":""1""
}"},
            new object[] { @"{
    ""ExpireDate"": ""1409/09/09"",
    ""ExpireTime"": ""12:34:56"",
    ""Description"": ""اختیارات تست سرویس"",
    ""DeskCode"": ""300"",
    ""LoanTypeCode"": ""110"",
    ""Amount"": 20000,
    ""BankerCode"":""""
}"}
        };

        [Fact]
        public async Task Mediator_ValidData_RsCode1()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""ExpireDate"": ""1409/09/09"",
    ""ExpireTime"": ""12:34:56"",
    ""Description"": ""اختیارات تست سرویس"",
    ""DeskCode"": ""300"",
    ""LoanTypeCode"": ""110"",
    ""Amount"": 20000,
    ""BankerCode"":""1""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = "{\"id\": 40599,\"rowVersion\": 596193}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_BadRequest_RsCode1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""ExpireDate"": ""1409/09/09"",
    ""ExpireTime"": ""12:34:56"",
    ""Description"": ""اختیارات تست سرویس"",
    ""DeskCode"": ""300"",
    ""LoanTypeCode"": ""110"",
    ""Amount"": 20000,
    ""BankerCode"":""1""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            DispatcherMessage.EndPointResponse = "{\"modelStateErrors\": {\"ExpireDate\": [\"وارد کردن 'تاریخ انقضا' ضروری است.\",\"'تاریخ انقضا' نامعتبر است.\"]},\"errorCode\": 5,\"message\": \"لطفا اطلاعات درخواست را به صورت صحیح و کامل وارد کنید.\"}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_Unauthorized_RsCode1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
    ""ExpireDate"": ""1409/09/09"",
    ""ExpireTime"": ""12:34:56"",
    ""Description"": ""اختیارات تست سرویس"",
    ""DeskCode"": ""300"",
    ""LoanTypeCode"": ""110"",
    ""Amount"": 20000,
    ""BankerCode"":""3000""
}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.Unauthorized;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Theory]
        [MemberData(nameof(invalidData))]
        public async Task Mediator_InvalidRequest_ThrowExceptionInFlow(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
