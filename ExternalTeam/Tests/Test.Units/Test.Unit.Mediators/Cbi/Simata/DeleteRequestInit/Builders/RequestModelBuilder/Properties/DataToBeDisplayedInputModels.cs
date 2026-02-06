using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequestInit.Models;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequestInit.Builders.RequestModelBuilder.Properties
{
    internal class DataToBeDisplayedInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidModel
        {
            get
            {
                var propertyName = nameof(InputRequestTest.DataToBeDisplayed);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c=> string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                          DestructionSetting.Set($"{propertyName}",c=>null)
                    })),
                };

                return theoryData;
            }
        }
    }
}
