using Mediator.In.Core.CloseCurrentSavingDeposits.Shared;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GetCustomerDepositsInfoByNationalCode
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.GetCustomerDepositsInfoByNationalCode.Mediator>
    {
        [Theory]
        [MemberData(nameof(NationalCode.InFlowInvalidData), MemberType = typeof(NationalCode))]
        public async Task MediateInFlow_InvalidDepositNumbers_ThrowsException(InputTest inputTest)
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
                { Consts.CoreUsername, RandomGenerator.StringMaker.Get() },
                { Consts.CorePassword, RandomGenerator.StringMaker.Get() },
                { Consts.CoreIP, RandomGenerator.StringMaker.Get() },
                { Consts.CoreCurrentBranch, RandomGenerator.StringMaker.GetNumeric(3) }
            };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal(Consts.UrlEncodedContentType, DispatcherMessage.ContentType);

            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreUsername], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CorePassword], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreIP], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreCurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("NationalCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "nationalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
    }
}

