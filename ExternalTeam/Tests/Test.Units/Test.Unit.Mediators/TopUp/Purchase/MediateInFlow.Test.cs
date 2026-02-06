using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.TopUp.Purchase.Models;
using Test.Unit.Mediators.TopUp.Purchase.Shared;
using Test.Unit.Mediators.TopUp.Purchase.Builders.RequestModelBuilder;
using Test.Unit.Mediators.TopUp.Purchase.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.TopUp.Purchase
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.TopUpGeneral.Purchase.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.ApiOptions.Add("Ex-TopUpGeneral-ValidCompany", $"1,2,3");
            DispatcherMessage.ApiOptions.Add("Ex-TopUpGeneral-Purchase-EndPoints", "EbtekarReserve:ExTopupEbtekar/Reserve,EbtekarInternetPackReserve:ExTopupEbtekar/InternetPackReserve");
        }

        [Theory]
        [MemberData(nameof(CompanyInput.InvalidModels), MemberType = typeof(CompanyInput))]
        public async Task MediateInFlow_GenerateInvalidCompanyInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);
       
        [Theory]
        [MemberData(nameof(ActionInput.InvalidModels), MemberType = typeof(ActionInput))]
        public async Task MediateInFlow_GenerateInvalidActionInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);


        [Theory]
        [MemberData(nameof(TransactionIdInput.InvalidModels), MemberType = typeof(TransactionIdInput))]
        public async Task MediateInFlow_GenerateInvalidTransactionIdInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(MobileNumberInput.InvalidModels), MemberType = typeof(MobileNumberInput))]
        public async Task MediateInFlow_GenerateInvalidMobileNumberInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(AmountInput.InvalidModels), MemberType = typeof(AmountInput))]
        public async Task MediateInFlow_GenerateInvalidAmountInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ReferenceIdInput.InvalidModels), MemberType = typeof(ReferenceIdInput))]
        public async Task MediateInFlow_GenerateInvalidReferenceIdInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ProductIdInput.InvalidModels), MemberType = typeof(ProductIdInput))]
        public async Task MediateInFlow_GenerateInvalidProductIdInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(NationalCodeInput.ValidModels), MemberType = typeof(NationalCodeInput))]
        public async Task MediateInFlow_GenerateValidNationalCodeInput_Success(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(EbtekarExtSaleIDInput.ValidModels), MemberType = typeof(EbtekarExtSaleIDInput))]
        public async Task MediateInFlow_GenerateNullEbtekarExtSaleIDInput_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(EbtekarSaleDescriptionInput.ValidModels), MemberType = typeof(EbtekarSaleDescriptionInput))]
        public async Task MediateInFlow_GenerateNullEbtekarSaleDescriptionInput_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(EbtekarOperatorInput.InvalidModels), MemberType = typeof(EbtekarOperatorInput))]
        public async Task MediateInFlow_GenerateNullEbtekarOperatorInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(EbtekarCardNoInput.ValidModels), MemberType = typeof(EbtekarCardNoInput))]
        public async Task MediateInFlow_GenerateNullEbtekarCardNoInput_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(EbtekarCardTypeInput.ValidModels), MemberType = typeof(EbtekarCardTypeInput))]
        public async Task MediateInFlow_GenerateNullEbtekarCardTypeInput_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(EbtekarChannelIDInput.ValidModels), MemberType = typeof(EbtekarChannelIDInput))]
        public async Task MediateInFlow_GenerateNullEbtekarChannelIDInput_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.UnSuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_InvaildRequest_NotImplemented(InputTest inputTest)
        {
            try
            {                                
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.IsNotPossibleToCallTheSelectedOrganization.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);               
            }
        }


        #region PrivateMthods
        private async Task CreateUnSuccess(InputTest inputTest)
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
                foreach (var path in inputTest.ExtraData)
                {
                    if (!string.IsNullOrEmpty(path.ToString()))
                        Assert.Contains(path.ToString(), actual.ErrorList.Select(x => x.ParamPath));
                }
            }
        }

        
        private async Task CreateSuccess(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var inputReq = inputRequest.JsonDeserialize<InputRequestTest>();

            EbtekarOutputRequestTest expected= null;
            EbtekarOutputRequestTest actual = null ;
            switch (inputReq.Company)
            {
                case (int)CompanyTypeTest.Ebtekar:
                    {
                        if (inputReq.Action == (int)ActionTypeTest.Charge)
                        {
                             expected = EbtekarChargeDataOutputRequestTest.Set(inputReq);
                             actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<EbtekarChargeDataOutputRequestTest>();
                        }
                        else if (inputReq.Action == (int)ActionTypeTest.InternetPack)
                        {
                             expected = EbtekarInternetPackDataOutputRequestTest.Set(inputReq);
                             actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<EbtekarInternetPackDataOutputRequestTest>();
                        }                       
                        break;
                    }               
            }
                                    
            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }
        #endregion

    }
}