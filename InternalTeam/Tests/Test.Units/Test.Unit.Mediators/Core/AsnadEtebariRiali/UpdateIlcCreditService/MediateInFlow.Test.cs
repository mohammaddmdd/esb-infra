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
using System.Xml.Linq;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.UpdateIlcCreditService.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.UpdateIlcCreditService.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.UpdateIlcCreditService
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.UpdateIlcCreditService.Mediator>
    {
        public MediateInFlowTest()
        {
            InitializeData();
        }
        [Theory]
        [MemberData(nameof(CreditNumber.InFlowInvalidData), MemberType = typeof(CreditNumber))]
        public async Task MediateInFlow_GenerateInvalidCreditNumber_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalAdvisingAdvisorCode.InFlowValidData), MemberType = typeof(OptionalAdvisingAdvisorCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullAdvisingAdvisorCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalAvailableWithId.InFlowValidData), MemberType = typeof(OptionalAvailableWithId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullAvailableWithId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalAvailableWithId.InFlowInvalidData), MemberType = typeof(OptionalAvailableWithId))]
        public async Task MediateInFlow_GenerateInvalidAvailableWithId_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalBeneficiaryAddress.InFlowValidData), MemberType = typeof(OptionalBeneficiaryAddress))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullBeneficiaryAddress_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalBeneficiaryLastName.InFlowValidData), MemberType = typeof(OptionalBeneficiaryLastName))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullBeneficiaryLastName_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalBeneficiaryName.InFlowValidData), MemberType = typeof(OptionalBeneficiaryName))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullBeneficiaryName_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalBeneficiaryType.InFlowValidData), MemberType = typeof(OptionalBeneficiaryType))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullBeneficiaryType_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalBeneficiaryType.InFlowValidData), MemberType = typeof(OptionalBeneficiaryType))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullComment_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalConfirmInstructionsId.InFlowValidData), MemberType = typeof(OptionalConfirmInstructionsId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullConfirmInstructionsId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalConfirmInstructionsId.InFlowInvalidData), MemberType = typeof(OptionalConfirmInstructionsId))]
        public async Task MediateInFlow_GenerateConfirmInstructionsId_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalCostsDetail.InFlowValidData), MemberType = typeof(OptionalCostsDetail))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullCostsDetail_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalDepositNumberInEmployerBank.InFlowValidData), MemberType = typeof(OptionalDepositNumberInEmployerBank))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullDepositNumberInEmployerBank_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalDestinationCity.InFlowValidData), MemberType = typeof(OptionalDestinationCity))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullDestinationCity_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalDestinationCity.InFlowInvalidData), MemberType = typeof(OptionalDestinationCity))]
        public async Task MediateInFlow_GenerateDestinationCity_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalGuarantorCustomerNumber.InFlowValidData), MemberType = typeof(OptionalGuarantorCustomerNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullGuarantorCustomerNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalDurablePaymentDetails.InFlowValidData), MemberType = typeof(OptionalDurablePaymentDetails))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullDurablePaymentDetails_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalEconomicalCode.InFlowValidData), MemberType = typeof(OptionalEconomicalCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullEconomicalCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalEndDate.InFlowValidData), MemberType = typeof(OptionalEndDate))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullEndDate_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalEndDate.InFlowInvalidData), MemberType = typeof(OptionalEndDate))]
        public async Task MediateInFlow_GenerateEndDate_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalGuaranteePercent.InFlowValidData), MemberType = typeof(OptionalGuaranteePercent))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullGuaranteePercent_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
       
        [Theory]
        [MemberData(nameof(OptionalIbanNumber.InFlowValidData), MemberType = typeof(OptionalIbanNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullIbanNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalInsuranceExpireDate.InFlowValidData), MemberType = typeof(OptionalInsuranceExpireDate))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullInsuranceExpireDate_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalInsuranceExpireDate.InFlowInvalidData), MemberType = typeof(OptionalInsuranceExpireDate))]
        public async Task MediateInFlow_GenerateInsuranceExpireDate_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalInsuranceNumber.InFlowValidData), MemberType = typeof(OptionalInsuranceNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullInsuranceNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalInterPaymentPercent.InFlowValidData), MemberType = typeof(OptionalInterPaymentPercent))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullInterPaymentPercent_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalInterPaymentPercent.InFlowInvalidData), MemberType = typeof(OptionalInterPaymentPercent))]
        public async Task MediateInFlow_GenerateInterPaymentPercent_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalISICCode.InFlowValidData), MemberType = typeof(OptionalISICCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullISICCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalLcProductWorth.InFlowValidData), MemberType = typeof(OptionalLcProductWorth))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullLcProductWorth_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalLcProductWorth.InFlowInvalidData), MemberType = typeof(OptionalLcProductWorth))]
        public async Task MediateInFlow_GenerateLcProductWorth_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalOpenerAdvisorCode.InFlowValidData), MemberType = typeof(OptionalOpenerAdvisorCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullOpenerAdvisorCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalPerformaEndDate.InFlowValidData), MemberType = typeof(OptionalPerformaEndDate))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullPerformaEndDate_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalPerformaEndDate.InFlowInvalidData), MemberType = typeof(OptionalPerformaEndDate))]
        public async Task MediateInFlow_GeneratePerformaEndDate_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalPerformaNumber.InFlowValidData), MemberType = typeof(OptionalPerformaNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullPerformaNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalPerformaStartDate.InFlowValidData), MemberType = typeof(OptionalPerformaStartDate))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullPerformaStartDate_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalPerformaStartDate.InFlowInvalidData), MemberType = typeof(OptionalPerformaStartDate))]
        public async Task MediateInFlow_GeneratePerformaStartDate_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalPrePaymentPercent.InFlowValidData), MemberType = typeof(OptionalPrePaymentPercent))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullPrePaymentPercent_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalPrePaymentPercent.InFlowInvalidData), MemberType = typeof(OptionalPrePaymentPercent))]
        public async Task MediateInFlow_GeneratePrePaymentPercent_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalProducerInfo.InFlowValidData), MemberType = typeof(OptionalProducerInfo))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullProducerInfo_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalProductDescription.InFlowValidData), MemberType = typeof(OptionalProductDescription))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullProductDescription_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalProductReceivePlace.InFlowValidData), MemberType = typeof(OptionalProductReceivePlace))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullProductReceivePlace_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalReceiverBranchCode.InFlowValidData), MemberType = typeof(OptionalReceiverBranchCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullReceiverBranchCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalStartDate.InFlowValidData), MemberType = typeof(OptionalStartDate))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullStartDate_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalStartDate.InFlowInvalidData), MemberType = typeof(OptionalStartDate))]
        public async Task MediateInFlow_GenerateStartDate_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalStartingCity.InFlowValidData), MemberType = typeof(OptionalStartingCity))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullStartingCity_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalStartingCity.InFlowInvalidData), MemberType = typeof(OptionalStartingCity))]
        public async Task MediateInFlow_GenerateStartingCity_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalSupplierResourcesId.InFlowValidData), MemberType = typeof(OptionalSupplierResourcesId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullSupplierResourcesId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalSupplierResourcesId.InFlowInvalidData), MemberType = typeof(OptionalSupplierResourcesId))]
        public async Task MediateInFlow_GenerateSupplierResourcesId_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalTotalDestinationPlace.InFlowValidData), MemberType = typeof(OptionalTotalDestinationPlace))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullTotalDestinationPlace_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalTraitId.InFlowValidData), MemberType = typeof(OptionalTraitId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullTraitId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalTraitId.InFlowInvalidData), MemberType = typeof(OptionalTraitId))]
        public async Task MediateInFlow_GenerateTraitId_ThrowsException(InputTest inputTest)
        {
            await GenerateInvalidData(inputTest);
        }

        [Theory]
        [MemberData(nameof(OptionalTransportDays.InFlowValidData), MemberType = typeof(OptionalTransportDays))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullTransportDays_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalUcVersion.InFlowValidData), MemberType = typeof(OptionalUcVersion))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullUcVersion_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_whenDataIsValid_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            CommonAssertion(inputTest);
        }
        #region PrivateMethods
        private async Task GenerateInvalidData(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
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
        private void InitializeData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                {"CoreHttpUsecaseRunnerUsername",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerPassword",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerIP",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerCurrentBranch",RandomGenerator.StringMaker.Get()},
             };
        }
        private XElement CommonAssertion(InputTest inputTest)
        {
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());

            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("CreditNumber")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CreditNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "creditNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("ConfirmInstructionsId")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ConfirmInstructionsId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "confirmInstructionsId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("SupplierResourcesId")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SupplierResourcesId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "supplierResourcesId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("ReceiverBranchCode")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ReceiverBranchCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "receiverBranchCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("ReceiverBranchCode")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AdvisingAdvisorCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "advisingAdvisorCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("OpenerAdvisorCode")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("OpenerAdvisorCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "openerAdvisorCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("DestinationCity")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DestinationCity"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "destinationCity").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("StartingCity")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("StartingCity"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "startingCity").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("TotalDestinationPlace")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TotalDestinationPlace"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "totalDestinationPlace").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("ProductReceivePlace")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ProductReceivePlace"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "productReceivePlace").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("PerformaEndDate")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PerformaEndDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "performaEndDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("PerformaStartDate")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PerformaStartDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "performaStartDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("DepositNumberInEmployerBank")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PerformaNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "performaNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("PerformaNumber")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DepositNumberInEmployerBank"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "depositNumberInEmployerBank").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("LcProductWorth")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("LcProductWorth"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "lcProductWorth").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("InsuranceExpireDate")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("InsuranceExpireDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "InsuranceExpireDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("InsuranceNumber")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("InsuranceNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "insuranceNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("EconomicalCode")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("EconomicalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "economicalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("ISICCode")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ISICCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "ISICCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("InterPaymentPercent")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("InterPaymentPercent"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "interPaymentPercent").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("PrePaymentPercent")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PrePaymentPercent"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "prePaymentPercent").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("EndDate")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("EndDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "endDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("StartDate")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("StartDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "startDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("DepositNumber")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DepositNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "depositNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("AvailableWithId")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AvailableWithId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "availableWithId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("TransportDays")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransportDays"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "transportDays").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("UcVersion")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("UcVersion"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "ucVersion").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("BeneficiaryType")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BeneficiaryType"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "beneficiaryType").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("BeneficiaryName")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BeneficiaryName"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "beneficiaryName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("BeneficiaryLastName")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BeneficiaryLastName"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "beneficiaryLastName").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("NationalCode")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("NationalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "nationalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("IbanNumber")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IbanNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "ibanNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("BeneficiaryAddress")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BeneficiaryAddress"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "beneficiaryAddress").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("ProducerInfo")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ProducerInfo"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "producerInfo").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("Comment")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Comment"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "comment").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("DurablePaymentDetails")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DurablePaymentDetails"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "durablePaymentDetails").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("CostsDetail")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CostsDetail"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "costsDetail").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("ProductDescription")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ProductDescription"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "productDescription").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("GuaranteePercent")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("GuaranteePercent"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "guaranteePercent").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            if (!string.IsNullOrEmpty(inputTest.RequestBody.GetJsonStrPropValue("GuarantorCustomerNumber")))
                Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("GuarantorCustomerNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "GuarantorCustomerNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);

            return actual;
        }
        #endregion
    }
}
