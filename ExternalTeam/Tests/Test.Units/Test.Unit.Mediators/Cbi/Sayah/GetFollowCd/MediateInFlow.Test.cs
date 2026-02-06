using Xunit;
using System;
using System.Linq;
using System.Text;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Mediator.Sayah.GetFollowCD.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models.SubModels;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Builders.RequestModelBuilder.Properties.Account;
using Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Builders.RequestModelBuilder.Properties.Customer;

namespace Test.Unit.Mediators.Cbi.Sayah.GetFollowCd
{
    public class MediateInFlow : MediatorInitializer<Mediator.Sayah.GetFollowCD.Mediator>
    {
        #region MAIN INPUT
        
        [Theory]
        [MemberData(nameof(CustomerInputTest.InvalidModel), MemberType = typeof(CustomerInputTest))]
        public async Task MediateInFlow_GenerateNullCustomerInput_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(AccountInputTest.InvalidModel), MemberType = typeof(AccountInputTest))]
        public async Task MediateInFlow_GenerateNullAccountInput_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        #endregion
        #region CUSTOMER
        [Theory]
        [MemberData(nameof(CustomerTypeCustomerInputTest.InvalidModel), MemberType = typeof(CustomerTypeCustomerInputTest))]
        public async Task MediateInFlow_GenerateInvalidCustomerTypeCustomerInputTest_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(ShahabCdCustomerInputTest.InvalidModel), MemberType = typeof(ShahabCdCustomerInputTest))]
        public async Task MediateInFlow_GenerateInvalidShahabCdCustomerInputTest_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        #endregion
        #region ACCOUNT
        [Theory]
        [MemberData(nameof(BankCodeAccountInputTest.InvalidModel), MemberType = typeof(BankCodeAccountInputTest))]
        public async Task MediateInFlow_GenerateInvalidBankCodeAccountInputTest_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(AccountTypeAccountInputTest.InvalidModel), MemberType = typeof(AccountTypeAccountInputTest))]
        public async Task MediateInFlow_GenerateInvalidAccountType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        #endregion

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
        }

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestWithputTransaction_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.TransactionId = string.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == "Authorization").Value.First());
            Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == "SOAPAction").Value.First());
            Assert.Equal(GetAuthHeader(DispatcherMessage), DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == "Authorization").Value.First());
            Assert.Equal(GetSoapHeader(), DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == "SOAPAction").Value.First());
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            actual.Should().BeEquivalentTo(expected);
        }

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyNationalCd_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Customer.NationalCd = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal("0", actualxml.GetXmlPropValue("NationalCd"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyLegalId_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Customer.LegalId = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal("0", actualxml.GetXmlPropValue("LegalId"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptySex_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Customer.Sex = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal("0", actualxml.GetXmlPropValue("Sex"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptySpecialCases_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Customer.SpecialCases = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal("0", actualxml.GetXmlPropValue("SpecialCases"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyShobeCode_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.ShobeCode = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("ShobeCode"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyShebaId_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.ShebaId = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("ShebaId"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyAccountCode_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.AccountCode = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("AccountCode"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyAccountNature_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.AccountNature = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("AccountNature"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyArzCode_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.ArzCode = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("ArzCode"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyAccountState_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.AccountState = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("AccountState"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyOpenDate_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.OpenDate = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("OpenDate"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyDepositType_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.DepositType = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("DepositType"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyChangeDate_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.ChangeDate = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("ChangeDate"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyFollowCode_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.FollowCode = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("FollowCode"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptyWithdrawalDeviceType_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.WithdrawalDeviceType = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("WithdrawalDeviceType"));
        }
        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequestEmptySamatId_Successfull(InputTest inputTest)
        {
            var input = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            input.Account.SamatId = String.Empty;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = OutputRequestTest.Create(input);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            GetValidData(DispatcherMessage, input, expected, actual);
            var actualxml = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            Assert.Equal(string.Empty, actualxml.GetXmlPropValue("SamatId"));
        }
        #region PRIVATE METHODS
        private async Task GenerateInvalidTest(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(errorPath, actual.ErrorList.Select(x => x.ParamPath));
            }
        }

        private static string GetAuthHeader(DispatcherMessage dispatcherMessage)
        {
            var auth = $"{SystemSettings.RequestManagerOptions.MediatorOptions["SayahUsername"]}:{SystemSettings.RequestManagerOptions.MediatorOptions["SayahPassword"]}";
            return $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";
        }
        private static string GetSoapHeader()
        {
            return $"http://tempuri.org/ISayahService/GetFollowCD";
        }
        private void GetValidData(DispatcherMessage dispatcherMessage, InputRequestTest input, string expected, string actual)
        {
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == "Authorization").Value.First());
            Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == "SOAPAction").Value.First());
            Assert.Equal(GetAuthHeader(DispatcherMessage), DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == "Authorization").Value.First());
            Assert.Equal(GetSoapHeader(), DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key == "SOAPAction").Value.First());
            actual.Should().BeEquivalentTo(expected);
            var transaction = DispatcherMessage.Transactions.First();
            var transactionObj = transaction.TransactionObject;
            var expectedTransactionObj = TransactionObjectTest.Create(input);
            var compareResult = ObjectComparer.Compare(transactionObj, expectedTransactionObj);
            Assert.Empty(compareResult);
            Assert.Equal(input.TransactionId, transaction.TransactionId);
            Assert.Equal("SayahFollowCode", transaction.DataKindName);
            Assert.Equal(10049, transaction.DataKind);
        }
        #endregion
    }
}
