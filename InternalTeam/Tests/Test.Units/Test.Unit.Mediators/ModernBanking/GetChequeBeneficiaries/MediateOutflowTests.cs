using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.ModernBanking.GetChequeBeneficiaries.Builders;
using Test.Unit.Mediators.ModernBanking.GetChequeBeneficiaries.Models;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetChequeBeneficiaries
{
    public class MediateOutflowTests : MediatorInitializer<Mediator.In.ModernBanking.GetChequeBeneficiaries.Mediator>
    {
        [Fact]
        public async Task Outflow_InvalidToken_AuthorizationError()
        {
            DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
            DispatcherMessage.EndPointResponse = "";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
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
            Assert.Equal(HttpStatusCode.OK,DispatcherMessage.StatusCode);
            var expectedResultList = expected.GetJsonPropValue("ResultData.ChequeBeneficiaries").JsonDeserialize<List<ChequeBeneficiary>>();
            var actualList = actual.GetJsonPropValue("chequeBeneficiaries").JsonDeserialize<List<Chequebeneficiary>>();
            for (int i = 0; i < expectedResultList.Count; i++)
            {
                Assert.Equal(expectedResultList[i].NationalCode, actualList[i].NationalCode);
                Assert.Equal(expectedResultList[i].CustomerType, actualList[i].CustomerType);
                Assert.Equal(expectedResultList[i].FirstName, actualList[i].Name);
                Assert.Equal(expectedResultList[i].LastName, actualList[i].LastName);
            }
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
