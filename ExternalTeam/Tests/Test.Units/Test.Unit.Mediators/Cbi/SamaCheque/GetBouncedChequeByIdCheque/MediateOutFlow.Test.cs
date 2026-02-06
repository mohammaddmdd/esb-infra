using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.SamaCheque.GetBouncedChequeByIdCheque.Models;
using Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequeByIdCheque.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequeByIdCheque
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.GetBouncedChequeByIdCheque.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringUnSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringUnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.MultiErrorsModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("IdCheque"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("IdCheque"));
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("NationalId"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("NationalId"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringSuccessfulResponse_SuccessfulResult(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<SuccessResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotNull(actual.ResultData);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.RequestInfo);
            Assert.NotNull(actual.ResultData.RequestDateTime);
            Assert.NotNull(actual.ResultData.Cheque);
            Assert.NotNull(actual.ResultData.Cheque.Amount);
            Assert.True(actual.ResultData.Customers.Any());
            Assert.Contains(actual.ResultData.RequestInfo, inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheque.Amount.ToString().Split('.')[0], inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheque.BouncedAmount.ToString().Split('.')[0], inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheque.CurrencyRate.ToString().Split('.')[0], inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheque.BankCode.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheque.ChannelKind.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheque.IdCheque.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheque.OriginBranchName, inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Customers[0].PersonType.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Customers[0].CustomerType.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Customers[0].NationalId, inputTest.RequestBody);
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