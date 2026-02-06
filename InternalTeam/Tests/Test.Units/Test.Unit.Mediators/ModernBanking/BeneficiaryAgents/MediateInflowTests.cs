using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.BeneficiaryAgents
{
    public class MediateInflowTests : MediatorInitializer<Mediator.In.ModernBanking.BeneficiaryAgents.Mediator>
    {

        public MediateInflowTests()
        {
            InitializeSettings();

        }
        [Fact]
        public async Task MediateInflow_NoAccessToken_ThrowException()
        {
            InputTest inputTest = InputTest.Set(new int[]
            { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },"", new[] { "Header" });

            try
            {
                DispatcherMessage.RequestHeaders.Remove("AccessToken");
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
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


        private void InitializeSettings()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders.Add("AccessToken", new string[] { RandomGenerator.StringMaker.Get() });
            DispatcherMessage.RequestHeaders.Add("RequestId", new string[] { RandomGenerator.StringMaker.Get() });
        }

    }
}
