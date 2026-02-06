using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetToken
{
    public class FlowTest : MediatorInitializer<Mediator.ModernBanking.GetToken.Mediator>
    {
        [Fact]
        public async Task  Mediator_ValidData_Success()
        {
           await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""access_token"": ""1919446db5cd7606ee6c6cd16c086770"",""expires_in"": 3600,""token_type"": ""Bearer""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("Bearer 1919446db5cd7606ee6c6cd16c086770", DispatcherMessage.EndPointResponse);
        }

        [Fact]
        public async Task Mediator_InvalidData_Unsuccess()
        {
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""validations"": {""input.AuthenticationMethod"" : [""مقدار 100 در لیست مقادیر Authentication Method نمی باشد.""]
		                                                }, ""code"" : ""Validation_erorr"", ""message"": ""the request is invalid""}";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("Authentication Method", DispatcherMessage.EndPointResponse.Replace('"', ' '));

        }

        [Fact]
        public async Task Mediator_InvalidData_UnsuccessWithErrorField()
        {
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""error"":""invalid_client""}";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("invalid_client", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task Mediator_InvalidData_UnsuccessInternalServerError()
        {
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.EndPointResponse = @"{""message"":""پیام سیستم بانکداری""}";
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :0", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("بانکداری", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

    }
}
