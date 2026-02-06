using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.TopUp.Purchase.Models;

namespace Test.Unit.Mediators.TopUp.Purchase.Builders.RequestModelBuilder.Properties
{
    internal class AmountInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var propertyName = nameof(InputRequestTest.Amount);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}")
                    }),new []{ propertyName}),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => null)
                    }),new []{ propertyName}),                                    
                };

                return theoryData;
            }
        }
    }
}
