using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.PayInvoiceByCredit.Models;
using Test.Unit.Mediators.Pod.Ipg.PayInvoiceByCredit.Builders.ResponseModelBuilder;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Test.Unit.Mediators.Pod.Ipg.PayInvoiceByCredit
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.PayInvoiceByCredit.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotEmpty(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Count);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotNull(actual.ResultData);
            Assert.NotNull(actual.ResultData.Ott);
        }

        #region Private Method

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add("_token_", SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"]);
            dispatcherMessage.StaticValues.Add("_token_issuer_", "1");
            dispatcherMessage.ApiOptions.Add("_ott_", "4687899b6ea369cb");
        }

        #endregion
    }
}