using ServiceBus.ApiGateway.Core.Business.Models;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using FluentAssertions;
using System.Net;

namespace MediatorTests.Resalat.Sejam
{
    public class GetTokenFlowTest : MediatorInitializer<Mediator.Sejam.GetToken.Mediator>
    {
        [Fact]
        public async Task With_Sejam_Ok_Response_Mediator_Should_Extract_Token_In_ExtraValue()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode = HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = @"{""data"": {""accessToken"": ""eyJhbGciOiJNRDUiLCJ0eXAiOiJKV1QifQ.eyJjZCI6IjIwMTgtMTEtMDRUMTA6NDY6NTguOTA4NDI4NCswMzozMCIsImsiOiI0YmFjYTAwOTZlNGQ0OWIzOTliZGY2YWFlZmRiMjRjMCIsInAiOnsicyI6MSwidSIMTd9fQ.nm_pBShPBUlDYnOsiUz_GA"", ""ttl"": ""02:20:00""}, ""meta"": null, ""error"": null}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var token = DispatcherMessage.GetExtraValue<string>("SejamToken");
            token.Should().NotBeNull();
        }

        [Fact]
        public async Task With_RequestTimeOut_Response_Mediator_Should_Return_InternalServerError()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = HttpStatusCode.RequestTimeout;
            
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode.Should().BeEquivalentTo(HttpStatusCode.InternalServerError);
        }

        [Fact]
        public async Task With_Other_Sejam_Rponses_Mediator_Should_Return_Sejam_OutPut_Without_Change()
        {
            DispatcherMessage.EndPointModel = new EndPointModel();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            DispatcherMessage.EndPointResponse = @"{""data"": null,""meta"": null,""error"": {""errorCode"": 4010,""customMessage"": ""incorrect username or password"",""exception"": null}}";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.StatusCode.Should().BeEquivalentTo(HttpStatusCode.Unauthorized);
        }
    }
}
