using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Sayah.ChangeAccount.Builders.RequestModels;


namespace Test.Unit.Mediators.Cbi.Sayah.ChangeAccount
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Sayah.ChangeAccount.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderAccountCode.InFlowInvalidData), MemberType = typeof(RequestModelBuilderAccountCode))]
        public async Task MediateInFlow_GenerateInvalidDataAccountCode_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderAccountNature.InFlowInvalidData), MemberType = typeof(RequestModelBuilderAccountNature))]
        public async Task MediateInFlow_GenerateInvalidDataAccountNature_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderAccountState.InFlowInvalidData), MemberType = typeof(RequestModelBuilderAccountState))]
        public async Task MediateInFlow_GenerateInvalidDataAccountState_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderAccountType.InFlowInvalidData), MemberType = typeof(RequestModelBuilderAccountType))]
        public async Task MediateInFlow_GenerateInvalidDataAccountType_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderArzCode.InFlowInvalidData), MemberType = typeof(RequestModelBuilderArzCode))]
        public async Task MediateInFlow_GenerateInvalidDataArzCode_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderBankCode.InFlowInvalidData), MemberType = typeof(RequestModelBuilderBankCode))]
        public async Task MediateInFlow_GenerateInvalidDataBankCode_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderChangeDate.InFlowInvalidData), MemberType = typeof(RequestModelBuilderChangeDate))]
        public async Task MediateInFlow_GenerateInvalidDataChangeDate_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderDepositType.InFlowInvalidData), MemberType = typeof(RequestModelBuilderDepositType))]
        public async Task MediateInFlow_GenerateInvalidDataDepositType_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderFollowCode.InFlowInvalidData), MemberType = typeof(RequestModelBuilderFollowCode))]
        public async Task MediateInFlow_GenerateInvalidDataFollowCode_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderShobeCode.InFlowInvalidData), MemberType = typeof(RequestModelBuilderShobeCode))]
        public async Task MediateInFlow_GenerateInvalidDataShobeCode_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(RequestModelBuilderWithdrawalDeviceType.InFlowInvalidData), MemberType = typeof(RequestModelBuilderWithdrawalDeviceType))]
        public async Task MediateInFlow_GenerateInvalidDataWithdrawalDeviceType_ThrowsException(InputTest inputTest)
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
        public async Task MediateInFlow_validData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"));

            var actual = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            var authHeader = $"{DispatcherMessage.ApiOptions["SayahUsername"]}:{DispatcherMessage.ApiOptions["SayahPassword"]}";
            var basicAuth = $"Basic {authHeader.ConvertToBase64String()}";

            Assert.Equal("text/xml;charset=utf-8", DispatcherMessage.ContentType);
            Assert.Equal(basicAuth, DispatcherMessage.RequestHeaders["Authorization"].FirstOrDefault());
            Assert.Equal(DispatcherMessage.StaticValues["SoapAction"], DispatcherMessage.RequestHeaders["SOAPAction"].FirstOrDefault());

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BankCode"), actual.GetXmlPropValue("BankCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ShobeCode"), actual.GetXmlPropValue("ShobeCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ShebaId"), actual.GetXmlPropValue("ShebaId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountCode"), actual.GetXmlPropValue("AccountCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountNature"), actual.GetXmlPropValue("AccountNature"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountType"), actual.GetXmlPropValue("AccountType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ArzCode"), actual.GetXmlPropValue("ArzCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountState"), actual.GetXmlPropValue("AccountState"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OpenDate"), actual.GetXmlPropValue("OpenDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DepositType"), actual.GetXmlPropValue("DepositType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChangeDate"), actual.GetXmlPropValue("ChangeDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FollowCode"), actual.GetXmlPropValue("FollowCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("WithdrawalDeviceType"), actual.GetXmlPropValue("WithdrawalDeviceType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SamatId"), actual.GetXmlPropValue("SamatId"));
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderSamatId.InFlowValidData), MemberType = typeof(RequestModelBuilderSamatId))]
        public async Task MediateInFlow_validDataNotSendSamatId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"));

            var actual = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            var authHeader = $"{DispatcherMessage.ApiOptions["SayahUsername"]}:{DispatcherMessage.ApiOptions["SayahPassword"]}";
            var basicAuth = $"Basic {authHeader.ConvertToBase64String()}";

            Assert.Equal("text/xml;charset=utf-8", DispatcherMessage.ContentType);
            Assert.Equal(basicAuth, DispatcherMessage.RequestHeaders["Authorization"].FirstOrDefault());
            Assert.Equal(DispatcherMessage.StaticValues["SoapAction"], DispatcherMessage.RequestHeaders["SOAPAction"].FirstOrDefault());

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BankCode"), actual.GetXmlPropValue("BankCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ShobeCode"), actual.GetXmlPropValue("ShobeCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ShebaId"), actual.GetXmlPropValue("ShebaId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountCode"), actual.GetXmlPropValue("AccountCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountNature"), actual.GetXmlPropValue("AccountNature"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountType"), actual.GetXmlPropValue("AccountType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ArzCode"), actual.GetXmlPropValue("ArzCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountState"), actual.GetXmlPropValue("AccountState"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OpenDate"), actual.GetXmlPropValue("OpenDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DepositType"), actual.GetXmlPropValue("DepositType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChangeDate"), actual.GetXmlPropValue("ChangeDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FollowCode"), actual.GetXmlPropValue("FollowCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("WithdrawalDeviceType"), actual.GetXmlPropValue("WithdrawalDeviceType"));
            Assert.Equal("0", actual.GetXmlPropValue("SamatId"));
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderShebaId.InFlowValidData), MemberType = typeof(RequestModelBuilderShebaId))]
        public async Task MediateInFlow_validDataNotSendShebaId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"));

            var actual = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            var authHeader = $"{DispatcherMessage.ApiOptions["SayahUsername"]}:{DispatcherMessage.ApiOptions["SayahPassword"]}";
            var basicAuth = $"Basic {authHeader.ConvertToBase64String()}";

            Assert.Equal("text/xml;charset=utf-8", DispatcherMessage.ContentType);
            Assert.Equal(basicAuth, DispatcherMessage.RequestHeaders["Authorization"].FirstOrDefault());
            Assert.Equal(DispatcherMessage.StaticValues["SoapAction"], DispatcherMessage.RequestHeaders["SOAPAction"].FirstOrDefault());

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BankCode"), actual.GetXmlPropValue("BankCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ShobeCode"), actual.GetXmlPropValue("ShobeCode"));
            Assert.Equal("0", actual.GetXmlPropValue("ShebaId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountCode"), actual.GetXmlPropValue("AccountCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountNature"), actual.GetXmlPropValue("AccountNature"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountType"), actual.GetXmlPropValue("AccountType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ArzCode"), actual.GetXmlPropValue("ArzCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountState"), actual.GetXmlPropValue("AccountState"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OpenDate"), actual.GetXmlPropValue("OpenDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DepositType"), actual.GetXmlPropValue("DepositType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChangeDate"), actual.GetXmlPropValue("ChangeDate"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FollowCode"), actual.GetXmlPropValue("FollowCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("WithdrawalDeviceType"), actual.GetXmlPropValue("WithdrawalDeviceType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SamatId"), actual.GetXmlPropValue("SamatId"));
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions["SayahPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["SayahUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues["SoapAction"] = RandomGenerator.StringMaker.Get();
        }

        #endregion
    }
}
