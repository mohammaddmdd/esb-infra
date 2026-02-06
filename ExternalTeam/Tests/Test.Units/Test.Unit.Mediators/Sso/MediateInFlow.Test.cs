using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Sso.Models;
using Test.Unit.Mediators.Sso.Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Test.Unit.Mediators.Sso.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Sso.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Sso
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Sso.BankSign.Mediator>
    {
        #region Constructor

        public MediateInFlow()
        {
            SetApiConfigs();
        }
        
        #endregion
       
        [Theory]
        [MemberData(nameof(DataToBeSignedInput.InvalidModels), MemberType = typeof(DataToBeSignedInput))]
        public async Task MediateInFlow_GenerateInvalidDataToBeSignedInput_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(DataToBeDisplayedInput.ValidModels), MemberType = typeof(DataToBeDisplayedInput))]
        public async Task MediateInFlow_GenerateValidDataToBeDisplayedInput_SuccessInflow(InputTest inputTest) 
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);            
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        #region Private Method

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[BankSignTestConst.Authorization] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.RequestHeaders.Add(BankSignTestConst.AccessToken, new[] { RandomGenerator.StringMaker.Get() });
            DispatcherMessage.ApiOptions[BankSignTestConst.SsoClientId] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues[BankSignTestConst.RequestType] = RandomGenerator.StringMaker.Get();
        }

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

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequestTest>();

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DataToBeSigned"), actual.DataToBeSigned);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DataToBeDisplayed"), actual.DataToBeDisplayed);
        }

        #endregion
    }
}
