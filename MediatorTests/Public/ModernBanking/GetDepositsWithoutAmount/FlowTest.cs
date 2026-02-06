using Mediator.In.ModernBanking.GetDepositsWithoutAmount.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetDepositsWithoutAmount
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetDepositsWithoutAmount.Mediator>
        {
            

            [Fact]
            public async Task Mediator_InvalidToken_ESBThrowException()
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }

        }

        public class OutflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetDepositsWithoutAmount.Mediator>
        {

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
            public async Task Mediator_WhenTokenIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = System.Net.HttpStatusCode.Unauthorized;  
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1865, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenInternalServerErrorRaised_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessResponse()
            {
    return @"[{
    ""isSatchel"": false,
    ""isIdle"": false,
    ""isUnclaimed"": false,
    ""isSatchelActive"": false,
    ""shebaNumber"": ""IR310570000115100010220601"",
    ""depositNumber"": ""2601.311.127502.1"",
    ""branchName"": ""بلوار دريا"",
    ""mainWithdrawTool"": 63,
    ""customersRelation"": [
      {
                    ""customerName"": null,
        ""customerNumber"": ""2599"",
        ""relationTitle"": ""صاحب سپرده و امضا"",
        ""relation"": 3
      }
    ],
    ""haveWithdrawAccess"": true,
    ""userHaveWithdrawAccess"": true,
    ""kind"": 5,
    ""depositName"": ""2222سپرده جاري -خانم مينو عبدراسخي"",
    ""withdrawPossibility"": true,
    ""isOuterDeposit"": false,
    ""depositType"": {
                    ""number"": ""100"",
      ""title"": ""پس انداز جاري حقيقي-"",
      ""depositTypeKind"": 5,
      ""withdrawRight"": true,
      ""depositRight"": true
    },
    ""depositOpeningDate"": ""1391/08/01"",
    ""depositOpeningDateObject"": ""2012-10-22T00:00:00"",
    ""depositExpireDate"": """",
    ""depositExpireDateObject"": ""0001-01-01T00:00:00"",
    ""depositInterestDay"": ""222"",
    ""depositInterestRate"": 200000,
    ""depositSupporterList"": [],
    ""branchCode"": ""325"",
    ""serialNumber"": ""1"",
    ""mainCustomerNumber"": ""2599"",
    ""depositIsReal"": false,
    ""depositInterestNumber"": """"
  },
  {
    ""isSatchel"": false,
    ""isIdle"": false,
    ""isUnclaimed"": false,
    ""isSatchelActive"": false,
    ""shebaNumber"": ""IR310570000115100010220601"",
    ""depositNumber"": ""1.10.2020.15"",
    ""branchName"": ""بلوار دريا"",
    ""mainWithdrawTool"": 12,
    ""customersRelation"": [
      {
        ""customerName"": null,
        ""customerNumber"": ""2599"",
        ""relationTitle"": ""صاحب سپرده و امضا"",
        ""relation"": 3
      }
    ],
    ""haveWithdrawAccess"": true,
    ""userHaveWithdrawAccess"": true,
    ""kind"": 1,
    ""depositName"": ""سپرده قرض الحسنه پس انداز ارزي-مينو عبدراسخي"",
    ""withdrawPossibility"": true,
    ""isOuterDeposit"": false,
    ""depositType"": {
      ""number"": ""7150"",
      ""title"": ""سپرده قرض الحسنه پس انداز ارزي -اشخاص حقيقي"",
      ""depositTypeKind"": 1,
      ""withdrawRight"": true,
      ""depositRight"": true
    },
    ""depositOpeningDate"": ""1393/02/29"",
    ""depositOpeningDateObject"": ""2014-05-19T00:00:00"",
    ""depositExpireDate"": """",
    ""depositExpireDateObject"": ""0001-01-01T00:00:00"",
    ""depositInterestDay"": """",
    ""depositInterestRate"": 0,
    ""depositSupporterList"": [],
    ""branchCode"": ""325"",
    ""serialNumber"": ""1"",
    ""mainCustomerNumber"": ""2599"",
    ""depositIsReal"": true,
    ""depositInterestNumber"": """"
  }]";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"{
  ""code"": ""Unauthorized"",
  ""message"": ""Authorize Failed""
}";
            }
            #endregion
        }
    }
}
