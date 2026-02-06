using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.ChequeRevoke
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.ChequeRevoke.Mediator>
    {
        [Theory]
        [InlineData("", "2000000337733337", "337733337", "13980912114500")]
        [InlineData("8370980000000686", "", "337733337", "13980912114500")]
        [InlineData("8370980000000686", "2000000337733337", "", "13980912114500")]
        [InlineData("8370980000000686", "2000000337733337", "337733337", "")]
        [InlineData("8370980000000686000", "2000000337733337", "337733337", "13980912114500")]
        [InlineData("8370980000000686", "2000000337733337000", "337733337", "13980912114500")]
        [InlineData("8370980000000686", "2000000337733337", "337733337", "139809121145000")]
        [InlineData("8370980000000686", "2000000337733337", "337733337", "13980912114580")]
        [InlineData("8370980000000686", "2000000337733337", "337733337", "13980912")]
        public async Task Mediator_InvalidData(string sayadId, string shahabId, string idCode, string revokeDate)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                        ""SayadId"": ""{sayadId}"",
                                                                        ""RevokerAgent"": {{
                                                                            ""ShahabId"": ""1000000337733337"",
                                                                            ""IdCode"": ""337733337"",
                                                                            ""IdType"": 1
                                                                        }},
                                                                        ""Revoker"": {{
                                                                            ""ShahabId"": ""{shahabId}"",
                                                                            ""IdCode"": ""{idCode}"",
                                                                            ""IdType"": 2
                                                                        }},
                                                                        ""RevokeDate"": ""{revokeDate}""
                                                                    }}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }


        [Fact]
        public async Task Mediator_HttpStatusNoContent_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = string.Empty;
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.NoContent;
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_FailedResponse_PichackFailedResponseModel()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                     ""errorCode"": ""RC103"",
                                                     ""errorMessage"": ""cheque revoking status is not valid""
                                                    }";
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_FailedResponse_PichackFailedValidationResponseModel()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                        ""errorCode"": ""SYS101"",
                                                        ""errorMessage"": {
                                                                    ""revoker.idType"": ""must not be empty"",
                                                                    ""Revoker.shahabId"": ""shahab id is not valid""
                                                        }
                                                   }";
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}