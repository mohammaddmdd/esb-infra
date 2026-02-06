using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Builders.RequestModelBuilder.Properties
{
    public class Both : RequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheories
        {
            get
            {
                var datePropertyPath = nameof(InputRequestTest.Date);
                var persianDatePropertyPath = nameof(InputRequestTest.PersianDate);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(datePropertyPath),
                         DestructionSetting.Set(persianDatePropertyPath)
                    }),new []{ datePropertyPath,persianDatePropertyPath }),

                    InputTest.Set(new [] { RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(datePropertyPath,c=>string.Empty),
                         DestructionSetting.Set(persianDatePropertyPath,c=>string.Empty)
                    }),new []{ datePropertyPath,persianDatePropertyPath }),

                    InputTest.Set(new [] { RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(datePropertyPath,c=>null),
                         DestructionSetting.Set(persianDatePropertyPath,c=>null)
                    }),new []{ datePropertyPath,persianDatePropertyPath })
                };

                return theoryData;
            }
        }
    }
}
