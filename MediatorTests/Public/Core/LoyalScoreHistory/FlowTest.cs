using Mediator.In.Core.LoyalScoreHistory.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.LoyalScoreHistory
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.LoyalScoreHistory.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.LoyalScoreHistory.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenGenerateUnSuccessCoreResponse()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"{
""StatusCode"":200,
""StatusMessage"":""عملیات با موفقیت انجام شد"",
""Result"":
[
{ ""CustomerNumber"":""283273"",
""Date"":""2016-06-21T00:00:00"",
""Period"":""1395/04"",
""Score"":1.0806,
""Description"":""حجم تراکنش ماهانه حسابهای کارت"",
""ScoreType"":""+"",
""TotalCount"":16
},
{
 ""CustomerNumber"":""283273"",
""Date"":""2016-06-21T00:00:00"",
""Period"":""1395/04"",
""Score"":1.0806,
""Description"":""مبلغ تراکنش‌های بانکداری مجازی"",
""ScoreType"":""+"",
""TotalCount"":16
},
{
 ""CustomerNumber"":""283273"",
""Date"":""2016-06-21T00:00:00"",
""Period"":""1395/04"",
""Score"":27.0138,
""Description"":""میانگین موجودی ماهیانه"",
""ScoreType"":""+"",
""TotalCount"":16
},
{
 ""CustomerNumber"":""283273"",
""Date"":""2016-06-21T00:00:00"",
""Period"":""1395/04"",""Score"":31.0000,
""Description"":""سابقه ارتباط با بانک"",
""ScoreType"":""+"",
""TotalCount"":16
},
{
""CustomerNumber"":""283273"",
""Date"":""2016-05-21T00:00:00"",
""Period"":""1395/03"",
""Score"":1.2463,
""Description"":""حجم تراکنش ماهانه حسابهای کارت"",
""ScoreType"":""+"",
""TotalCount"":16
},
{
 ""CustomerNumber"":""283273"",
""Date"":""2016-05-21T00:00:00"",
""Period"":""1395/03"",
""Score"":1.2463,
""Description"":""مبلغ تراکنش‌های بانکداری مجازی"",
""ScoreType"":""+"",
""TotalCount"":16
},
{
""CustomerNumber"":""283273"",
""Date"":""2016-05-21T00:00:00"",
""Period"":""1395/03"",
""Score"":31.0000,
""Description"":""سابقه ارتباط با بانک"",
""ScoreType"":""+"",
""TotalCount"":16
},
{
 ""CustomerNumber"":""283273"",
""Date"":""2016-05-21T00:00:00"",
""Period"":""1395/03"",
""Score"":31.1580,
""Description"":""میانگین موجودی ماهیانه"",
""ScoreType"":""+"",
""TotalCount"":16
}, 
{
 ""CustomerNumber"":""283273"",
""Date"":""2016-04-20T00:00:00"",
""Period"":""1395/02"",
""Score"":1.6515,
""Description"":""حجم تراکنش ماهانه حسابهای کارت"",
""ScoreType"":""+"",
""TotalCount"":16
}, 
{
 ""CustomerNumber"":""283273"",
""Date"":""2016-04-20T00:00:00"",
""Period"":""1395/02"",
""Score"":1.6515,
""Description"":""مبلغ تراکنش‌های بانکداری مجازی"",
""ScoreType"":""+"",
""TotalCount"":16
}],
""Errors"":null}";
   }
        private static string GenerateUnSuccessCoreResponse()
        {
            return @"{
            ""StatusCode"":500,
            ""StatusMessage"":""رخداد خطا در سرور"",
            ""Result"":null,
            ""Errors"":[""خطایی در حین پردازش درخواست رخ داده است""]
        }";
        }
    }
}
