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
using Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models;
using Test.Unit.Mediators.Cbi.SamaCheque.GetClearedChequesByPersonInfo.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetClearedChequesByPersonInfo
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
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
        public async Task MediateOutFlow_MultiUnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

            Assert.False(actual.IsSuccess);
            Assert.NotNull(actual.ErrorList);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("IdCheque"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("IdCheque"));
            Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals("PersonInfo.NationalId"));
            Assert.Contains(actual.ErrorList, e => e.ParamName.Equals("NationalId"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<SuccessResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.RequestInfo);
            Assert.NotNull(actual.ResultData.RequestDateTime);
            Assert.NotNull(actual.ResultData.Person);
            Assert.True(actual.ResultData.Cheques.Any());
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.TotalSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_TotalSuccessfulResponse_SuccessfulResult(InputTest inputTest)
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
            Assert.NotNull(actual.ResultData.Person);
            Assert.True(actual.ResultData.Cheques.Any());
            Assert.Contains(actual.ResultData.RequestInfo, inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheques[0].Amount.ToString().Split('.')[0], inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheques[0].BankCode.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheques[0].BouncedAmount.ToString().Split('.')[0], inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheques[0].BouncedReason[0].ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheques[0].ClearedBank.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheques[0].ClearedType.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheques[0].CustomerType.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Cheques[0].IdCheque.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Person.PersonType.ToString(), inputTest.RequestBody);
            Assert.Contains(actual.ResultData.Person.NationalId, inputTest.RequestBody);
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