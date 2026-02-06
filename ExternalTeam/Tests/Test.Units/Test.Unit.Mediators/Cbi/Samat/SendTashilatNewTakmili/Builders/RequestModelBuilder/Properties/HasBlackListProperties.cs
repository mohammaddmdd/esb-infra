using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Builders.RequestModelBuilder.Properties
{
    public class HasBlackListProperty : RequestModelBuilder
    {
        public static TheoryData<InputTest> CreateInvalidTheories(string propertyPath)
        {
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
                    }),new[] { propertyPath }),
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>string.Empty)
                    }),new[] { propertyPath }),
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>"0")
                    }),new[] { propertyPath })
                };

            return theoryData;
        }

    }
    public class ConsumeLocCdProperty : HasBlackListProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.ConsumeLocCd);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class QestCountProperty : HasBlackListProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.QestCount);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
}