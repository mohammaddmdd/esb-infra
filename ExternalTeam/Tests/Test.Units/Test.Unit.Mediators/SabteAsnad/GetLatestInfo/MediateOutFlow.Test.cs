using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;
using Mediator.Ex.SabtAsnad.GetLatestInfo.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResultModels;
using Test.Unit.Shared.Models;
using System.Linq;
using System;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Shared;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.SabtAsnad.GetLatestInfo.Mediator>
    {
        private readonly BaseResponseModelBuilder _baseResponseModelBuilder;        
        
        #region Constructors

        public MediateOutFlowTest()
        {
            FillOptionsData();
            _baseResponseModelBuilder = new BaseResponseModelBuilder();
        }

        #endregion         

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";            

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _baseResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;             

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);  
            
            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expected = ResultTest.CreateSuccess(successMessage,_baseResponseModelBuilder.ValidModel);

            Assert.Equal(SabtAsnadConsts.ContentType, DispatcherMessage.ContentType);            
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);

            var response = ObjectComparer.Compare(actual, expected);
            Assert.True(response.Count == 0);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidResponse), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InValidResponse_UnSuccess(InputTest inputTest)
        {
            try
            {
                var strResponse = @"";
                string requestBody;

                if (string.IsNullOrEmpty(strResponse))
                    requestBody = inputTest.RequestBody;
                else
                    requestBody = strResponse;

                DispatcherMessage.EndPointResponse = requestBody;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch(Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.Equal(SabtAsnadConsts.ContentType, DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                Assert.Null(actual.ErrorList);
            }                        
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions[SabtAsnadConsts.GsbUsername] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[SabtAsnadConsts.GsbPassword] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[SabtAsnadConsts.ServiceUsername] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[SabtAsnadConsts.ServicePassword] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues[SabtAsnadConsts.SabteAsnadGsbEnable] = "true";
        }

        #endregion
    }
}
