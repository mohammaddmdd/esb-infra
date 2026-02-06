using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pichak.IssuerInquiry
{
    public class FlowTest : MediatorInitializer<Mediator.Pichak.IssuerInquiry.Mediator>
    {

        [Theory]
        [InlineData("", "1000000058672724", "0058672724", 1)]
        [InlineData("8370980000000688000", "1000000058672724", "0058672724", 1)]
        [InlineData("8370980000000688", "", "0058672724", 1)]
        [InlineData("8370980000000688", "10000000586727240000", "0058672724", 1)]
        [InlineData("8370980000000688", "1000000058672724", "", 1)]
        //[InlineData("8370980000000688", "1000000058672724", "0058672724", 1)]
        public async Task Mediator_InvalidData(string sayadId, string shahabId, string idCode, int idType)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes($@"{{
                                                                ""SayadId"": ""{sayadId}"",
                                                                ""ShahabId"": ""{shahabId}"",
                                                                ""IdCode"": ""{idCode}"",
                                                                ""IdType"": {idType},
                                                            }}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_SuccessfulResponse()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                    ""sayadId"": ""5373990000274571"",
                                                    ""branchCode"": ""5702017"",
                                                    ""bankCode"": ""57"",
                                                    ""amount"": 100,
                                                    ""dueDate"": ""13990905"",
                                                    ""description"": ""توضیحات چک"",
                                                    ""serialNo"": ""0274571"",
                                                    ""seriesNo"": ""1"",
                                                    ""fromIban"": ""IR030570020102000101115001"",
                                                    ""reason"": null,
                                                    ""currency"": 1,
                                                    ""chequeStatus"": 1,
                                                    ""chequeType"": 1,
                                                    ""chequeMedia"": 1,
                                                    ""blockStatus"": 0,
                                                    ""guaranteeStatus"": 1,
                                                    ""locked"": 0,
                                                    ""receivers"": [
                                                        {
                                                            ""idCode"": ""2593440147"",
                                                            ""idType"": 1,
                                                            ""name"": ""سارا علي پور""
                                                        }
                                                    ]
                                                }";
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
            Assert.Contains("RsCode :2036", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_FailedResponse_PichackFailedValidationResponseModel()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.EndPointResponse = @"{
                                                    ""errorMessage"": {
                                                        ""sayadId"": ""Sayad code is not valid"",
                                                        ""shahabId"": ""shahab id is not valid""
                                                    },
                                                    ""errorCode"": ""SYS101""
                                                }";
            DispatcherMessage.ResponseHeaders.Add("requestTraceId", new[] { "45016217250788" });
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
