using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.ModernBanking.GetMyStartableDesigns.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetMyStartableDesigns.Builders.RequestModelBuilder.Properties
{
    public class PageNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTestModel.PageNumber);
                var theoryData = new TheoryData<InputTest>
                {
                   InputTest.Set(
                       new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                       DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                       {
                           DestructionSetting.Set(propertyName, c => null)
                       }),
                       new [] { propertyName }),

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
