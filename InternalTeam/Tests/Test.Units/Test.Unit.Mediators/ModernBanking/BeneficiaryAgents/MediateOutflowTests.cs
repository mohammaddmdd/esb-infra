using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.BeneficiaryAgents.Builders;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.BeneficiaryAgents
{
    public class MediateOutflowTests : MediatorInitializer<Mediator.In.ModernBanking.BeneficiaryAgents.Mediator>
    {
        [Fact]
        public async Task Outflow_InvalidToken_AuthorizationError()
        {
            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            DispatcherMessage.EndPointResponse = "";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Contains("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Contains("1865", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.ToJobject().GetJsonPropValue("ErrorList"));
            Assert.Equal(HttpStatusCode.Unauthorized, DispatcherMessage.StatusCode); 
        }
        [Theory]
        [MemberData(nameof(ResponseSuccessModel.ValidModel), MemberType = typeof(ResponseSuccessModel))]
        public async Task MediateOutflow_ValidData_Success(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = inputTest.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = inputTest.RequestBody.ToJobject();
            var expected = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), expected.GetJsonPropValue("RsCode").ToInt());
            Assert.True(expected.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(expected.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetJsonPropValue("AgentNationalCodes"), actual.GetJsonPropValue("ResultData.AgentNationalCodes"));
            Assert.Equal(HttpStatusCode.OK,DispatcherMessage.StatusCode);   
        }


        [Fact]
        public async Task MediateOutflow_InValidData_Failed()
        {
            DispatcherMessage.EndPointResponse ="";
            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var expected = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(0, expected.GetJsonPropValue("RsCode").ToInt());
            Assert.False(expected.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(expected.GetJsonPropValue("ErrorList"));
        }
    }
}
