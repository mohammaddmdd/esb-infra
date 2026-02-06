using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.ModernBanking.GetInstanceHistory.Builders.RequestModelBuilder;
using Test.Unit.Mediators.ModernBanking.GetInstanceHistory.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetInstanceHistory.Builders.RequestModelBuilder.Properties
{
    public class InstanceId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.InstanceId);
                var theoryData = new TheoryData<InputTest>
                {
                       InputTest.Set(
                       new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                       DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                       {
                           DestructionSetting.Set(propertyName)
                       }),
                       new [] { propertyName })
                 };
                return theoryData;
            }
        }
    }
}
