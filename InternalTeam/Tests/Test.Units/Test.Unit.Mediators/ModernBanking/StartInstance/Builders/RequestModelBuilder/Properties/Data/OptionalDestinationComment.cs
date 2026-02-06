using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.ModernBanking.StartInstance.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.StartInstance.Builders.RequestModelBuilder.Properties
{
    public class OptionalDestinationComment : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var propertyName = "Data.DestinationComment";
                var theoryData = new TheoryData<InputTest>
                {
                   InputTest.Set(
                       new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                       DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                       {
                           DestructionSetting.Set(propertyName, c => null)
                       }),
                       new [] { propertyName }),

                   InputTest.Set(
                       new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                       DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                       {
                           DestructionSetting.Set(propertyName)
                       }),
                       new [] { propertyName })
                   ,
                   InputTest.Set(
                       new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                       DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                       {
                           DestructionSetting.Set(propertyName , c => string.Empty)
                       }),
                       new [] { propertyName})
                 };
                return theoryData;
            }
        }
    }
}
