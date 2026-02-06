using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Shaparak.Shahkar
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Shaparak.Shahkar.Mediator>
    {
        [Fact]
        public async Task Mediator_SuccessResponse()
        {
            DispatcherMessage.EndPointResponse = $@"{{
                        ""response"": 200,
                        ""requestId"": ""054020200514163946112629"",
                        ""id"": null,
                        ""result"": ""OK."",
                        ""comment"": ""درخواست با موفقیت ثبت شد""
                    }}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("result: OK", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.Contains("response: 200", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ShahkarResponse"));
        }

        [Fact]
        public async Task Mediator_UnsuccessResponse()
        {
            DispatcherMessage.EndPointResponse = $@"{{
                        ""response"": 311,
                        ""requestId"": ""054020200514163804620824"",
                        ""id"": null,
                        ""result"": ""InvalidField:identificationNo;"",
                        ""comment"": ""مقدار نامعتبر""
                     }}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("result: InvalidField", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.Contains("response: 311", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ShahkarResponse"));
        }
    }
}
