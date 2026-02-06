using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Builders.RequestModelBuilder.Properties
{
    public class SigningStatus : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheories
        {
            get
            {
                var propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x=>x.Sign.SigningStatus);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath)
                    }),new[] { propertyPath }),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>null)
                    }),new[] { propertyPath })
                };

                return theoryData;
            }
        }

    }
}