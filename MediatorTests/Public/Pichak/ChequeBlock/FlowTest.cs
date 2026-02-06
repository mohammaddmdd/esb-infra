using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.ChequeBlock
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.ChequeBlock.Mediator>
    {
        [Theory]
        [InlineData("", "10", "2000000337733337", "337733337", "13980912114500", "14000318")]
        [InlineData("8370980000000680", "", "2000000337733337", "337733337", "13980912114500", "14000318")]
        [InlineData("8370980000000680", "100", "2000000337733337", "337733337", "13980912114500", "14000318")]
        [InlineData("8370980000000680", "10", "", "337733337", "13980912114500", "14000318")]
        [InlineData("8370980000000680", "10", "2000000337733337000", "337733337", "13980912114500", "14000318")]
        [InlineData("8370980000000680", "10", "2000000337733337", "", "13980912114500", "14000318")]
        [InlineData("8370980000000680", "10", "2000000337733337", "337733337", "13980912114590", "14000318")]
        [InlineData("8370980000000680", "10", "2000000337733337", "337733337", "", "14000318")]
        [InlineData("8370980000000680", "10", "2000000337733337", "337733337", "13980912114500", "14000332")]
        [InlineData("8370980000000680", "10", "2000000337733337", "337733337", "13980912114500", "140003180")]

        public async Task Mediator_InvalidData(string sayadId, string reasonCode, string shahabId, string idCode, string requestDate, string letterDate)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                        ""SayadId"": ""{sayadId}"",
                                                                        ""ReasonCode"": ""{reasonCode}"",
                                                                        ""BlockerAgent"": {{
                                                                            ""ShahabId"": ""1000000337733337"",
                                                                            ""IdCode"": ""337733337"",
                                                                            ""IdType"": 1
                                                                        }},
                                                                        ""Blocker"": {{
                                                                            ""ShahabId"": ""{shahabId}"",
                                                                            ""IdCode"": ""{idCode}"",
                                                                            ""IdType"": 2
                                                                        }},
                                                                        ""RequestDate"": ""{requestDate}"",
                                                                        ""LetterNumber"": """",
                                                                        ""LetterDate"": ""{letterDate}""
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
                                                     ""errorCode"": ""ICH104"",
                                                     ""errorMessage"": ""Owner customer has bounced cheque""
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
