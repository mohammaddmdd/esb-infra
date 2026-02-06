using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Builders.RequestModelBuilder.Properties
{
    public class PersianDate : RequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheories
        {
            get
            {
                var propertyPath = nameof(InputRequestTest.PersianDate);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>RandomGenerator.StringMaker.GetDateTimeNow("yyyyMM50"))
                    }),new[] { propertyPath }),
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>RandomGenerator.StringMaker.Get(8))
                    }),new[] { propertyPath })
                };

                return theoryData;
            }
        }
    }
}
