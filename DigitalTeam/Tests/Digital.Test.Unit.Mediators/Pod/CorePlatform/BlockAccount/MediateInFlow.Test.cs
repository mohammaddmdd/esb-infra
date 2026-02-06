using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Builders.RequestModelBuilder.ExceptionsProperties;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xunit;
using Type = Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Builders.RequestModelBuilder.ExceptionsProperties.Type;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodDgt.BlockAccount.Mediator>
    {
        [Theory]
        [MemberData(nameof(Number.InvalidModel), MemberType = typeof(Number))]
        public async Task MediateInFlow_GenerateInvalidNumber_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(BlockLetterCause.InvalidModel), MemberType = typeof(BlockLetterCause))]
        public async Task MediateInFlow_GenerateInvalidBlockLetterCause_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(DueDate.InvalidModel), MemberType = typeof(DueDate))]
        public async Task MediateInFlow_GenerateInvalidDuteDateFormat_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(LetterDate.InvalidModel), MemberType = typeof(LetterDate))]
        public async Task MediateInFlow_GenerateInvalidLetterDateFormat_ThrowsException(InputTest inputTest)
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
            }
        }

        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transaction = DispatcherMessage.Transactions.Last();
            var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;
            var port = transactionObject.Port;

            var inputRequest = BaseRequestModelBuilder.SuccessRequestModel;
            inputRequest.SetOutputIban();
            inputRequest.SetWalletDefaultValue(DispatcherMessage.ApiOptions[ConstVariables.PodlandWalletValue]);
            inputRequest.SetCurrencyDefaultValue(DispatcherMessage.ApiOptions[ConstVariables.CurrencyDefaultValue]);
            inputRequest.SetTypeDefaultValue(DispatcherMessage.ApiOptions[ConstVariables.TypeDefaultValue]);
            inputRequest.SetLetterDescriptionDefaultValue();
            inputRequest.SetLetterDateDefaultValue();
            inputRequest.SetLetterTitleDefaultValue();
            inputRequest.SetPriorityOfIbanAndUserId();
            inputRequest.SetPortDefaultValue(DispatcherMessage.ApiOptions[ConstVariables.PortDefaultValue]);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], BaseRequestModelBuilder.SuccessRequestModel.Iban.Replace("IR", ""));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["currency"], BaseRequestModelBuilder.SuccessRequestModel.Currency);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["uniqueId"], BaseRequestModelBuilder.SuccessRequestModel.TransactionId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["type"], BaseRequestModelBuilder.SuccessRequestModel.Type);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterNumber"], BaseRequestModelBuilder.SuccessRequestModel.Number);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["amount"], BaseRequestModelBuilder.SuccessRequestModel.Amount.ToSafeStringDecimalFormat());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterCause"], BaseRequestModelBuilder.SuccessRequestModel.BlockLetterCause);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockEndDate"], BaseRequestModelBuilder.SuccessRequestModel.DueDate);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDate"], BaseRequestModelBuilder.SuccessRequestModel.LetterDate);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDescription"], BaseRequestModelBuilder.SuccessRequestModel.LetterDescription);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterFileAddress"], BaseRequestModelBuilder.SuccessRequestModel.LetterFileAddress);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterTitle"], BaseRequestModelBuilder.SuccessRequestModel.LetterTitle);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterOrganization"], BaseRequestModelBuilder.SuccessRequestModel.Organization.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sendSms"], BaseRequestModelBuilder.SuccessRequestModel.SendSms);
            Assert.Equal(port, BaseRequestModelBuilder.SuccessRequestModel.Port);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["wallet"], DispatcherMessage.ApiOptions[ConstVariables.PodlandWalletValue]);
            Assert.Equal(ConstVariables.TextPlainContentType, DispatcherMessage.ContentType);
            Assert.Contains(ConstVariables.KeyTokenIssuer, DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains(ConstVariables.KeyToken, DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.CreateRequest(inputRequest));
        }

        [Theory]
        [MemberData(nameof(IBAN.InvalidModel), MemberType = typeof(IBAN))]
        public async Task MediateInFlow_GenerateIban_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequestTest>(inputTest.RequestBody);
            Regex regex = new Regex("[i-i r-r I-I R-R]");

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], regex.Replace(actual.Iban, ""));
        }

        [Theory]
        [MemberData(nameof(Currency.NullModel), MemberType = typeof(Currency))]
        public async Task MediateInFlow_GenerateNullCurrency_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["currency"], DispatcherMessage.ApiOptions[ConstVariables.CurrencyDefaultValue]);
        }

        [Theory]
        [MemberData(nameof(Type.NullModel), MemberType = typeof(Type))]
        public async Task MediateInFlow_GenerateNullType_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["type"], DispatcherMessage.ApiOptions[ConstVariables.TypeDefaultValue]);
        }

        [Theory]
        [MemberData(nameof(Port.InvalidModel), MemberType = typeof(Port))]
        public async Task MediateInFlow_GenerateInvalidPort_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(Port.SuccessPortModel), MemberType = typeof(Port))]
        public async Task MediateInFlow_GenerateSuccessPort(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.ApiOptions[ConstVariables.PortDefaultValue] = BaseRequestModelBuilder.SuccessRequestModel.Port;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transaction = DispatcherMessage.Transactions.Last();
            var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;
            var port = transactionObject.Port;
            Assert.Equal(port, BaseRequestModelBuilder.SuccessRequestModel.Port);
        }

        #region Private methods

        private void SetApiValues()
        {
            DispatcherMessage.ApiOptions[ConstVariables.PodlandWalletValue] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ValueToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.EmptyOrganizationValue] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.CurrencyDefaultValue] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.TypeDefaultValue] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.AmountValidationValue] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.PortDefaultValue] = RandomGenerator.StringMaker.Get();
        }

        #endregion
    }
}