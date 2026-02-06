using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.ReverseUnsuccessfullyDocuments.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.ReverseUnsuccessfullyDocuments.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.ReverseUnsuccessfullyDocuments
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.ReverseUnsuccessfullyDocuments.Mediator>
    {
        [Theory]
        [MemberData(nameof(Identifier.InFlowInvalidData), MemberType = typeof(Identifier))]
        public async Task MediateInFlow_InvalidDepositNumberOrIban_ThrowsException(InputTest inputTest)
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
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                {"CoreHttpUsecaseRunnerUsername", RandomGenerator.StringMaker.Get() },
                {"CoreHttpUsecaseRunnerPassword", RandomGenerator.StringMaker.Get() },
                {"CoreHttpUsecaseRunnerIP", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerCurrentBranch", RandomGenerator.StringMaker.GetNumeric(3) }
            };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);

            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Identifier"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "identifier").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
    }
}
