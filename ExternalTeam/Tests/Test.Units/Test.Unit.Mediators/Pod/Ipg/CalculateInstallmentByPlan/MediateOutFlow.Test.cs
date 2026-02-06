using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Pod.Ipg.CalculateInstallmentByPlan.Builders.ResponseModelBuilders;
using Newtonsoft.Json.Linq;

namespace Test.Unit.Mediators.Pod.Ipg.CalculateInstallmentByPlan
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Mediator>
    {
        [Theory(Timeout = 0)]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            //
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            //
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotEmpty(actual.ResultData.Ott);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);
            //
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            //
            var jObject = JObject.Parse(DispatcherMessage.EndPointResponse);
            //
            Assert.Contains(int.Parse(jObject["RsCode"].ToString()), inputTest.RsCode);
            Assert.NotNull(jObject["ResultData"]);
            Assert.NotNull(jObject["ResultData"]["Ott"]);
            Assert.NotNull(jObject["ResultData"]["ReferenceNumber"]);
            Assert.NotNull(jObject["ResultData"]["Count"]);
            Assert.NotNull(jObject["ResultData"]["Loan"]);           
            //
        }

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add("_token_", SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"]);
            dispatcherMessage.ApiOptions.Add("_token_issuer_", "1");
            dispatcherMessage.ApiOptions.Add("_ott_", "4687899b6ea369cb");
        }
    }
}