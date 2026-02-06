using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Builders.ResponseModelBuilder;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Models;
using Mediator.In.SSO.DigitalSignatureRequest.Shared;

namespace Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState
{
    public class MediateOutFlow : MediatorInitializer<Mediator.In.Core.SearchCarrierChequeState.Mediator>
    {

        [Theory]
        [MemberData(nameof(ResponseModelBuilderSuccess.OutFlowValidData), MemberType = typeof(ResponseModelBuilderSuccess))]
        public async Task MediateOutFlow_InvalidData_Success(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = await inputTest.RequestBody.XmlDeserialize<List>();
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModel>();

            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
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