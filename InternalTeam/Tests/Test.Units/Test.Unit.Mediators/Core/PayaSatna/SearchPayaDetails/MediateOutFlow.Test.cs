using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Models;
using Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Shared;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.SearchPayaDetails.Mediator>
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

            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            var expectedPayaList = expected.Elements("com.fanap.business.ach.valueobjects.SearchAchDetailsVO").ToList();
            var actualPayaList = actual.GetJsonPropValue("ResultData").JsonDeserialize<List<Result>>();
            for (int i = 0; i < expectedPayaList.Count(); i++)
            {
                Assert.Equal(expectedPayaList[i].Element("endNew").Value, actualPayaList[i].RefrenceNumber);
                Assert.Equal(expectedPayaList[i].Element("execDate").Value, actualPayaList[i].ExecutionDate);
                Assert.Equal(expectedPayaList[i].Element("amount").Value, actualPayaList[i].Amount);
                Assert.Equal(expectedPayaList[i].Element("accsheb").Value, actualPayaList[i].DestinationIban);
                Assert.Equal(expectedPayaList[i].Element("bank").Value, actualPayaList[i].BankSwiftCode);
                Assert.Equal(expectedPayaList[i].Element("branch").Value, actualPayaList[i].BranchCode);
                Assert.Equal(expectedPayaList[i].Element("state").Value, actualPayaList[i].State);
                Assert.Equal(expectedPayaList[i].Element("newFormatState").Value, actualPayaList[i].NewFormatState);
                Assert.Equal(expectedPayaList[i].Element("srcComment").Value, actualPayaList[i].SourceComment);
                Assert.Equal(expectedPayaList[i].Element("datetime").Value, actualPayaList[i].TransactionDateTime);
                Assert.Equal(expectedPayaList[i].Element("acc").Value, actualPayaList[i].SourceDepositNumber);
                Assert.Equal(expectedPayaList[i].Element("sheb").Value, actualPayaList[i].SourceIban);
                Assert.Equal(expectedPayaList[i].Element("accname").Value, actualPayaList[i].AccountName);
                Assert.Equal(expectedPayaList[i].Element("documentNumber").Value, actualPayaList[i].DocumentNumber);
                Assert.Equal(expectedPayaList[i].Element("transactionNumber").Value, actualPayaList[i].TransactionNumber);
                Assert.Equal(expectedPayaList[i].Element("destBankCode").Value, actualPayaList[i].DestinationBankCode);
                Assert.Equal(expectedPayaList[i].Element("destBankName").Value, actualPayaList[i].DestinationBankName);
                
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
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }
    }
}
