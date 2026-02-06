using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.UnBlockModernUserAccess
{
    public class FlowTest : MediatorInitializer<Mediator.ModernBanking.UnBlockModernUserAccess.Mediator>
    {
        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{""CustomerNumber"": ""295731"",
                            ""Username"": ""295731"",
                            ""AuthenticationMethod"": ""StaticPassword"",
                            ""Subsystem"": ""InternetBank"",
                            ""Reason"": ""علت"", 
                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.NoContent;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("IsSuccess :true,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }


        [Fact]
        public async Task Mediator_LoanSettlement_IfAuthenticationMethodIsInvalid1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{""CustomerNumber"": ""295731"",
                            ""Username"": ""295731"",
                            ""AuthenticationMethod"": ""StaticPassword1"",
                            ""Subsystem"": ""InternetBank"",
                            ""Reason"": ""علت"", 
                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_LoanSettlement_IfCustomerNumberIsEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{""CustomerNumber"": """",
                            ""Username"": ""295731"",
                            ""AuthenticationMethod"": ""StaticPassword"",
                            ""Subsystem"": ""InternetBank"",
                            ""Reason"": ""علت"", 
                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }

        [Fact]
        public async Task Mediator_LoanSettlement_IfUserNameIsEmpty1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{""CustomerNumber"": ""295731"",
                            ""Username"": """",
                            ""AuthenticationMethod"": ""StaticPassword1"",
                            ""Subsystem"": ""InternetBank"",
                            ""Reason"": ""علت"", 
                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });
        }
        [Fact]
        public async Task Mediator_LoanSettlement_IfSubsystemIsInvalid1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{""CustomerNumber"": ""295731"",
                            ""Username"": ""295731"",
                            ""AuthenticationMethod"": ""StaticPassword1"",
                            ""Subsystem"": ""InternetBank1"",
                            ""Reason"": ""علت"", 
                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }

        [Fact]
        public async Task Mediator_LoanSettlement_IfTransactionIdIsInvalid1038()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{""CustomerNumber"": ""295731"",
                            ""Username"": ""295731"",
                            ""AuthenticationMethod"": ""StaticPassword"",
                            ""Subsystem"": ""InternetBank"",
                            ""Reason"": ""علت"", 
                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2677""}");

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }


        [Fact]
        public async Task Mediator_InvalidData_ErrorUnauthorized()
        {
            DispatcherMessage.MediatorNamespaces = new List<string>
            {
                "Mediator.ModernBanking.GetToken",
                "Mediator.ModernBanking.UnBlockModernUserAccess"
            };
            DispatcherMessage.MediatorIndex = 1;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"": ""295731"",
                            ""Username"": ""295731"",
                            ""AuthenticationMethod"": ""StaticPassword"",
                            ""Subsystem"": ""InternetBank"",
                            ""Reason"": ""علت"", 
                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.Unauthorized;
            DispatcherMessage.EndPointResponse = @"{""code"":""Unauthorized"",""message"":""Authorize Failed""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.True(DispatcherMessage.MediatorIndex == 0);
        }

        [Fact]
        public async Task Mediator_InvalidData_ErrorInternalServerError()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"": ""295731"",
                            ""Username"": ""295731"",
                            ""AuthenticationMethod"": ""StaticPassword"",
                            ""Subsystem"": ""InternetBank"",
                            ""Reason"": ""علت"", 
                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
            DispatcherMessage.EndPointResponse = @"{""message"":""پیام سیستم بانکداری"",""code"":""0""}";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("IsSuccess:false,", DispatcherMessage.EndPointResponse.Replace("\"", ""));
            Assert.Contains("RsCode:20", DispatcherMessage.EndPointResponse.Replace("\"", ""));
        }

    }
}
