using Test.Unit.Shared.Models;
using Test.Unit.Shared.Providers;
using Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Threading.Tasks;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.GetAccountNumberByNationalNumber.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Test.Unit.Mediators.Core.Sepordeh.GetAccountNumberByNationalNumber
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Core.GetAccountNumberByNationalNumber.Mediator>
    {

        private readonly CoreSepordehProvider<CustomerDepositListVO> _coreSepordeProvider;

        private readonly CoreSepordehProvider<Shared.Models.GeneralVO> _coreSepordeProviderGeneralVo;
        public MediateOutFlow()
        {
            _coreSepordeProvider = new CoreSepordehProvider<CustomerDepositListVO>();
            _coreSepordeProviderGeneralVo = new CoreSepordehProvider<Shared.Models.GeneralVO>();

        }

        [Fact]
        public async Task MediateOutFlow_SuccessfulResponse_SuccessfulResult()
        {
            var xmlString = CustomerDepositListVO.Serialize(_coreSepordeProvider.SuccessModel);
            DispatcherMessage.EndPointResponse = xmlString;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultTest>>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);

        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulResult()
        {

            var xmlString = CustomerDepositListVO.Serialize(_coreSepordeProvider.UnSuccessModel);
            DispatcherMessage.EndPointResponse = xmlString;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultTest>>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages("Core", _coreSepordeProvider.UnSuccessModel.RsCode);
            var expectedResult = ResultTest.Create(unSuccessThirdPartyMessage , _coreSepordeProvider.UnSuccessModel);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_UnSuccessfulResponse_UnSuccessfulGeneralVoResult()
        {

            var xmlString = Shared.Models.GeneralVO.GeneralVOSerialize(_coreSepordeProviderGeneralVo.UnSuccessGeneralVoModel);
            DispatcherMessage.EndPointResponse = xmlString;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultTest>>(DispatcherMessage.EndPointResponse);
            var unSuccessThirdPartyMessage = await RequestManager.GetThirdPartyResultMessages("Core", _coreSepordeProviderGeneralVo.UnSuccessGeneralVoModel.rsCode);
            var expectedResult = ResultTest.Create(unSuccessThirdPartyMessage, _coreSepordeProvider.UnSuccessGeneralVoModel);

            Assert.Equal(actual.RsCode, expectedResult.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}
