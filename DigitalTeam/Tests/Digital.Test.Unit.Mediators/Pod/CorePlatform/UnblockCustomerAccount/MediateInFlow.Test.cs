using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount.Builders.RequestModelBuilders.ExceptionsProperties;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Mediator>
    {
        [Theory]
        [MemberData(nameof(LetterCause.InvalidModel), MemberType = typeof(LetterCause))]
        public async Task MediateInFlow_GenerateInvalidLetterCause_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], BaseRequestModelBuilder.ValidModel.Iban.Replace("IR", ""));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterNumber"], BaseRequestModelBuilder.ValidModel.LetterNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockId"], BaseRequestModelBuilder.ValidModel.BlockId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterCause"], BaseRequestModelBuilder.ValidModel.LetterCause);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDate"], BaseRequestModelBuilder.ValidModel.LetterDate);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDescription"], BaseRequestModelBuilder.ValidModel.LetterDescription);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterFileAddress"], BaseRequestModelBuilder.ValidModel.LetterFileAddress);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterTitle"], BaseRequestModelBuilder.ValidModel.LetterTitle);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockLetterOrganization"], BaseRequestModelBuilder.ValidModel.Organization.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockLetterNumber"], BaseRequestModelBuilder.ValidModel.BlockLetterNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterOrganization"], BaseRequestModelBuilder.ValidModel.UnblockOrganization.ToSafeString());
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToSafeString().ToLower());
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModelWithSetDefaultValues), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequestWithSetDefaultValues_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], BaseRequestModelBuilder.DefaultValuesModel.Iban.Replace("IR", ""));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterNumber"], BaseRequestModelBuilder.DefaultValuesModel.LetterNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterCause"], BaseRequestModelBuilder.DefaultValuesModel.LetterCause);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDate"], DateTime.Now.GetPersianDateString().AddSlashToPersianDateString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDescription"], string.Format(ConstVariables.LetterDescriptionDefaultValue, BaseRequestModelBuilder.DefaultValuesModel.LetterNumber, BaseRequestModelBuilder.DefaultValuesModel.Organization, BaseRequestModelBuilder.DefaultValuesModel.Iban.Replace("IR", "")));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterFileAddress"], BaseRequestModelBuilder.DefaultValuesModel.LetterFileAddress);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterTitle"], string.Format(ConstVariables.LetterTitleDefaultValue, BaseRequestModelBuilder.DefaultValuesModel.Iban.Replace("IR", "")));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockLetterOrganization"], BaseRequestModelBuilder.DefaultValuesModel.Organization.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockLetterNumber"], BaseRequestModelBuilder.DefaultValuesModel.BlockLetterNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterOrganization"], BaseRequestModelBuilder.DefaultValuesModel.UnblockOrganization.ToSafeString());
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToSafeString().ToLower());
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_InpureRequest_Successful(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.SetExtraValue($"REQUEST-{DispatcherMessage.GetMediatorName()}", BaseRequestModelBuilder.ValidModel.ToJson());
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], BaseRequestModelBuilder.ValidModel.Iban.Replace("IR", ""));
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterNumber"], BaseRequestModelBuilder.ValidModel.LetterNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockId"], BaseRequestModelBuilder.ValidModel.BlockId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterCause"], BaseRequestModelBuilder.ValidModel.LetterCause);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDate"], BaseRequestModelBuilder.ValidModel.LetterDate);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDescription"], BaseRequestModelBuilder.ValidModel.LetterDescription);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterFileAddress"], BaseRequestModelBuilder.ValidModel.LetterFileAddress);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterTitle"], BaseRequestModelBuilder.ValidModel.LetterTitle);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockLetterOrganization"], BaseRequestModelBuilder.ValidModel.Organization.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["blockLetterNumber"], BaseRequestModelBuilder.ValidModel.BlockLetterNumber);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterOrganization"], BaseRequestModelBuilder.ValidModel.UnblockOrganization.ToSafeString());
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToSafeString().ToLower());
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Theory]
        [MemberData(nameof(Iban.InvalidModel), MemberType = typeof(Iban))]
        public async Task MediateInFlow_GenerateIban_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Regex regex = new Regex("[i-i r-r I-I R-R]");

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], regex.Replace(actual.Iban, ""));
        }

        [Theory]
        [MemberData(nameof(UnblockOrganization.NullModel), MemberType = typeof(UnblockOrganization))]
        public async Task MediateInFlow_GenerateNullUnblockOrganization_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Null(actual.UnblockOrganization);
            Assert.DoesNotContain("letterOrganization", DispatcherMessage.EndPointModel.QueryStrings.Keys);
        }

        [Theory]
        [MemberData(nameof(Organization.NullModel), MemberType = typeof(Organization))]
        public async Task MediateInFlow_GenerateNullOrganization_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Null(actual.Organization);
            Assert.DoesNotContain("blockLetterOrganization", DispatcherMessage.EndPointModel.QueryStrings.Keys);
        }

        [Theory]
        [MemberData(nameof(LetterDescription.NullModel), MemberType = typeof(LetterDescription))]
        public async Task MediateInFlow_GenerateNullLetterDescription_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDescription"], string.Format(ConstVariables.LetterDescriptionDefaultValue, actual.LetterNumber, actual.Organization, actual.Iban.Replace("IR", "")));
        }

        [Theory]
        [MemberData(nameof(LetterTitle.NullModel), MemberType = typeof(LetterTitle))]
        public async Task MediateInFlow_GenerateNullLetterTitle_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterTitle"], string.Format(ConstVariables.LetterTitleDefaultValue, actual.Iban.Replace("IR", "")));
        }

        [Theory]
        [MemberData(nameof(LetterDate.NullModel), MemberType = typeof(LetterDate))]
        public async Task MediateInFlow_GenerateNullLetterDate_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["letterDate"], DateTime.Now.GetPersianDateString().AddSlashToPersianDateString());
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
            DispatcherMessage.ApiOptions[ConstVariables.PortDefaultValue] = ConstVariables.Pod;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await DispatcherMessage.GetTransactionIdVer02(ConstVariables.TransactionIdVer02);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var transaction = DispatcherMessage.Transactions.Last();
            var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;
            var port = transactionObject.Port;
            Assert.Equal(port, BaseRequestModelBuilder.ValidModel.Port);
        }

        [Theory]
        [MemberData(nameof(LetterNumber.InvalidModel), MemberType = typeof(LetterNumber))]
        public async Task MediateInFlow_GenerateInvalidLetterNumber_ThrowsException(InputTest inputTest)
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

        #region Private methods

        private void SetApiValues()
        {
            DispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ValueToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.PortDefaultValue] = RandomGenerator.StringMaker.Get();
        }

        #endregion
    }
}
