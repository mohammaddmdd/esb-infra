//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using UnitTest.Infrastructure;
//using Xunit;

//namespace MediatorTests.Public.ModernBanking.BlockModernUserAccess
//{
//    public class FlowTest : MediatorInitializer<Mediator.ModernBanking.BlockModernUserAccess.Mediator>
//    {
//        [Fact]
//        public async Task Mediator_ValidData_Success()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"": ""295731"",
//                            ""Username"": ""295731"",
//                            ""AuthenticationMethod"": 1,
//                            ""Subsystem"": 1,
//                            ""Reason"": ""علت"", 
//                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.NoContent;
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            Assert.Contains("IsSuccess :true,", DispatcherMessage.EndPointResponse.Replace('"', ' '));
//        }

//        [Fact]
//        public async Task Mediator_InvalidData_Error400()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"": ""295731"",
//                            ""Username"": ""295731"",
//                            ""AuthenticationMethod"": 1,
//                            ""Subsystem"": 1,
//                            ""Reason"": ""علت"", 
//                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
//            DispatcherMessage.EndPointResponse = @"{""validations"":{""input.AuthenticationMethod"":[""مقدار '9' در لیست مقادیر قابل قبول برای 'Authentication Method' نمی باشد.""]},""code"":""VALIDATION_ERROR"",""message"":""The request is invalid.""}";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.Contains("IsSuccess:false,", DispatcherMessage.EndPointResponse.Replace("\"", ""));
//            Assert.Contains("RsCode:3", DispatcherMessage.EndPointResponse.Replace("\"", ""));
//        }

//        [Fact]
//        public async Task Mediator_InvalidData_Error401()
//        {
//            DispatcherMessage.MediatorNamespaces = new List<string>
//            {
//                "Mediator.ModernBanking.GetToken",
//                "Mediator.ModernBanking.BlockModernUserAccess"
//            };
//            DispatcherMessage.MediatorIndex = 1;

//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"": ""295731"",
//                            ""Username"": ""295731"",
//                            ""AuthenticationMethod"": 1,
//                            ""Subsystem"": 1,
//                            ""Reason"": ""علت"", 
//                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.Unauthorized;
//            DispatcherMessage.EndPointResponse = @"{""code"":""Unauthorized"",""message"":""Authorize Failed""}";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.True(DispatcherMessage.MediatorIndex == 0);
//        }

//        [Fact]
//        public async Task Mediator_InvalidData_Error500()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"": ""295731"",
//                            ""Username"": ""295731"",
//                            ""AuthenticationMethod"": 1,
//                            ""Subsystem"": 1,
//                            ""Reason"": ""علت"", 
//                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
//            DispatcherMessage.EndPointResponse = @"{""message"":""پیام سیستم بانکداری"",""code"":""0""}";
//            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            Assert.Contains("IsSuccess:false,", DispatcherMessage.EndPointResponse.Replace("\"", ""));
//            Assert.Contains("RsCode:20", DispatcherMessage.EndPointResponse.Replace("\"", ""));
//        }

//        [Fact]
//        public async Task Mediator_InvalidData_UnknownError()
//        {
//            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{""CustomerNumber"": ""295731"",
//                            ""Username"": ""295731"",
//                            ""AuthenticationMethod"": 1,
//                            ""Subsystem"": 1,
//                            ""Reason"": ""علت"", 
//                            ""TransactionId"":""C5163-Ed86dc07b063c4c9eb226fa1ee6c4438b-2678""}");
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadGateway;
//            DispatcherMessage.EndPointResponse = @"{""message"":""پیام سیستم بانکداری"",""code"":""0""}";

//            await Assert.ThrowsAsync<MediatorException>(async () =>
//            {
//                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            });



//        }

//    }
//}
