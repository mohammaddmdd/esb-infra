using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models;
using Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models.SubModels;
using Test.Unit.Mediators.Cbi.SamaCheque.BlockedAccountsInfo.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.SamaCheque.BlockedAccountsInfo
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.SamaCheque.BlockedAccountsInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringUnSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringUnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringUnSuccessfulModelMultiError), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringUnSuccessfulResponseMultiError_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("IdCheque"));
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("IdCheque"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("IBAN"));
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("IBAN"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringSuccessfulResponse_SuccessfulResult(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var samaChequeResponse = await inputTest.RequestBody.XmlDeserialize<Response>();
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotNull(actual.ResultData.RequestInfo);
            Assert.NotNull(actual.ResultData.RequestDateTime);

            var response = samaChequeResponse.Body.GetBlockedAccountsByIdChequeResponse.GetBlockedAccountsByIdChequeResult;
            

            Assert.Equal(response.BlockedAccounts.HokmByIdCheque[0].Amount, actual.ResultData.BlockedAccounts.HokmByIdCheque[0].Amount);
            Assert.Equal(response.BlockedAccounts.HokmByIdCheque[0].MaskedIBAN, actual.ResultData.BlockedAccounts.HokmByIdCheque[0].MaskedIBAN);
            Assert.Equal(response.BlockedAccounts.HokmByIdCheque[0].Bankcode, actual.ResultData.BlockedAccounts.HokmByIdCheque[0].Bankcode);
            Assert.Equal(response.BlockedAccounts.HokmByIdCheque[0].BankName, actual.ResultData.BlockedAccounts.HokmByIdCheque[0].BankName);
            Assert.Equal(response.BlockedAccounts.HokmByIdCheque[0].HokmStatusName, actual.ResultData.BlockedAccounts.HokmByIdCheque[0].HokmStatusName);
        }

        #region Private Method

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add("bpi_9998", SystemSettings.RequestManagerOptions.MediatorOptions["SamachequeUserName"]);
            dispatcherMessage.ApiOptions.Add("1BKA-30Q68XR7", SystemSettings.RequestManagerOptions.MediatorOptions["SamachequePassword"]);
        }

        #endregion
    }
}
