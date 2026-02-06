using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Pod.Ipg.LoanContractListByInvoice.Builders.ResponseModelBuilder;
using Mediator.Ex.PodIpg.LoanContractListByInvoice.Models;



namespace Test.Unit.Mediators.Pod.Ipg.LoanContractListByInvoice
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.PodIpg.LoanContractListByInvoice.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotEmpty(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Count);
            Assert.Null(actual.ResultData.LoanContractListByInvoice);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotEmpty(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Count);
            Assert.NotNull(actual.ResultData.LoanContractListByInvoice);
        }
    }
}
