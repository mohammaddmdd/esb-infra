using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Builders.RequestModelBuilder.Properties
{
    public class FollowCodeProperty : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheory
        {
            get
            {
                var propertyPath = nameof(InputRequestTest.FollowCode);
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
                         DestructionSetting.Set(propertyPath,c=>string.Empty)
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
