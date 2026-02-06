using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Pod.GetPublicKey.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pod.GetPublicKey
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Pod.GetPublicKey.Mediator>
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

        public class OutflowTest : MediatorInitializer<Mediator.In.Pod.GetPublicKey.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessPodResponse();
                DispatcherMessage.MediatorNamespace = "Mediator.In.Pod.GetPublicKey";
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            #region
            private string GenerateSuccessPodResponse()
            {
                return @"{
    ""requestId"": ""8988"",
    ""message"": ""تعداد 2 کلید با موفقیت ایجاد شد. تعداد خطا: 0"",
    ""results"": [
        {
                    ""keyId"": ""5cb084091635604091"",
            ""expiryTime"": ""700"",
            ""identifier"": ""hhghgh"",
            ""algorithm"": ""rsa"",
            ""clientId"": ""17505416e5a5e4344a8ce865dedaba8ce"",
            ""user"": {
                        ""preferred_username"": ""DOTIN-ESB"",
                ""given_name"": ""مائده"",
                ""family_name"": ""شکوهی مجد"",
                ""id"": 17505416,
                ""picture"": ""https://core.pod.ir:443/nzh/image/?imageId=225668&width=900&height=675&hashCode=16c46c6c464-0.763628927705217""
            },
            ""publicKey"": ""<RSAKeyValue><Modulus>AI3ZAmcmgC8TQ+5tm3V4ZACNHpI2XrUHr0O/XfR2G/XukRyjvqTZJIwWSYgC4bF2cYUAUVdUC1g2cg0T5CA2L3W+lgDidlbfvE500h45PsBXHTk8UTuuCbzRWFSrN8/nYyOQU3ueAN/CRsEPQ4/6C71lb2dhxXguYYkagyH17Fzr</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>"",
            ""userIdentity"": ""09352242703"",
            ""keyFormat"": ""xml""
        },
        {
                    ""keyId"": ""dcaad0601635659254"",
            ""expiryTime"": ""700"",
            ""identifier"": ""hhghgh"",
            ""algorithm"": ""rsa"",
            ""clientId"": ""17505416e5a5e4344a8ce865dedaba8ce"",
            ""user"": {
                        ""preferred_username"": ""me.ghaderi"",
                ""id"": 14440652
            },
            ""publicKey"": ""<RSAKeyValue><Modulus>AMVJd69ZeWYTvX7LRwrtwU+Mr0zsDGKfHMrfhfVTOVK0mxJ6W5tPEfVhpW8CFOQMhyEqsyhzxP4mpXF1qVq6JAgF5hnnd1WNuUmxhwS3uXSA4IVTMpm5aZNyPNWdSYCTxn6qfe2MlJfJqIESB7celot1c0lblF+/wjK9gX+uMN0r</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>"",
            ""userIdentity"": ""09389875990"",
            ""keyFormat"": ""xml""
        }
    ],
    ""totalCount"": 2,
    ""errorCount"": 0
}";
            }
            #endregion
        }
    }
}
