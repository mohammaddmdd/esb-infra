using Mediator.In.ModernBanking.InquiryBrokerDepositNumber.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.InquiryBrokerDepositNumber
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.ModernBanking.InquiryBrokerDepositNumber.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.ModernBanking.InquiryBrokerDepositNumber.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnRsCode1()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenBrokerIdDoesNotFound_ReturnRsCode3831()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenCode4005();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(3831, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenBrokerIdDoesNotFound_ReturnRsCode3832()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenCode4009();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(3832, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenBrokerIdDoesNotFound_ReturnRsCode1651()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenCode4000();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenBrokerIdDoesNotFound_ReturnRsCode1650()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenCode5();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1650, result.RsCode);
            }
            #region
            private string GenerateSuccessResponse()
            {
                return @"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
    <soap:Body>
        <GetBrokerAssignmentWithoutAuthenticationResponse xmlns=""http://tempuri.org/"">
            <GetBrokerAssignmentWithoutAuthenticationResult>{""IsSuccess"":true,""Message"":"""",""Data"":{""DepositNumber"":""1700.311.127502.1"",""State"":2,""BrokerId"":10004},""MessageCode"":0,""ErrorCode"":0}</GetBrokerAssignmentWithoutAuthenticationResult>
        </GetBrokerAssignmentWithoutAuthenticationResponse>
    </soap:Body>
</soap:Envelope>";
            }
            private string GenerateUnSuccessResponseWhenCode4005()
            {
                return @"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
    <soap:Body>
        <GetBrokerAssignmentWithoutAuthenticationResponse xmlns=""http://tempuri.org/"">
            <GetBrokerAssignmentWithoutAuthenticationResult>{""IsSuccess"":false,""Message"":""کارگزاری مورد نظر یافت نشد!"",""Data"":null,""MessageCode"":4005,""ErrorCode"":4005}</GetBrokerAssignmentWithoutAuthenticationResult>
        </GetBrokerAssignmentWithoutAuthenticationResponse>
    </soap:Body>
</soap:Envelope>";
            }
            private string GenerateUnSuccessResponseWhenCode4009()
            {
                return @"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
    <soap:Body>
        <GetBrokerAssignmentWithoutAuthenticationResponse xmlns=""http://tempuri.org/"">
            <GetBrokerAssignmentWithoutAuthenticationResult>{""IsSuccess"":false,""Message"":""برای سپرده و کارگزاری موردنظر بیش از یک مجوز یافت شد"",""Data"":null,""MessageCode"":4009,""ErrorCode"":4009}</GetBrokerAssignmentWithoutAuthenticationResult>
        </GetBrokerAssignmentWithoutAuthenticationResponse>
    </soap:Body>
</soap:Envelope>";
            }
            private string GenerateUnSuccessResponseWhenCode4000()
            {
                return @"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
    <soap:Body>
        <GetBrokerAssignmentWithoutAuthenticationResponse xmlns=""http://tempuri.org/"">
            <GetBrokerAssignmentWithoutAuthenticationResult>{""IsSuccess"":false,""Message"":""به علت بروز مشکل عملیات شما انجام نشد"",""Data"":null,""MessageCode"":4000,""ErrorCode"":4000}</GetBrokerAssignmentWithoutAuthenticationResult>
        </GetBrokerAssignmentWithoutAuthenticationResponse>
    </soap:Body>
</soap:Envelope>";
            }
            private string GenerateUnSuccessResponseWhenCode5()
            {
                return @"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
    <soap:Body>
        <GetBrokerAssignmentWithoutAuthenticationResponse xmlns=""http://tempuri.org/"">
            <GetBrokerAssignmentWithoutAuthenticationResult>{""IsSuccess"":false,""Message"":""به علت بروز مشکل عملیات شما انجام نشد"",""Data"":null,""MessageCode"":5,""ErrorCode"":5}</GetBrokerAssignmentWithoutAuthenticationResult>
        </GetBrokerAssignmentWithoutAuthenticationResponse>
    </soap:Body>
</soap:Envelope>";
            }
            #endregion
        }
    }
}