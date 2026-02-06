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
using Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Models;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Shared;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.WalletPersonal.CreateForBankCustomer.Mediator>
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
        [MemberData(nameof(ProductIDInputModels.InvalidModels), MemberType = typeof(ProductIDInputModels))]
        public async Task MediateInFlow_GenerateInvalidProductID_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(NationalCodeInputModels.InvalidModels), MemberType = typeof(NationalCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidNationalCode_ThrowsException(InputTest inputTest)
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
            
            DispatcherMessage.SetExtraValue($"{WalletConst.Request}-{WalletConst.PersonalWalletCreateForBankCustomer}", inputTest.RequestBody);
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
            var expectedBodyBytes = OutputRequestTest.Create(inputRequest, cellPhoneNumber);
            var compareResult = ObjectComparer.Compare(actualBodyBytes, expectedBodyBytes);
            Assert.Empty(compareResult);
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-HostSignature", "");
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-AcceptVersion", "");
            DispatcherMessage.ApiOptions.Add("Ex-Wallet-HostKey", "1040");
            DispatcherMessage.SetExtraValue(WalletConst.TokenWallet,RandomGenerator.StringMaker.Get());
            DispatcherMessage.MediatorNamespaces[0] = WalletConst.PersonalWalletCreateForBankCustomer;
        }

        #endregion
    }
}
