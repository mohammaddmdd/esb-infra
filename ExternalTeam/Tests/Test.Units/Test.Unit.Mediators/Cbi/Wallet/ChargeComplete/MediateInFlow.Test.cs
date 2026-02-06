using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Wallet.ChargeComplete.Models;
using Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Shared;
using Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Models;
using Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeComplete
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Wallet.ChargeComplete.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(HostKeyInputModels.InvalidModels), MemberType = typeof(HostKeyInputModels))]
        public async Task MediateInFlow_GenerateInvalidHostKey_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RequestNoInputModels.InvalidModels), MemberType = typeof(RequestNoInputModels))]
        public async Task MediateInFlow_GenerateInvalidRequestNo_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
       
        [Fact]
        public async Task MediateInFlow_GenerateInvalidData_ThrowsException()
        {
            {
                try
                {
                    var response = $@"{RandomGenerator.StringMaker.Get()}";
                    DispatcherMessage.SetExtraValue("CustomerDetails", response);
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                }
                catch (Exception ex)
                {
                    await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                    var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                    Assert.False(actual.IsSuccess);
                    Assert.Equal("application/json", DispatcherMessage.ContentType);
                }
            }
        }

        [Fact]
        public async Task MediateInFlow_CoreResponseIsNull_ThrowsException()
        {
            {
                try
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                }
                catch (Exception ex)
                {
                    await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                    var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                    Assert.False(actual.IsSuccess);
                    Assert.Equal("application/json", DispatcherMessage.ContentType);
                }
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var response = BaseResponseModelBuilder.ResponseCoreSuccess;
            DispatcherMessage.SetExtraValue("CustomerDetails", response.ToJson());
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(WalletConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[WalletConst.Authorization]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[WalletConst.ContentType]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[WalletConst.HostSignature]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders[WalletConst.HostKey]);
            var actualBodyBytes = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var cellPhoneNumber = response.ResultData.CellPhoneNumber;

            var inputRequest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            var expectedBodyBytes = OutputRequestTest.Create(inputRequest);
            var compareResult = ObjectComparer.Compare(actualBodyBytes, expectedBodyBytes);
            Assert.Empty(compareResult);
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-HostSignature", "");
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-AcceptVersion", "");
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-HostKey", "1040");
            DispatcherMessage.SetExtraValue(WalletConst.TokenWallet, RandomGenerator.StringMaker.Get());
            DispatcherMessage.MediatorNamespaces[0] = WalletConst.ChargeComplete;
        }

        #endregion
    }
}
