using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.SearchChequev2.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Cheque.SearchChequev2.Models;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequeV2
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.SearchChequeV2.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilder;
        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilderSuccess();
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
            Assert.Equal(expected.Count, actual.ResultData.Count);
            for (int i = 0; i < expected.Cheques.SharedChequeList.Count; i++)
            {
                Assert.Equal(expected.Cheques.SharedChequeList[i].ChequeNumber, actual.ResultData.ChequesInfo[i].ChequeNumber);
                Assert.Equal(expected.Cheques.SharedChequeList[i].CommittedDepositNumber, actual.ResultData.ChequesInfo[i].CommitedDepositNumber);
                Assert.Equal(expected.Cheques.SharedChequeList[i].ChequeNumber, actual.ResultData.ChequesInfo[i].ChequeNumber);
                Assert.Equal(expected.Cheques.SharedChequeList[i].SayadSerialNumber, actual.ResultData.ChequesInfo[i].SayadSerialNumber);
                Assert.Equal(expected.Cheques.SharedChequeList[i].Amount, actual.ResultData.ChequesInfo[i].Amount);
                Assert.Equal(expected.Cheques.SharedChequeList[i].Date, actual.ResultData.ChequesInfo[i].Date);
                Assert.Equal(expected.Cheques.SharedChequeList[i].AcquireDepositNumber, actual.ResultData.ChequesInfo[i].AcquireDepositNumber);
                Assert.Equal(expected.Cheques.SharedChequeList[i].IsChequeBlocked, actual.ResultData.ChequesInfo[i].IsBlocked.ToSafeString());
                Assert.Equal(expected.Cheques.SharedChequeList[i].IsResolveNegativeEffect, actual.ResultData.ChequesInfo[i].IsResolvedNegativeEffect.ToSafeString());
                Assert.Equal(expected.Cheques.SharedChequeList[i].Currency.Name, actual.ResultData.ChequesInfo[i].Currency.Name);
                Assert.Equal(expected.Cheques.SharedChequeList[i].Currency.SwiftCode, actual.ResultData.ChequesInfo[i].Currency.SwiftCode);
                Assert.Equal(expected.Cheques.SharedChequeList[i].OwnerBank.Code, actual.ResultData.ChequesInfo[i].OwnerBank.Code);
                Assert.Equal(expected.Cheques.SharedChequeList[i].OwnerBank.Name, actual.ResultData.ChequesInfo[i].OwnerBank.Name);
                Assert.Equal(expected.Cheques.SharedChequeList[i].OwnerBranch.Code, actual.ResultData.ChequesInfo[i].OwnerBranch.Code);
                Assert.Equal(expected.Cheques.SharedChequeList[i].OwnerBranch.Name, actual.ResultData.ChequesInfo[i].OwnerBranch.Name);
                Assert.Equal(expected.Cheques.SharedChequeList[i].OwnerBranch.SamCode, actual.ResultData.ChequesInfo[i].OwnerBranch.SamCode);
                Assert.Equal(expected.Cheques.SharedChequeList[i].ChequeState.Code, actual.ResultData.ChequesInfo[i].ChequeState.Code);
                Assert.Equal(expected.Cheques.SharedChequeList[i].ChequeState.Value, actual.ResultData.ChequesInfo[i].ChequeState.Name);
                Assert.Equal(expected.Cheques.SharedChequeList[i].ChequeMediaType.Code, actual.ResultData.ChequesInfo[i].ChequeMediaType.Code);
                Assert.Equal(expected.Cheques.SharedChequeList[i].ChequeMediaType.Value, actual.ResultData.ChequesInfo[i].ChequeMediaType.Name);
                Assert.Equal(expected.Cheques.SharedChequeList[i].ChequeType.Code, actual.ResultData.ChequesInfo[i].ChequeType.Code);
                Assert.Equal(expected.Cheques.SharedChequeList[i].ChequeType.Value, actual.ResultData.ChequesInfo[i].ChequeType.Name);

            }
        }


        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_Unsuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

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
