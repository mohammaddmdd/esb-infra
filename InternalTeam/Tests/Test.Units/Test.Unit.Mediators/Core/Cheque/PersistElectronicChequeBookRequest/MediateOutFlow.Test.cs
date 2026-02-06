using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.Core.Cheque.PersistElectronicChequeBookRequest.Builders.ResponseModelBuilder;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Test.Unit.Mediators.Core.Cheque.PersistElectronicChequeBookRequest
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.PersistElectronicChequeBookRequest.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        public MediateOutFlowTest()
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

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetXmlPropValue("coreRequestId"), actual.GetJsonPropValue("ResultData.CoreRequestId"));
            Assert.Equal(expected.GetXmlPropValue("bankCode"), actual.GetJsonPropValue("ResultData.BankCode"));
            Assert.Equal(expected.GetXmlPropValue("branchCode"), actual.GetJsonPropValue("ResultData.BranchCode"));
            Assert.Equal(expected.GetXmlPropValue("iban"), actual.GetJsonPropValue("ResultData.Iban"));
            Assert.Equal(expected.GetXmlPropValue("pageCount"), actual.GetJsonPropValue("ResultData.PageCount"));
            Assert.Equal(expected.GetXmlPropValue("requestDateTime"), actual.GetJsonPropValue("ResultData.RequestDateTime"));

            var expectedAccountOwners = expected.Element("accountOwners").Elements().Where(x => x.Name == "string").ToList();
            var actualAccountOwners = actual.GetJsonPropValue("ResultData.AccountOwners").JsonDeserialize<List<string>>();
            for (int i = 0; i < expectedAccountOwners.Count(); i++)
                Assert.Equal(expectedAccountOwners[i].Value, actualAccountOwners[i]);

            var expectedSigners = expected.Element("signers").Elements().Where(x => x.Name == "string").ToList();
            var actualSigners = actual.GetJsonPropValue("ResultData.Signers").JsonDeserialize<List<string>>();
            for (int i = 0; i < expectedSigners.Count(); i++)
                Assert.Equal(expectedSigners[i].Value, actualSigners[i]);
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
