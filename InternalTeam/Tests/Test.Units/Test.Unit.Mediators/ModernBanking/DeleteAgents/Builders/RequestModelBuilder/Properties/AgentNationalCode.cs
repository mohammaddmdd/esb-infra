using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.ModernBanking.DeleteAgents.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;


namespace Test.Unit.Mediators.ModernBanking.DeleteAgents.Builders.RequestModelBuilder.Properties
{
    internal class AgentNationalCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTestModel.AgentNationalCode);
                var theoryData = new TheoryData<InputTest>
                {
                   InputTest.Set(
                       new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                       DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                       {
                           DestructionSetting.Set(propertyName, c => string.Empty)
                       }),
                       new [] { propertyName })
                 };
                return theoryData;
            }
        }
    }
}
