using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Models;
using Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Builders.RequestModelBuilder.Properties
{
    public class OptionalIsDefaultCurrency : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.IsDefaultCurrency);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModelWithNationalCode,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    }),new [] { propertyName })
                };

                return theoryData;
            }
        }
    }
}
