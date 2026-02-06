using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using System.Collections.Generic;
using System.Xml.Linq;
using Test.Unit.Mediators.Core.Cheque.SearchChequeBookRequestByDepositNumber.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Cheque.SearchChequeBookRequestByDepositNumber.Models;
using Mediator.In.Core.SearchChequeBookRequestByDepositNumber.Shared;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequeBookRequestByDepositNumber
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.SearchChequeBookRequestByDepositNumber.Mediator>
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

            Assert.Equal(Consts.ContentTypeJson, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var expectedSigners = expected.Elements("com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeBookRequestVO").ToList();
            var actualSigners = actual.GetJsonPropValue("ResultData.Result").JsonDeserialize<List<ResultData>>();
            for (int i = 0; i < expectedSigners.Count(); i++)
            {
                Assert.Equal(expectedSigners[i].Element("committedDepositNumber").Value, actualSigners[i].CommittedDepositNumber);
                Assert.Equal(expectedSigners[i].Element("requestDate").Value, actualSigners[i].RequestDate);
                Assert.Equal(expectedSigners[i].Element("requestCode").Value, actualSigners[i].RequestCode);
                Assert.Equal(expectedSigners[i].Element("requestBranch").Value, actualSigners[i].RequestBranch);
                Assert.Equal(expectedSigners[i].Element("personnelCode").Value, actualSigners[i].PersonnelCode);
                Assert.Equal(expectedSigners[i].Element("chequeType").Value, actualSigners[i].ChequeType);
                Assert.Equal(expectedSigners[i].Element("chequeBookCount").Value, actualSigners[i].ChequeBookCount);
                Assert.Equal(expectedSigners[i].Element("status").Value, actualSigners[i].Status);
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
            Assert.Equal(Consts.ContentTypeJson, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
