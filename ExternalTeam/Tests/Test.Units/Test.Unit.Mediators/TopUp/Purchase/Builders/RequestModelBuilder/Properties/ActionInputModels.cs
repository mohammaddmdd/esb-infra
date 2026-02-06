using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.TopUp.Purchase.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.TopUp.Purchase.Builders.RequestModelBuilder.Properties
{
    internal class ActionInput : BaseRequestModelBuilder
    {        
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var propertyName = nameof(InputRequestTest.Action);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SpecifyTheTypeOfOperation.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}")
                    }),new []{ propertyName}),

                    InputTest.Set(new [] { RsCodeResource.SpecifyTheTypeOfOperation.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => null)
                    }),new []{ propertyName}),

                    InputTest.Set(new [] { RsCodeResource.InvalidOperationType.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {                                                 
                         DestructionSetting.Set($"{propertyName}",c=> RandomGenerator.IntegerMaker.Get(10,20))
                    }),new []{ propertyName})                    
                };

                return theoryData;
            }
        }
    }
}
