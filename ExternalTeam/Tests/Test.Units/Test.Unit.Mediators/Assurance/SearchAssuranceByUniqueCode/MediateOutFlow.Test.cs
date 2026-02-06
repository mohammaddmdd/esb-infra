using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Xunit;
using Test.Unit.Mediators.Assurance.SearchAssuranceByUniqueCode.Builders.ResponseModelBuilder;
using Newtonsoft.Json;
using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models;
using System.Collections.Generic;
using System.Linq;
using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResultModels;

namespace Test.Unit.Mediators.Assurance.SearchAssuranceByUniqueCode
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringUnSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringUnSuccessfulResponse_UnSuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Empty(actual.ResultData.Policies);
        }
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.StringSuccessfulModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_StringSuccessfulResponse_SuccessfulResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotNull(actual.ResultData);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().CarGroupCode);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().BeginDate);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().CarGroupCode);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().ChasisNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().CompanyCode);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().CompanyCode);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().CompanyName);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().CountryCode);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().DiscountBodyYearNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().DiscountBodyYearNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().DiscountBodyYearNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().DiscountFinancialYearNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().DiscountFinancialYearPercent);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().DiscountLifeYearNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().DiscountLifeYearPercent);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().DiscountPersonYearNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().DiscountPersonYearPercent);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().EndDate);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().ForefeitDelayCost);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().InsurerName);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().IssueDate);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().LastCompanyCode);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().LastCompanyDocumentNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().Losses);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().MotorNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().NationalId);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().Plaque);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().PolicyType);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().PrintCompanyDocumentNumber);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().ProduceDate);
            Assert.NotNull(actual.ResultData.Policies.FirstOrDefault().Supplements);
        }
    }
}
