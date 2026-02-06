using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.PayInstallment.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.PayInstallment
{
    public class MediateOutflowTests : MediatorInitializer<Mediator.In.ModernBanking.PayInstallment.Mediator>
    {
        public MediateOutflowTests()
        {

        }

        [Fact]
        public async Task Outflow_InvalidToken_AuthorizationError()
        {
            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            DispatcherMessage.EndPointResponse = new { code = "Unauthorized", message = "Authorize Failed" }.ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Contains("1865", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
        }


        [Theory]
        [MemberData(nameof(ResposneModelSuccess.ValidModel), MemberType = typeof(ResposneModelSuccess))]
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
            Assert.Equal(expected.GetJsonPropValue("SourceDepositNumber"),actual.GetJsonPropValue("ResultData.SourceDepositNumber")); 
            Assert.Equal(expected.GetJsonPropValue("LoanNumber"),actual.GetJsonPropValue("ResultData.LoanNumber")); 
            Assert.Equal(expected.GetJsonPropValue("TransactionDate"),actual.GetJsonPropValue("ResultData.TransactionDate")); 
            Assert.Equal(expected.GetJsonPropValue("RequestId"),actual.GetJsonPropValue("ResultData.RequestId")); 
        }

        [Theory]
        [MemberData(nameof(ResposneModelSuccess.InvalidModel), MemberType = typeof(ResposneModelSuccess))]
        public async Task MediateOutflow_InValidData_Failed(InputTest inputTest)
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = inputTest.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError; 
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = inputTest.RequestBody.ToJobject();
            var expected = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), expected.GetJsonPropValue("RsCode").ToInt());
            Assert.False(expected.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(expected.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetJsonPropValue("message"), actual.GetJsonPropValue("Message"));
        }


    }
}
