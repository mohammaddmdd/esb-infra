using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.SearchChequeState.Mediator>
    {
        private readonly ResponseModelBuilder _responseModelBuilder;
        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilder.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = await inputTest.RequestBody.XmlDeserialize<ResponseModelTest>();
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            for (int i = 0; i < expected.ApiChequeDepositSearchResultVO.Count; i++)
            {
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].BankCode, actual.ResultData[i].BankCode);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].BankName, actual.ResultData[i].BankName);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].ChequeNumber, actual.ResultData[i].ChequeNumber);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].ChequeDate, actual.ResultData[i].ChequeDate);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].ChequeAmount, actual.ResultData[i].ChequeAmount);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].ChequeState, actual.ResultData[i].ChequeState);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].LastRequestState, actual.ResultData[i].LastRequestState);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].LastRequestStateDate, actual.ResultData[i].LastRequestStateDate);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].TotalCount, actual.ResultData[i].TotalCount);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].ResponseMessage, actual.ResultData[i].ResponseMessage);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].ResponseCode, actual.ResultData[i].ResponseCode);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].IsChequeStateDeleted, actual.ResultData[i].IsChequeStateDeleted);
                Assert.Equal(expected.ApiChequeDepositSearchResultVO[i].Deletechequedepositreason, actual.ResultData[i].Deletechequedepositreason);
            }
        }


        [Fact]
        public async Task MediateOutFlow_InvalidData_Unsuccess()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilder.OutFlowInValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilder.OutFlowInValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }
    }
}
