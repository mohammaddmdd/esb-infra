using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Resalat.EditAmountDeskBudget
{
    public class FlowTest : MediatorInitializer<Mediator.In.Hamyari.EditAmountDeskBudget.Mediator>
    {
        public FlowTest()
        {
            DispatcherMessage.EndPointModel = new EndPointModel { EndPointUri = "http://10.100.8.106:12102/api/esbpanel/deposit/deskBudget" };
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
        }
        public static IEnumerable<object[]> invalidData = new List<object[]>()
        {
          new object[] { @"{
                                ""ExpireDate"": """",
                                ""ExpireTime"": ""12:34:56"",
                                ""Description"": ""تست ویرایش اختیارات"",
                                ""DeskBudgetId"": ""40596"",
                                ""rowVersion"": ""596504"",
                                ""Amount"": 32000,
                                ""BankerCode"":""300""
                            }"}, new object[] { @"{
                                ""ExpireDate"": ""1409/11/11"",
                                ""ExpireTime"": """",
                                ""Description"": ""تست ویرایش اختیارات"",
                                ""DeskBudgetId"": ""40596"",
                                ""rowVersion"": ""596504"",
                                ""Amount"": 32000,
                                ""BankerCode"":""300""
                            }"}, new object[] { @"{
                                ""ExpireDate"": ""1409/11/11"",
                                ""ExpireTime"": ""12:34:56"",
                                ""Description"": ""تست ویرایش اختیارات"",
                                ""DeskBudgetId"": """",
                                ""rowVersion"": ""596504"",
                                ""Amount"": 32000,
                                ""BankerCode"":""300""
                            }"}, new object[] { @"{
                                ""ExpireDate"": ""1409/11/11"",
                                ""ExpireTime"": ""12:34:56"",
                                ""Description"": ""تست ویرایش اختیارات"",
                                ""DeskBudgetId"": ""40596"",
                                ""rowVersion"": """",
                                ""Amount"": 32000,
                                ""BankerCode"":""300""
                            }"}, new object[] { @"{
                                ""ExpireDate"": ""1409/11/11"",
                                ""ExpireTime"": ""12:34:56"",
                                ""Description"": ""تست ویرایش اختیارات"",
                                ""DeskBudgetId"": ""40596"",
                                ""rowVersion"": ""596504"",
                                ""Amount"": ,
                                ""BankerCode"":""300""
                            }"}, new object[] { @"{
                                ""ExpireDate"": ""1409/11/11"",
                                ""ExpireTime"": ""12:34:56"",
                                ""Description"": ""تست ویرایش اختیارات"",
                                ""DeskBudgetId"": ""40596"",
                                ""rowVersion"": ""596504"",
                                ""Amount"": 32000,
                                ""BankerCode"":""""
                            }"}, new object[] { @"{
                                ""ExpireDate"": ""149/1/1"",
                                ""ExpireTime"": ""12:34:56"",
                                ""Description"": ""تست ویرایش اختیارات"",
                                ""DeskBudgetId"": ""40596"",
                                ""rowVersion"": ""596504"",
                                ""Amount"": 32000,
                                ""BankerCode"":""""
                            }"}, new object[] { @"{
                                ""ExpireDate"": ""1409/11/11"",
                                ""ExpireTime"": ""12456"",
                                ""Description"": ""تست ویرایش اختیارات"",
                                ""DeskBudgetId"": ""40596"",
                                ""rowVersion"": ""596504"",
                                ""Amount"": 32000,
                                ""BankerCode"":""""
                            }"},
        };
        [Theory]
        [MemberData(nameof(invalidData))]
        public async Task Mediator_WithInvalidRequest_ThrowExceptionInFlow(string input)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_WithValidDataRequest_ReturnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'ExpireDate': '1409/11/11',
                'ExpireTime': '00:11:11',
                'Description': 'تست ویرایش اختیارات',
                'DeskBudgetId': '40596',
                'Amount': '32000',
                'RowVersion': '596161',
                'BankerCode': '300'
            }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = HttpStatusCode.OK;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]

        public async Task Mediator_WithBadRequest_ReturnUnSuccessfulResult()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'ExpireDate': '1409/11/11',
                'ExpireTime': '00:11:11',
                'Description': 'تست ویرایش اختیارات',
                'DeskBudgetId': '40596',
                'Amount': '32000',
                'RowVersion': '596161',
                'BankerCode': '300'
            }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            DispatcherMessage.EndPointResponse = "{\"modelStateErrors\": {\"ExpireDate\": [\"وارد کردن 'تاریخ انقضا' ضروری است.\",\"'تاریخ انقضا' نامعتبر است.\"]},\"errorCode\": 5,\"message\": \"لطفا اطلاعات درخواست را به صورت صحیح و کامل وارد کنید.\"}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_Unauthorized_RsCode1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                'ExpireDate': '1409/11/11',
                'ExpireTime': '00:11:11',
                'Description': 'تست ویرایش اختیارات',
                'DeskBudgetId': '40596',
                'Amount': '32000',
                'RowVersion': '596161',
                'BankerCode': '300'
            }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.Unauthorized;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
