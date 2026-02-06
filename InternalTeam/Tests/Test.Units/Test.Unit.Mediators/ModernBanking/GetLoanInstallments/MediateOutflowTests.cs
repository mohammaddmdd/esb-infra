using Mediator.In.ModernBanking.GetLoanInstallments.Models;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetLoanInstallments
{
    public class MediateOutflowTests : MediatorInitializer<Mediator.In.ModernBanking.GetLoanInstallments.Mediator>
    {
        public MediateOutflowTests()
        {

        }

        [Fact]
        public async Task Outflow_InvalidToken_AuthorizationError()
        {
            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            DispatcherMessage.EndPointResponse = "Unauthorized";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Contains("1865", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
        }


        [Theory]
        [MemberData(nameof(Builders.ResponseModelBuilder.ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(Builders.ResponseModelBuilder.ResponseModelBuilderFailed))]
        public async Task Outflow_InvalidData_Failed(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;
            DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(HttpStatusCode.OK, DispatcherMessage.StatusCode);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            Assert.Equal(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("InstallmentsCount"), inputTest.RequestBody.GetJsonStrPropValue("ResultData.InstallmentsCount"));
            Assert.Equal(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Installments[0].DateOfInstallment"), inputTest.RequestBody.GetJsonStrPropValue("ResultData.Installments[0].DateOfInstallment"));
        }

        [Theory]
        [MemberData(nameof(Builders.ResponseModelBuilder.ResponseModelBuilderSuccess.ValidModel), MemberType = typeof(Builders.ResponseModelBuilder.ResponseModelBuilderSuccess))]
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

            var expected = Builders.ResponseModelBuilder.ResponseModelBuilderSuccess.SuccessModel;
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            //Assert.Equal(expected.InstallmentsCount.ToString(), actual.GetJsonPropValue("ResultData.InstallmentsCount"));

        }
    }
}
