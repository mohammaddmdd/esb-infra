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
using Test.Unit.Mediators.Core.Hesabdari.ReceiveBranchInfoByCode.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Hesabdari.ReceiveBranchInfoByCode.Builders.RequestModelBuilder;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Test.Unit.Mediators.Core.Hesabdari.ReceiveBranchInfoByCode
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.ReceiveBranchInfoByCode.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }
        [Theory]
        [MemberData(nameof(BranchCode.InvalidModel), MemberType = typeof(BranchCode))]
        public async Task MediateInFlow_GenerateInvalidBranchCode_ThrowsException(InputTest inputTest)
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
       
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BranchCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "branchCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);

        }
        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                {"CoreHttpUsecaseRunnerUsername",RandomGenerator.StringMaker.Get()},
                {"CoreHttpUsecaseRunnerPassword",RandomGenerator.StringMaker.Get()},
                { "CoreHttpUsecaseRunnerIP",RandomGenerator.StringMaker.Get()},
                { "CoreHttpUsecaseRunnerCurrentBranch",RandomGenerator.StringMaker.Get()},
             };
        }
        
        #endregion
    }
}
