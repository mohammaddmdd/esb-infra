using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Generators;
using Mediator.Ex.WalletPersonal.CreateForBankCustomer.Result.Models;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomerResult.Models;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomerResult.Shared;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomerResult.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomerResult.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomerResult
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.WalletPersonal.CreateForBankCustomer.Result.Mediator>
    {
        public MediateInFlow()
        {
            FillOptionsData();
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
        public async Task MediateInFlow_GenerateSuccessResult_Success(InputTest inputTest)
        {
            var response = BaseResponseModelBuilder.SuccessResult();
            DispatcherMessage.SetExtraValue("CustomerDetails", response.ToJson());
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.NotEmpty(DispatcherMessage.BodyBytes);            
            
            var actualBodyBytes = DispatcherMessage.GetExtraValue<string>($"{WalletConst.Request}-{WalletConst.WalletAuthenticateTrust}").JsonDeserialize<AuthenticationOutputRequest>();
            var cellPhoneNumber = response.ResultData.CellPhoneNumber;            
            var inputRequest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            var expectedBodyBytes = AuthenticationOutputRequestTest.Create(inputRequest, cellPhoneNumber);
            var compareResult = ObjectComparer.Compare(actualBodyBytes, expectedBodyBytes);
            Assert.Empty(compareResult);

            var actual = DispatcherMessage.GetExtraValue<string>($"{WalletConst.Request}-{WalletConst.PersonalWalletCreateForBankCustomer}").JsonDeserialize<PersonalWalletOutputRequest>();
            var expected = PersonalWalletOutputRequestTest.Create(inputRequest, cellPhoneNumber);
            compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions.Add(WalletConst.HostKey, "1040,1050");
        }

        #endregion
    }
}
