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
using Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Builders.RequestModelBuilder.Properties;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Xml.Linq;
using Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Core.Cheque.TransferSayadCheque
{
    public class MediateInFlow : MediatorInitializer<Mediator.In.Core.TransferSayadCheque.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["BankName"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["PodIbanPattern"] = "05700777";
        }
        [Theory]
        [MemberData(nameof(SayadId.InFlowInvalidData), MemberType = typeof(SayadId))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(AcquireIban.InFlowInValidData), MemberType = typeof(AcquireIban))]
        public async Task MediateInFlow_GenerateInvalidAcquireIban_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.ApiOptions["BankName"] = "pasargad";
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(ChequeNumber.InFlowInvalidData), MemberType = typeof(ChequeNumber))]
        public async Task MediateInFlow_GenerateInvalidChequeNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(ChequeType.InFlowInvalidData), MemberType = typeof(ChequeType))]
        public async Task MediateInFlow_GenerateInvalidChequeType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(ChequeMedia.InFlowInvalidData), MemberType = typeof(ChequeMedia))]
        public async Task MediateInFlow_GenerateInvalidChequeMedia_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(CarrierNationality.InFlowInvalidData), MemberType = typeof(CarrierNationality))]
        public async Task MediateInFlow_GenerateInvalidCarrierNationality_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(RearImage.InFlowInvalidData), MemberType = typeof(RearImage))]
        public async Task MediateInFlow_GenerateInvalidRearImage_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(FrontImage.InFlowInvalidData), MemberType = typeof(FrontImage))]
        public async Task MediateInFlow_GenerateInvalidFrontImage_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(CarrierNationalCode.InFlowInvalidData), MemberType = typeof(CarrierNationalCode))]
        public async Task MediateInFlow_GenerateInvalidCarrierNationalCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(ChequeDate.InFlowInvalidData), MemberType = typeof(ChequeDate))]
        public async Task MediateInFlow_GenerateInvalidChequeDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(Amount.InFlowInvalidData), MemberType = typeof(Amount))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_ReturnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            var acquireInfos = actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireInfos").Select(x => x.Attribute("value")).FirstOrDefault().Value.JsonDeserialize<List<Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Models.AcquireCoreObject>>();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SayadId"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "sayadSerialNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChequeNumber"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "chequeNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "chequeAmount").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChequeDate"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "chequeDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChequeType"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "chequeTypeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ChequeMedia"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "chequeMediaTypeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcquireIban"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireDigitalIban").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcquireDepositNumber"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcquireTransferMoney"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireTransferMoneyBillNo").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CarrierNationalCode"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "carrierNationalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CarrierNationality"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "carrierNationalityCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CarrierLastName"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "carrierLastName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CarrierName"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "carrierName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RearImage"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "rearImage").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FrontImage"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "frontImage").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcquireBranchCode"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireBranchCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CanBouncedCheque"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "canBouncedCheque").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IsChequeSigned"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "isChequeSigned").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Acquires[0].RealCustomer").ToSafeBool(), acquireInfos[0].RealCustomer);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Acquires[0].NationalityCode"), acquireInfos[0].NationalityCode);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Acquires[0].NationalCode"), acquireInfos[0].NationalCode);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Acquires[0].Name"), string.Empty);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Acquires[0].ShahabCode"), string.Empty);
        }
        [Theory]
        [MemberData(nameof(OptionalAcquireIban.InFlowValidData), MemberType = typeof(OptionalAcquireIban))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalAcquireIban_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcquireIban"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireDigitalIban").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireDigitalIban").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
        [Theory]
        [MemberData(nameof(OptionalAcquireDepositNumber.InFlowValidData), MemberType = typeof(OptionalAcquireDepositNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalAcquireDepositNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcquireDepositNumber"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireDepositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
        [Theory]
        [MemberData(nameof(OptionalAcquireTransferMoney.InFlowValidData), MemberType = typeof(OptionalAcquireTransferMoney))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalAcquireTransferMoney_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcquireTransferMoney"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireTransferMoneyBillNo").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireTransferMoneyBillNo").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
        [Theory]
        [MemberData(nameof(OptionalCarrierLastName.InFlowValidData), MemberType = typeof(OptionalCarrierLastName))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalCarrierLastName_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CarrierLastName"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "carrierLastName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "carrierLastName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
        [Theory]
        [MemberData(nameof(OptionalCarrierName.InFlowValidData), MemberType = typeof(OptionalCarrierName))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalCarriertName_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CarrierName"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "carrierName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "carrierName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
        [Theory]
        [MemberData(nameof(OptionalAcquireBranchCode.InFlowValidData), MemberType = typeof(OptionalAcquireBranchCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalAcquireBranchCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcquireBranchCode"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireBranchCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "acquireBranchCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
        [Theory]
        [MemberData(nameof(OptionalCanBouncedCheque.InFlowValidData), MemberType = typeof(OptionalCanBouncedCheque))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalCanBouncedCheque_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.False(bool.Parse(actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "canBouncedCheque").Select(x => x.Attribute("value")).FirstOrDefault().Value));
        }
        [Theory]
        [MemberData(nameof(Acquires.InFlowInValidData), MemberType = typeof(Acquires))]
        public async Task MediateInFlow_GenerateInvalidAcquires_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId" ? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(OptionalIsChequeSigned.InFlowValidData), MemberType = typeof(OptionalIsChequeSigned))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOptionalIsChequeSigned_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.False(bool.Parse(actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "isChequeSigned").Select(x => x.Attribute("value")).FirstOrDefault().Value));
        }
    }
}