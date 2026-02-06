using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Shared;
using Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Builders.RequestModelBuilder.Properties;
using System.Xml.Linq;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.TransferSatnaRequest.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(OptionalCommissionDepositNumber.InFlowValidData), MemberType = typeof(OptionalCommissionDepositNumber))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalCommissionDepositNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderReturnDepositNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderReturnDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalCurrentBranch.InFlowValidData), MemberType = typeof(OptionalCurrentBranch))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalCurrentBranch_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CurrentBranch"), actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
        }

        [Theory]
        [MemberData(nameof(OptionalDestBankCode.InFlowValidData), MemberType = typeof(OptionalDestBankCode))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalDestionationDepNum_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DestionationDepNum"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "destDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalDetailType.InFlowValidData), MemberType = typeof(OptionalDetailType))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalDetailType_Success(InputTest inputTest)
        {

            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DetailType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "detailType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(IsFromBox.InFlowInValidData), MemberType = typeof(IsFromBox))]
        public async Task MediateInFlow_GenerateInvalidIsFromBox_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(OptionalSenderCustomerNumber.InFlowValidData), MemberType = typeof(OptionalSenderCustomerNumber))]
        public async Task MediateInFlow_ValidData_OptionalSenderCustomerNumber_Success(InputTest inputTest)
        {

            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderCustomerNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderCustomerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalSenderFamilyNameOrCompanyName.InFlowValidData), MemberType = typeof(OptionalSenderFamilyNameOrCompanyName))]
        public async Task MediateInFlow_ValidData_OptionalSenderFamilyNameOrCompanyName_Success(InputTest inputTest)
        {

            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderFamilyNameOrCompanyName"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderFamilyNameOrCompanyName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalSenderNameOrCompanyType.InFlowValidData), MemberType = typeof(OptionalSenderNameOrCompanyType))]
        public async Task MediateInFlow_ValidData_OptionalSenderNameOrCompanyType_Success(InputTest inputTest)
        {

            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderNameOrCompanyType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderNameOrCompanyType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalSenderNationalCode.InFlowValidData), MemberType = typeof(OptionalSenderNationalCode))]
        public async Task MediateInFlow_ValidData_OptionalSenderNationalCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderNationalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderNationalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalSenderPostalCode.InFlowValidData), MemberType = typeof(OptionalSenderPostalCode))]
        public async Task MediateInFlow_ValidData_OptionalSenderPostalCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderPostalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderPostalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalSenderReturnDepositNumber.InFlowValidData), MemberType = typeof(OptionalSenderReturnDepositNumber))]
        public async Task MediateInFlow_ValidData_OptionalSenderReturnDepositNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderReturnDepositNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderReturnDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalSenderShahabCode.InFlowValidData), MemberType = typeof(OptionalSenderShahabCode))]
        public async Task MediateInFlow_ValidData_OptionalSenderShahabCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderShahabCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderShahabCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalSentToCentralBankIban.InFlowValidData), MemberType = typeof(OptionalSentToCentralBankIban))]
        public async Task MediateInFlow_ValidData_OptionalSentToCentralBankIban_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SentToCentralBankIban"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "sentToCentralBankIban").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(Description.InFlowInvalidData), MemberType = typeof(Description))]
        public async Task MediateInFlow_GenerateInvalidDataFormatDescription_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(Amount.InFlowInvalidData), MemberType = typeof(Amount))]
        public async Task MediateInFlow_GenerateInvalidDataFormaAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(Description.InFlowInvalidData), MemberType = typeof(Description))]
        public async Task MediateInFlow_GenerateInvalidDataFormatRecieverFullName_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RecieverLastname.InFlowInvalidData), MemberType = typeof(RecieverLastname))]
        public async Task MediateInFlow_GenerateInvalidDataFormatReversible_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (actual.ErrorList != null && !string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    Assert.NotEmpty(actual.ErrorList?.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
            }
        }

        [Theory]
        [MemberData(nameof(RecieverName.InFlowInvalidData), MemberType = typeof(RecieverName))]
        public async Task MediateInFlow_GenerateInvalidDataFormatRecieverName_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(TransactionId.InFlowInvalidData), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_InValidData_EmptyOrNullIsAutoVerify_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            string asyncTrackerIdHeader = inputTest.RequestBody.GetJsonStrPropValue("AsyncTrackerId");
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await DispatcherMessage.GetTransactionIdVer02();
            DispatcherMessage.RequestHeaders.Add("AsyncTrackerId", new[] { asyncTrackerIdHeader });
            DispatcherMessage.GlobalInputBody = RandomGenerator.IntegerMaker.Get().ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = CommonAssertion();

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderReturnDepositNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderReturnDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CurrentBranch"), actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DestionationDepNum"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "destDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DetailType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "detailType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderCustomerNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderCustomerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderFamilyNameOrCompanyName"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderFamilyNameOrCompanyName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderNameOrCompanyType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderNameOrCompanyType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderNationalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderNationalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderPostalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderPostalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderPostalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderPostalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SentToCentralBankIban"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "sentToCentralBankIban").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SenderShahabCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "senderShahabCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.CoreUsername,RandomGenerator.StringMaker.Get()},
                { Consts.CorePassword,RandomGenerator.StringMaker.Get()},
                { Consts.CoreIP,RandomGenerator.StringMaker.Get()},
                { Consts.CoreCurrentBranch,RandomGenerator.StringMaker.Get()},
             };
        }

        private XElement CommonAssertion()
        {
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal(Consts.UrlEncodedContentType, DispatcherMessage.ContentType);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            return actual;
        }
        #endregion
    }
}
