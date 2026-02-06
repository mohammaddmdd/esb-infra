using Xunit;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Shared;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Models;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.WalletPersonal.CreateForBankCustomer.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            DispatcherMessage.EndPointResponse = inputResponse;           
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(WalletConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single().ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal("True", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
            
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var successMessage = await RequestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
            var expected = ResultTest.Create(successMessage, BaseResponseModelBuilder.SuccessResponse);

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;                        
            DispatcherMessage.IsSuccessStatusCode = false;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(WalletConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal((int)RsCodeType.InvalidServerResponse, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
        }         
    }
}
