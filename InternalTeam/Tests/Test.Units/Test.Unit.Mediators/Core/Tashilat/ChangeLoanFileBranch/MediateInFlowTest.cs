using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.ChangeLoanFileBranch.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { "CoreHttpUsecaseRunnerUsername", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerPassword", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerIP", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerCurrentBranch", RandomGenerator.StringMaker.Get() }
            };
        }

        [Theory]
        [MemberData(nameof(FileNumber.InvalidData), MemberType = typeof(FileNumber))]
        public async Task MediateInFlow_InvalidFileNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BranchCode.InvalidData), MemberType = typeof(BranchCode))]
        public async Task MediateInFlow_InvalidBranchCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(OptionalLocation.ValidData), MemberType = typeof(OptionalLocation))]
        public async Task MediateInFlow_WithoutLocation_ReturnSuccess(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expected = inputTest.RequestBody.JsonDeserialize<InputRequestModelTest>();
            var actual = await DispatcherMessage.X_Www_Form_Urlencoded_Content.XmlDeserialize<OutputRequestModelTest>();
            Assertion(expected, actual);
        }


        [Fact]
        public async Task MediateInFlow_ValidData_Success()
        {
            InputTest inputTest = BaseRequestModelBuilder.SuccessModel;
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expected = inputTest.RequestBody.JsonDeserialize<InputRequestModelTest>();
            var actual = await DispatcherMessage.X_Www_Form_Urlencoded_Content.XmlDeserialize<OutputRequestModelTest>();
            Assertion(expected, actual);
        }

        private void Assertion(InputRequestModelTest expected, OutputRequestModelTest actual)
        {
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);

            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Usecases.Username);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Usecases.Password);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Usecases.Ip);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Usecases.CurrentBranch);

            Assert.Equal(expected.FileNumber, actual.Usecases.Usecase.Parameter.Where(x => x.Key == "fileNumber").FirstOrDefault().Value);
            Assert.Equal(expected.BranchCode, actual.Usecases.Usecase.Parameter.Where(x => x.Key == "branchCode").FirstOrDefault().Value);
            Assert.Equal($"{expected.Location}", actual.Usecases.Usecase.Parameter.Where(x => x.Key == "location").FirstOrDefault().Value);
        }
    }
}
