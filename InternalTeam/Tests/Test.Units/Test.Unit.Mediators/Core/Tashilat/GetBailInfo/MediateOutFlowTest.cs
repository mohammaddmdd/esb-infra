using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Tashilat.GetBailInfo
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Core.GetBailInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidData), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidData_Unsuccess(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.ValidData), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions["BankName"] = RandomGenerator.StringMaker.Get();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            var expected = await inputTest.RequestBody.XmlDeserialize<ResponseModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(expected.GuaranteeCode, actual.ResultData.GuaranteeCode);
            Assert.Equal(expected.GuaranteeTypeName, actual.ResultData.GuaranteeTypeName);
            Assert.Equal(expected.Cost, actual.ResultData.GuaranteeAmount);
            Assert.Equal(expected.ExpireDate, actual.ResultData.ExpireDate);
            Assert.Equal(expected.IssueDate, actual.ResultData.IssueDate);
            Assert.Equal(expected.StakeHolder, actual.ResultData.StakeHolder);
            Assert.Equal(expected.BranchName, actual.ResultData.BranchName);
            Assert.Equal(expected.GuaranteeStatusValue, actual.ResultData.GuaranteeStatusValue);
            Assert.Equal(expected.GuaranteeCurrencyName, actual.ResultData.GuaranteeCurrencyName);
            Assert.Equal(expected.CentralBankCode, actual.ResultData.CentralBankCode);
            Assert.Equal(expected.CustomerName, actual.ResultData.CustomerName);
            Assert.Equal(expected.ThirdPartTitle, actual.ResultData.ThirdPartTitle);
            Assert.Equal(expected.CustomercertificateNumberOrRegisterationNumber, actual.ResultData.CustomercertificateNumberOrRegisterationNumber);
            Assert.Equal(expected.CustomernationalCode, actual.ResultData.CustomernationalCode);
            Assert.Equal(expected.CustomerfatherNameOrCompanyType, actual.ResultData.CustomerfatherNameOrCompanyType);
            Assert.Equal(expected.CustomerbirthDateOrRegisterDate, actual.ResultData.CustomerbirthDateOrRegisterDate);
            Assert.Equal(expected.CustomerbirthOrRegisterLocation, actual.ResultData.CustomerbirthOrRegisterLocation);
        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.ValidData), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateInFlow_ValidDataWithTavonBankCode_Success(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions["BankName"] = "taavon";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            var expected = await inputTest.RequestBody.XmlDeserialize<ResponseModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(expected.GuaranteeCode, actual.ResultData.GuaranteeCode);
            Assert.Equal(expected.GuaranteeTypeName, actual.ResultData.GuaranteeTypeName);
            Assert.Equal(expected.Cost, actual.ResultData.GuaranteeAmount);
            Assert.Equal(expected.ExpireDate, actual.ResultData.ExpireDate);
            Assert.Equal(expected.IssueDate, actual.ResultData.IssueDate);
            Assert.Equal(expected.StakeHolder, actual.ResultData.StakeHolder);
            Assert.Equal(expected.BranchName, actual.ResultData.BranchName);
            Assert.Equal(expected.GuaranteeStatusValue, actual.ResultData.GuaranteeStatusValue);
            Assert.Equal(expected.GuaranteeCurrencyName, actual.ResultData.GuaranteeCurrencyName);
            Assert.Equal(expected.CentralBankCode, actual.ResultData.CentralBankCode);
            Assert.Equal(expected.CustomerName, actual.ResultData.CustomerName);
            Assert.Equal(expected.ThirdPartTitle, actual.ResultData.ThirdPartTitle);
            Assert.Equal(expected.CustomercertificateNumberOrRegisterationNumber, actual.ResultData.CustomercertificateNumberOrRegisterationNumber);
            Assert.Equal(expected.CustomernationalCode, actual.ResultData.CustomernationalCode);
            Assert.Equal(expected.CustomerfatherNameOrCompanyType, actual.ResultData.CustomerfatherNameOrCompanyType);
            Assert.Equal(expected.CustomerbirthDateOrRegisterDate, actual.ResultData.CustomerbirthDateOrRegisterDate);
            Assert.Equal(expected.CustomerbirthOrRegisterLocation, actual.ResultData.CustomerbirthOrRegisterLocation);
        }
    }
}
