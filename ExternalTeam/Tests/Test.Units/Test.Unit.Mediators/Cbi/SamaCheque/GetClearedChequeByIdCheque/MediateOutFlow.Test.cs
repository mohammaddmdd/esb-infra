using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Cbi.SamaCheque.GetClearedChequeByIdCheque.Builders.ResponseModelBuilder;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.SamaCheque.GetClearedChequeByIdCheque.Models;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetClearedChequeByIdCheque
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.SamaCheque.GetClearedChequeByIdCheque.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringUnSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringUnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
            Assert.Contains(actual.RsCode,inputTest.RsCode);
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
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<SuccessResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);           
            Assert.NotNull(actual.ResultData.RequestInfo);
            Assert.NotNull(actual.ResultData.RequestDateTime);  
                        

            var response = samaChequeResponse.Body.GetClearedChequeByIdChequeResponse.GetClearedChequeByIdChequeResult;

            Assert.Equal(response.Cheque.Amount.ToSafeDecimal(), actual.ResultData.Cheque.Amount);
            Assert.Equal(response.Cheque.BankCode.ToSafeInt(), actual.ResultData.Cheque.BankCode);
            Assert.Equal(response.Cheque.BouncedAmount.ToSafeDecimal(), actual.ResultData.Cheque.BouncedAmount);
            Assert.Equal(response.Cheque.ChannelKind.ToSafeInt(), actual.ResultData.Cheque.ChannelKind);
            Assert.Equal(response.Cheque.ClearedBank.ToSafeInt(), actual.ResultData.Cheque.ClearedBank);
            Assert.Equal(response.Cheque.ClearedType.ToSafeInt(), actual.ResultData.Cheque.ClearedType);
            Assert.Equal(response.Cheque.CurrencyRate.ToSafeDecimal(), actual.ResultData.Cheque.CurrencyRate);

            Assert.Equal(response.Customers.CustomerModel[0].PersonType.ToSafeInt(), actual.ResultData.Customers[0].PersonType);
            Assert.Equal(response.Customers.CustomerModel[0].CustomerType.ToSafeInt(), actual.ResultData.Customers[0].CustomerType);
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