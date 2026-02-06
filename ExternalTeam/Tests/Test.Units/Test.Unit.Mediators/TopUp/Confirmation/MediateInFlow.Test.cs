using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.TopUp.Confirmation.Models;
using Test.Unit.Mediators.TopUp.Confirmation.Builders.RequestModelBuilder;
using Test.Unit.Mediators.TopUp.Confirmation.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.TopUp.Confirmation
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.TopUpGeneral.Confirmation.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.ApiOptions.Add("Ex-TopUpGeneral-Confirmation-ValidCompany", $"2");
            DispatcherMessage.ApiOptions.Add("Ex-TopUpGeneral-Confirmation-EndPoints", "Ebtekar:ExTopupEbtekar/Sale");
        }

        [Theory]
        [MemberData(nameof(CompanyInput.InvalidModels), MemberType = typeof(CompanyInput))]
        public async Task MediateInFlow_GenerateInvalidCompanyInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(EbtekarSaleIDInput.InvalidModels), MemberType = typeof(EbtekarSaleIDInput))]
        public async Task MediateInFlow_GenerateNullEbtekarExtSaleIDInput_SuccessInflow(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);
        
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

            var expected = EbtekarDataOutputRequestTest.Set(inputReq);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<EbtekarDataOutputRequestTest>();

            var compareResult = ObjectComparer.Compare(actual, expected);
            Assert.Empty(compareResult);
        }

    }
}
