using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Builders.ResponseModelBuilder;
using System.Collections.Generic;
using System.Xml.Linq;
using Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Models;

namespace Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Charging.GetListCharityOrganization.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;

        public MediateOutFlow()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            
            var expextedAccountOwners = expected.GetJsonPropValue("Packages").JsonDeserialize<List<ResultDataModel>>();
            var actualAccountOwners = actual.GetJsonPropValue("ResultData").JsonDeserialize<List<ResultDataModel>>();
            for (int i = 0; i < expextedAccountOwners.Count(); i++) 
            { 
                Assert.Equal(expextedAccountOwners[i].CompanyCode, actualAccountOwners[i].CompanyCode);
                Assert.Equal(expextedAccountOwners[i].CompanyName, actualAccountOwners[i].CompanyName);
                Assert.Equal(expextedAccountOwners[i].CompanyNameEn, actualAccountOwners[i].CompanyNameEn);
                Assert.Equal(expextedAccountOwners[i].Priority, actualAccountOwners[i].Priority);
            }            
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}