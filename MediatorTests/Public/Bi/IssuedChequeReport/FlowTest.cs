using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Bi.IssuedChequeReport.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Bi.IssuedChequeReport
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Bi.IssuedChequeReport.Mediator>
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
        public class OutflowTest : MediatorInitializer<Mediator.In.Bi.IssuedChequeReport.Mediator>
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
                return @"{""Report"": [
                                           {
                                             ""CHEQUENUMBER"": ""50/137"",
                                             ""SAYADSERIALNUMBER"": """",
                                             ""CHEQUEAMOUNT"": ""0"",
                                             ""CHEQUEDATE"": ""1380/11/06"",
                                             ""CURRENCYNAME"": """",
                                             ""OWNERBANKNAME"": ""پاسارگاد"",
                                             ""OWNERBRANCHNAME"": ""ميدان سعادت آباد"",
                                             ""OWNERBRANCHCODE"": ""203"",
                                             ""ACQUIREBANKNAME"": """",
                                             ""ACQUIREBRANCHNAME"": """",
                                             ""ACQUIREBRANCHCODE"": """",
                                             ""CHEQUESTATE"": ""قابل استفاده"",
                                             ""CHEQUEDEPOSITDATE"": """",
                                             ""OWNERDEPOSITNUMBER"": ""203.60.100.1""
                                           },
                                           {
                                             ""CHEQUENUMBER"": ""50/142"",
                                             ""SAYADSERIALNUMBER"": """",
                                             ""CHEQUEAMOUNT"": ""0"",
                                             ""CHEQUEDATE"": ""1380/11/06"",
                                             ""CURRENCYNAME"": """",
                                             ""OWNERBANKNAME"": ""پاسارگاد"",
                                             ""OWNERBRANCHNAME"": ""ميدان سعادت آباد"",
                                             ""OWNERBRANCHCODE"": ""203"",
                                             ""ACQUIREBANKNAME"": """",
                                             ""ACQUIREBRANCHNAME"": """",
                                             ""ACQUIREBRANCHCODE"": """",
                                             ""CHEQUESTATE"": ""قابل استفاده"",
                                             ""CHEQUEDEPOSITDATE"": """",
                                             ""OWNERDEPOSITNUMBER"": ""203.60.100.1""
                                           }
                                         ]}";
            }
            private string GenerateUnSuccessBiResponse()
            {
                return @"{ ""Report"": [] }";
            }
            #endregion
        }
    }
}